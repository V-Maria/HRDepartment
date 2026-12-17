using HRDepartment.Clasess;
using HRDepartment.Clasess.Data;
using System;
using System.Windows.Forms;

namespace HRDepartment.Forms
{
    public partial class EmployeeEditForm : Form
    {
        private EmployeeRepository _repository;
        private Employee _employee;
        private bool _isEdit;

        public EmployeeEditForm(EmployeeRepository repository, Employee employee)
        {
            InitializeComponent();
            _repository = repository;
            _employee = employee;
            _isEdit = employee != null;

            this.Text = _isEdit ? "Редактирование сотрудника" : "Добавление сотрудника";
          


        }

        private void EmployeeEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                comboBoxGender.Items.Add("М");
                comboBoxGender.Items.Add("Ж");

                comboBoxEducation.DataSource = _repository.GetEducations();
                comboBoxEducation.DisplayMember = "Name";
                comboBoxEducation.ValueMember = "Id";

                comboBoxPosition.DataSource = _repository.GetPositions();
                comboBoxPosition.DisplayMember = "Name";
                comboBoxPosition.ValueMember = "Id";

                comboBoxDepartment.DataSource = _repository.GetDepartments();
                comboBoxDepartment.DisplayMember = "Name";
                comboBoxDepartment.ValueMember = "Id";

                if (_isEdit) FillFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке справочников:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillFields()
        {
            textBoxLastName.Text = _employee.LastName;
            textBoxFirstName.Text = _employee.FirstName;
            textBoxMiddleName.Text = _employee.MiddleName;
            comboBoxGender.SelectedItem = _employee.Gender;
            dateTimePickerBirthDate.Value = _employee.BirthDate;
            comboBoxEducation.SelectedValue = _employee.EducationId;
            comboBoxPosition.SelectedValue = _employee.PositionId;
            textBoxProfession.Text = _employee.Profession;
            comboBoxDepartment.SelectedValue = _employee.DepartmentId;
            dateTimePickerHireDate.Value = _employee.HireDate;
            numericUpDownSalary.Value = _employee.Salary;
            textBoxPassportSeries.Text = _employee.PassportSeries;
            textBoxPassportNumber.Text = _employee.PassportNumber;
            textBoxAddress.Text = _employee.Address;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка на пустоту
                if (string.IsNullOrWhiteSpace(textBoxLastName.Text))
                {
                    MessageBox.Show("Поле «Фамилия» не может быть пустым.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(textBoxFirstName.Text))
                {
                    MessageBox.Show("Поле «Имя» не может быть пустым.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(textBoxMiddleName.Text))
                {
                    MessageBox.Show("Поле «Отчество» не может быть пустым.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(textBoxProfession.Text))
                {
                    MessageBox.Show("Поле «Профессия» не может быть пустым.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(textBoxAddress.Text))
                {
                    MessageBox.Show("Поле «Адрес» не может быть пустым.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Проверка выпадающих списков (если ничего не выбрано)
                if (comboBoxGender.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пол.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboBoxEducation.SelectedValue == null)
                {
                    MessageBox.Show("Выберите образование.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboBoxPosition.SelectedValue == null)
                {
                    MessageBox.Show("Выберите должность.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboBoxDepartment.SelectedValue == null)
                {
                    MessageBox.Show("Выберите подразделение.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
          
                if (textBoxPassportSeries.Text.Length != 4)
                {
                    MessageBox.Show("Серия паспорта должна содержать 4 цифры.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (textBoxPassportNumber.Text.Length != 6)
                {
                    MessageBox.Show("Номер паспорта должен содержать 6 цифр.",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Employee emp = new Employee
                {
                    Id = _isEdit ? _employee.Id : 0,
                    LastName = textBoxLastName.Text,
                    FirstName = textBoxFirstName.Text,
                    MiddleName = textBoxMiddleName.Text,
                    Gender = comboBoxGender.SelectedItem != null ? comboBoxGender.SelectedItem.ToString() : "М",
                    BirthDate = dateTimePickerBirthDate.Value,
                    EducationId = comboBoxEducation.SelectedValue != null ? (int)comboBoxEducation.SelectedValue : 0,
                    EducationName = comboBoxEducation.Text,
                    PositionId = comboBoxPosition.SelectedValue != null ? (int)comboBoxPosition.SelectedValue : 0,
                    PositionName = comboBoxPosition.Text,
                    Profession = textBoxProfession.Text,
                    DepartmentId = comboBoxDepartment.SelectedValue != null ? (int)comboBoxDepartment.SelectedValue : 0,
                    DepartmentName = comboBoxDepartment.Text,
                    HireDate = dateTimePickerHireDate.Value,
                    Salary = numericUpDownSalary.Value,
                    PassportSeries = textBoxPassportSeries.Text,
                    PassportNumber = textBoxPassportNumber.Text,
                    Address = textBoxAddress.Text
                };

                if (_isEdit) _repository.UpdateEmployee(emp);
                else _repository.AddEmployee(emp);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxLastName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void textBoxFirstName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void textBoxMiddleName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void textBoxPassportSeries_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true; 
        }

        private void textBoxPassportNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }
    }
}