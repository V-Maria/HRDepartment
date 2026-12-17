using HRDepartment.Clasess;
using HRDepartment.Clasess.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace HRDepartment.Forms
{
    public partial class ReportForm : Form
    {
        private EmployeeRepository _repository;

        public ReportForm(EmployeeRepository repository)
        {
            InitializeComponent();
            _repository = repository;

            this.Text = "Отчёты";
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            comboBoxReport.Items.Add("Список работников по подразделениям");
            comboBoxReport.Items.Add("Список работников по должности");
            comboBoxReport.Items.Add("Средний оклад по подразделениям");
            comboBoxReport.Items.Add("Стаж работы");
            comboBoxReport.SelectedIndex = 0;
        }

        //Формирование отчета (вывод в окно предварительного просмотра)
        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                textBoxReport.Clear();
                var all = _repository.GetAllEmployees();

                if (comboBoxReport.SelectedIndex == 0)
                {
                    foreach (Employee emp in all)
                        textBoxReport.AppendText(emp.DepartmentName + " | " + emp.GetInfo() + Environment.NewLine);
                }
                else if (comboBoxReport.SelectedIndex == 1)
                {
                    foreach (Employee emp in all)
                        textBoxReport.AppendText(emp.PositionName + " | " + emp.GetInfo() + Environment.NewLine);
                }
                else if (comboBoxReport.SelectedIndex == 2)
                {
                    var sums = new Dictionary<string, decimal>();
                    var counts = new Dictionary<string, int>();

                    foreach (Employee emp in all)
                    {
                        if (!sums.ContainsKey(emp.DepartmentName))
                        {
                            sums[emp.DepartmentName] = 0;
                            counts[emp.DepartmentName] = 0;
                        }
                        sums[emp.DepartmentName] += emp.Salary;
                        counts[emp.DepartmentName]++;
                    }

                    foreach (var key in sums.Keys)
                    {
                        decimal avg = sums[key] / counts[key];
                        textBoxReport.AppendText(key + ": средний оклад = " + avg.ToString("C")
                            + ", сотрудников: " + counts[key] + Environment.NewLine);
                    }
                }
                else if (comboBoxReport.SelectedIndex == 3)
                {
                    foreach (Employee emp in all)
                    {
                        int years = DateTime.Now.Year - emp.HireDate.Year;
                        if (DateTime.Now.DayOfYear < emp.HireDate.DayOfYear) years--;
                        textBoxReport.AppendText(emp.GetFullName() + ": стаж " + years
                            + " лет (с " + emp.HireDate.ToString("dd.MM.yyyy") + ")" + Environment.NewLine);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании отчёта:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Экспорт документа
        private void buttonExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBoxReport.Text.Length == 0)
                {
                    MessageBox.Show("Сначала сформируйте отчёт.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "Word документ (*.doc)|*.doc";
                dialog.FileName = "Отчёт.doc";
                if (dialog.ShowDialog() != DialogResult.OK) return;

                var all = _repository.GetAllEmployees();

                using (StreamWriter writer = new StreamWriter(dialog.FileName, false, System.Text.Encoding.UTF8))
                {
                    // Шапка HTML документа
                    writer.WriteLine("<html>");
                    writer.WriteLine("<head>");
                    writer.WriteLine("<meta charset=\"utf-8\">");
                    writer.WriteLine("<title>Отчёт</title>");
                    writer.WriteLine("<style>");
                    writer.WriteLine("table { border-collapse: collapse; width: 100%; font-family: 'Times New Roman', serif; font-size: 12pt; }");
                    writer.WriteLine("th, td { border: 1px solid black; padding: 5px; text-align: left; }");
                    writer.WriteLine("th { background-color: #f2f2f2; font-weight: bold; }");
                    writer.WriteLine("</style>");
                    writer.WriteLine("</head>");
                    writer.WriteLine("<body>");
                    writer.WriteLine("<h2 style='text-align:center;'>" + comboBoxReport.SelectedItem.ToString() + "</h2>");

                    // Начало таблицы
                    writer.WriteLine("<table>");

                    if (comboBoxReport.SelectedIndex == 0) // По подразделениям
                    {
                        writer.WriteLine("<tr><th>Подразделение</th><th>ФИО</th><th>Должность</th><th>Оклад</th></tr>");
                        foreach (Employee emp in all)
                        {
                            writer.WriteLine($"<tr><td>{emp.DepartmentName}</td><td>{emp.GetFullName()}</td><td>{emp.PositionName}</td><td>{emp.Salary.ToString("C")}</td></tr>");
                        }
                    }
                    else if (comboBoxReport.SelectedIndex == 1) // По должностям
                    {
                        writer.WriteLine("<tr><th>Должность</th><th>ФИО</th><th>Подразделение</th></tr>");
                        foreach (Employee emp in all)
                        {
                            writer.WriteLine($"<tr><td>{emp.PositionName}</td><td>{emp.GetFullName()}</td><td>{emp.DepartmentName}</td></tr>");
                        }
                    }
                    else if (comboBoxReport.SelectedIndex == 2) // Средний оклад
                    {
                        writer.WriteLine("<tr><th>Подразделение</th><th>Средний оклад</th><th>Сотрудников</th></tr>");
                        var sums = new Dictionary<string, decimal>();
                        var counts = new Dictionary<string, int>();

                        foreach (Employee emp in all)
                        {
                            if (!sums.ContainsKey(emp.DepartmentName))
                            {
                                sums[emp.DepartmentName] = 0;
                                counts[emp.DepartmentName] = 0;
                            }
                            sums[emp.DepartmentName] += emp.Salary;
                            counts[emp.DepartmentName]++;
                        }

                        foreach (var key in sums.Keys)
                        {
                            decimal avg = sums[key] / counts[key];
                            writer.WriteLine($"<tr><td>{key}</td><td>{avg.ToString("C")}</td><td>{counts[key]}</td></tr>");
                        }
                    }
                    else if (comboBoxReport.SelectedIndex == 3) // Стаж
                    {
                        writer.WriteLine("<tr><th>ФИО</th><th>Дата приема</th><th>Стаж</th></tr>");
                        foreach (Employee emp in all)
                        {
                            int years = DateTime.Now.Year - emp.HireDate.Year;
                            if (DateTime.Now.DayOfYear < emp.HireDate.DayOfYear) years--;
                            writer.WriteLine($"<tr><td>{emp.GetFullName()}</td><td>{emp.HireDate.ToString("dd.MM.yyyy")}</td><td>{years} лет</td></tr>");
                        }
                    }

                    // Конец таблицы и документа
                    writer.WriteLine("</table>");
                    writer.WriteLine("</body>");
                    writer.WriteLine("</html>");
                }

                MessageBox.Show("Отчёт сохранён в файл:\n" + dialog.FileName,
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при экспорте:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
   
            this.Close();
        }
    }
}