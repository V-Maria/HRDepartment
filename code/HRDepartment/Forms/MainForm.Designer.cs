namespace HRDepartment.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonEmployees = new System.Windows.Forms.Button();
            this.buttonReferences = new System.Windows.Forms.Button();
            this.buttonReports = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Omnibus", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(96, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(961, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Автоматизированная информационная система";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Omnibus", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.Location = new System.Drawing.Point(267, 126);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(611, 41);
            this.label2.TabIndex = 1;
            this.label2.Text = "«Отдел кадров предприятия»";
            // 
            // buttonEmployees
            // 
            this.buttonEmployees.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonEmployees.Location = new System.Drawing.Point(103, 222);
            this.buttonEmployees.Name = "buttonEmployees";
            this.buttonEmployees.Size = new System.Drawing.Size(954, 67);
            this.buttonEmployees.TabIndex = 2;
            this.buttonEmployees.Text = "Сотрудники";
            this.buttonEmployees.UseVisualStyleBackColor = false;
            this.buttonEmployees.Click += new System.EventHandler(this.buttonEmployees_Click);
            // 
            // buttonReferences
            // 
            this.buttonReferences.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonReferences.Location = new System.Drawing.Point(103, 352);
            this.buttonReferences.Name = "buttonReferences";
            this.buttonReferences.Size = new System.Drawing.Size(954, 67);
            this.buttonReferences.TabIndex = 3;
            this.buttonReferences.Text = "Справочники";
            this.buttonReferences.UseVisualStyleBackColor = false;
            this.buttonReferences.Click += new System.EventHandler(this.buttonReferences_Click);
            // 
            // buttonReports
            // 
            this.buttonReports.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.buttonReports.Location = new System.Drawing.Point(103, 499);
            this.buttonReports.Name = "buttonReports";
            this.buttonReports.Size = new System.Drawing.Size(954, 67);
            this.buttonReports.TabIndex = 4;
            this.buttonReports.Text = "Отчеты";
            this.buttonReports.UseVisualStyleBackColor = false;
            this.buttonReports.Click += new System.EventHandler(this.buttonReports_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonExit.Location = new System.Drawing.Point(103, 750);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(247, 62);
            this.buttonExit.TabIndex = 5;
            this.buttonExit.Text = "Выход";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.ClientSize = new System.Drawing.Size(1190, 855);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonReports);
            this.Controls.Add(this.buttonReferences);
            this.Controls.Add(this.buttonEmployees);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1216, 926);
            this.MinimumSize = new System.Drawing.Size(1216, 926);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Отдел кадров предприятия";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonEmployees;
        private System.Windows.Forms.Button buttonReferences;
        private System.Windows.Forms.Button buttonReports;
        private System.Windows.Forms.Button buttonExit;
    }
}