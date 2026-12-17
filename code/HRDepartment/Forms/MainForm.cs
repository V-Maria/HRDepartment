using HRDepartment.Clasess.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HRDepartment.Forms
{
    public partial class MainForm : Form
    {
        private EmployeeRepository _repository;
        public MainForm()
        {
            InitializeComponent();
            _repository = new EmployeeRepository();

            this.Text = "Отдел кадров предприятия";
  

         
        }

        private void buttonEmployees_Click(object sender, EventArgs e)
        {
            EmployeeListForm form = new EmployeeListForm(_repository);
            form.Show();
        }

        private void buttonReferences_Click(object sender, EventArgs e)
        {
            ReferenceForm form = new ReferenceForm(_repository);
            form.Show();
        }

        private void buttonReports_Click(object sender, EventArgs e)
        {
            ReportForm form = new ReportForm(_repository);
            form.Show();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы действительно хотите выйти из приложения?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes) Application.Exit();
        }
    }
}
