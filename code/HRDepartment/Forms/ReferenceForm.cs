using HRDepartment.Clasess;
using HRDepartment.Clasess.Data;
using System;
using System.Windows.Forms;

namespace HRDepartment.Forms
{
    public partial class ReferenceForm : Form
    {
        private EmployeeRepository _repository;

        public ReferenceForm(EmployeeRepository repository)
        {
            InitializeComponent();
            _repository = repository;


        }

        private void ReferenceForm_Load(object sender, EventArgs e)
        {
            LoadAll();
        }

        private void LoadAll()
        {
            try
            {
                dataGridViewDepartments.DataSource = null;
                dataGridViewDepartments.DataSource = _repository.GetDepartments();

                dataGridViewPositions.DataSource = null;
                dataGridViewPositions.DataSource = _repository.GetPositions();

                dataGridViewEducations.DataSource = null;
                dataGridViewEducations.DataSource = _repository.GetEducations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке справочников:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Подразделения 
        private void buttonAddDepartment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxDepartmentName.Text))
            {
                MessageBox.Show("Введите название подразделения.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _repository.AddDepartment(textBoxDepartmentName.Text);
                _repository.SaveAll();
                LoadAll();
                textBoxDepartmentName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void buttonDeleteDepartment_Click(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.CurrentRow == null) return;
            Department dept = (Department)dataGridViewDepartments.CurrentRow.DataBoundItem;
            DialogResult result = MessageBox.Show("Удалить \"" + dept.Name + "\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _repository.DeleteDepartment(dept.Id);
                _repository.SaveAll();
                LoadAll();
            }
        }

        private void buttonBack1_Click(object sender, EventArgs e)
        {
          
            this.Close();
        }

        // Должности
        private void buttonAddPosition_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxPositionName.Text))
            {
                MessageBox.Show("Введите название должности.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _repository.AddPosition(textBoxPositionName.Text);
                _repository.SaveAll(); 
                LoadAll();
                textBoxPositionName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeletePosition_Click(object sender, EventArgs e)
        {
            if (dataGridViewPositions.CurrentRow == null) return;
            Position pos = (Position)dataGridViewPositions.CurrentRow.DataBoundItem;
            DialogResult result = MessageBox.Show("Удалить \"" + pos.Name + "\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _repository.DeletePosition(pos.Id);
                _repository.SaveAll(); 
                LoadAll();
            }
        }

        private void buttonBack2_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        // Образование 
        private void buttonAddEducation_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxEducationName.Text))
            {
                MessageBox.Show("Введите название уровня образования.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _repository.AddEducation(textBoxEducationName.Text);
                LoadAll();
                _repository.SaveAll();
                textBoxEducationName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeleteEducation_Click(object sender, EventArgs e)
        {
            if (dataGridViewEducations.CurrentRow == null) return;
            Education edu = (Education)dataGridViewEducations.CurrentRow.DataBoundItem;
            DialogResult result = MessageBox.Show("Удалить \"" + edu.Name + "\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _repository.DeleteEducation(edu.Id);
                _repository.SaveAll();
                LoadAll();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Close();
        }
    }
}