using HRDepartment.Clasess;
using HRDepartment.Clasess.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HRDepartment.Forms
{
    public partial class EmployeeListForm : Form
    {
        private EmployeeRepository _repository;
        public EmployeeListForm(EmployeeRepository repository)
        {
            InitializeComponent();
            _repository = repository;

            this.Text = "Список сотрудников";
    
        }

        private void EmployeeListForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                dataGridViewEmployees.DataSource = null;
                dataGridViewEmployees.DataSource = _repository.GetAllEmployees();
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке списка сотрудников:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
            if (dataGridViewEmployees.Columns.Count == 0) return;
            dataGridViewEmployees.Columns["Id"].Visible = false;
            dataGridViewEmployees.Columns["EducationId"].Visible = false;
            dataGridViewEmployees.Columns["PositionId"].Visible = false;
            dataGridViewEmployees.Columns["DepartmentId"].Visible = false;
            dataGridViewEmployees.Columns["EducationName"].HeaderText = "Образование";
            dataGridViewEmployees.Columns["PositionName"].HeaderText = "Должность";
            dataGridViewEmployees.Columns["DepartmentName"].HeaderText = "Подразделение";
            dataGridViewEmployees.Columns["LastName"].HeaderText = "Фамилия";
            dataGridViewEmployees.Columns["FirstName"].HeaderText = "Имя";
            dataGridViewEmployees.Columns["MiddleName"].HeaderText = "Отчество";
            dataGridViewEmployees.Columns["Gender"].HeaderText = "Пол";
            dataGridViewEmployees.Columns["BirthDate"].HeaderText = "Дата рождения";
            dataGridViewEmployees.Columns["Profession"].HeaderText = "Профессия";
            dataGridViewEmployees.Columns["HireDate"].HeaderText = "Дата поступления";
            dataGridViewEmployees.Columns["Salary"].HeaderText = "Оклад";
            dataGridViewEmployees.Columns["PassportSeries"].HeaderText = "Серия паспорта";
            dataGridViewEmployees.Columns["PassportNumber"].HeaderText = "Номер паспорта";
            dataGridViewEmployees.Columns["Address"].HeaderText = "Адрес";
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            EmployeeEditForm form = new EmployeeEditForm(_repository, null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _repository.SaveAll();
                LoadEmployees();
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow == null)
            {
                MessageBox.Show("Выберите сотрудника для редактирования.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Employee selected = (Employee)dataGridViewEmployees.CurrentRow.DataBoundItem;
            EmployeeEditForm form = new EmployeeEditForm(_repository, selected);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _repository.SaveAll(); 
                LoadEmployees();
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Employee selected = (Employee)dataGridViewEmployees.CurrentRow.DataBoundItem;
            DialogResult result = MessageBox.Show(
                "Удалить сотрудника \"" + selected.GetFullName() + "\"?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _repository.DeleteEmployee(selected.Id);
                    _repository.SaveAll();
                    LoadEmployees();

                    _repository.DeleteEmployee(selected.Id);
                    LoadEmployees();
                    MessageBox.Show("Сотрудник удалён.",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении:\n" + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
          
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            try
            {
                List<Employee> found = _repository.SearchEmployees(textBoxSearch.Text);
                dataGridViewEmployees.DataSource = null;
                dataGridViewEmployees.DataSource = found;
                ConfigureGrid();
                if (found.Count == 0)
                {
                    MessageBox.Show("По вашему запросу ничего не найдено.",
                        "Результаты поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при поиске:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
           
            this.Close();
        }
    }
}