namespace HRDepartment.Forms
{
    partial class ReferenceForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReferenceForm));
            this.tabControlReferences = new System.Windows.Forms.TabControl();
            this.tabPageDepartments = new System.Windows.Forms.TabPage();
            this.buttonBack1 = new System.Windows.Forms.Button();
            this.buttonDeleteDepartment = new System.Windows.Forms.Button();
            this.buttonAddDepartment = new System.Windows.Forms.Button();
            this.textBoxDepartmentName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridViewDepartments = new System.Windows.Forms.DataGridView();
            this.tabPagePositions = new System.Windows.Forms.TabPage();
            this.buttonBack2 = new System.Windows.Forms.Button();
            this.buttonDeletePosition = new System.Windows.Forms.Button();
            this.buttonAddPosition = new System.Windows.Forms.Button();
            this.textBoxPositionName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewPositions = new System.Windows.Forms.DataGridView();
            this.tabPageEducations = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonDeleteEducation = new System.Windows.Forms.Button();
            this.buttonAddEducation = new System.Windows.Forms.Button();
            this.textBoxEducationName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridViewEducations = new System.Windows.Forms.DataGridView();
            this.tabControlReferences.SuspendLayout();
            this.tabPageDepartments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDepartments)).BeginInit();
            this.tabPagePositions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPositions)).BeginInit();
            this.tabPageEducations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEducations)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlReferences
            // 
            this.tabControlReferences.Controls.Add(this.tabPageDepartments);
            this.tabControlReferences.Controls.Add(this.tabPagePositions);
            this.tabControlReferences.Controls.Add(this.tabPageEducations);
            this.tabControlReferences.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlReferences.Location = new System.Drawing.Point(0, 0);
            this.tabControlReferences.Name = "tabControlReferences";
            this.tabControlReferences.SelectedIndex = 0;
            this.tabControlReferences.Size = new System.Drawing.Size(974, 879);
            this.tabControlReferences.TabIndex = 0;
            // 
            // tabPageDepartments
            // 
            this.tabPageDepartments.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tabPageDepartments.Controls.Add(this.buttonBack1);
            this.tabPageDepartments.Controls.Add(this.buttonDeleteDepartment);
            this.tabPageDepartments.Controls.Add(this.buttonAddDepartment);
            this.tabPageDepartments.Controls.Add(this.textBoxDepartmentName);
            this.tabPageDepartments.Controls.Add(this.label2);
            this.tabPageDepartments.Controls.Add(this.dataGridViewDepartments);
            this.tabPageDepartments.Location = new System.Drawing.Point(8, 39);
            this.tabPageDepartments.Name = "tabPageDepartments";
            this.tabPageDepartments.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDepartments.Size = new System.Drawing.Size(958, 832);
            this.tabPageDepartments.TabIndex = 0;
            this.tabPageDepartments.Text = "Подразделения";
            // 
            // buttonBack1
            // 
            this.buttonBack1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.buttonBack1.Location = new System.Drawing.Point(664, 743);
            this.buttonBack1.Name = "buttonBack1";
            this.buttonBack1.Size = new System.Drawing.Size(288, 59);
            this.buttonBack1.TabIndex = 15;
            this.buttonBack1.Text = "Назад";
            this.buttonBack1.UseVisualStyleBackColor = false;
            this.buttonBack1.Click += new System.EventHandler(this.buttonBack1_Click);
            // 
            // buttonDeleteDepartment
            // 
            this.buttonDeleteDepartment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonDeleteDepartment.Location = new System.Drawing.Point(335, 743);
            this.buttonDeleteDepartment.Name = "buttonDeleteDepartment";
            this.buttonDeleteDepartment.Size = new System.Drawing.Size(288, 59);
            this.buttonDeleteDepartment.TabIndex = 9;
            this.buttonDeleteDepartment.Text = "Удалить";
            this.buttonDeleteDepartment.UseVisualStyleBackColor = false;
            this.buttonDeleteDepartment.Click += new System.EventHandler(this.buttonDeleteDepartment_Click);
            // 
            // buttonAddDepartment
            // 
            this.buttonAddDepartment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.buttonAddDepartment.Location = new System.Drawing.Point(6, 743);
            this.buttonAddDepartment.Name = "buttonAddDepartment";
            this.buttonAddDepartment.Size = new System.Drawing.Size(288, 59);
            this.buttonAddDepartment.TabIndex = 8;
            this.buttonAddDepartment.Text = "Добавить";
            this.buttonAddDepartment.UseVisualStyleBackColor = false;
            this.buttonAddDepartment.Click += new System.EventHandler(this.buttonAddDepartment_Click);
            // 
            // textBoxDepartmentName
            // 
            this.textBoxDepartmentName.Location = new System.Drawing.Point(230, 625);
            this.textBoxDepartmentName.Name = "textBoxDepartmentName";
            this.textBoxDepartmentName.Size = new System.Drawing.Size(722, 31);
            this.textBoxDepartmentName.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Omnibus", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label2.Location = new System.Drawing.Point(6, 615);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(203, 41);
            this.label2.TabIndex = 6;
            this.label2.Text = "Название:";
            // 
            // dataGridViewDepartments
            // 
            this.dataGridViewDepartments.AllowUserToAddRows = false;
            this.dataGridViewDepartments.AllowUserToDeleteRows = false;
            this.dataGridViewDepartments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewDepartments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewDepartments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDepartments.Location = new System.Drawing.Point(6, 14);
            this.dataGridViewDepartments.MultiSelect = false;
            this.dataGridViewDepartments.Name = "dataGridViewDepartments";
            this.dataGridViewDepartments.ReadOnly = true;
            this.dataGridViewDepartments.RowHeadersVisible = false;
            this.dataGridViewDepartments.RowHeadersWidth = 82;
            this.dataGridViewDepartments.RowTemplate.Height = 33;
            this.dataGridViewDepartments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewDepartments.Size = new System.Drawing.Size(946, 563);
            this.dataGridViewDepartments.TabIndex = 5;
            // 
            // tabPagePositions
            // 
            this.tabPagePositions.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tabPagePositions.Controls.Add(this.buttonBack2);
            this.tabPagePositions.Controls.Add(this.buttonDeletePosition);
            this.tabPagePositions.Controls.Add(this.buttonAddPosition);
            this.tabPagePositions.Controls.Add(this.textBoxPositionName);
            this.tabPagePositions.Controls.Add(this.label1);
            this.tabPagePositions.Controls.Add(this.dataGridViewPositions);
            this.tabPagePositions.Location = new System.Drawing.Point(8, 39);
            this.tabPagePositions.Name = "tabPagePositions";
            this.tabPagePositions.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePositions.Size = new System.Drawing.Size(958, 832);
            this.tabPagePositions.TabIndex = 1;
            this.tabPagePositions.Text = "Должность";
            // 
            // buttonBack2
            // 
            this.buttonBack2.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.buttonBack2.Location = new System.Drawing.Point(646, 737);
            this.buttonBack2.Name = "buttonBack2";
            this.buttonBack2.Size = new System.Drawing.Size(288, 59);
            this.buttonBack2.TabIndex = 14;
            this.buttonBack2.Text = "Назад";
            this.buttonBack2.UseVisualStyleBackColor = false;
            this.buttonBack2.Click += new System.EventHandler(this.buttonBack2_Click);
            // 
            // buttonDeletePosition
            // 
            this.buttonDeletePosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonDeletePosition.Location = new System.Drawing.Point(329, 737);
            this.buttonDeletePosition.Name = "buttonDeletePosition";
            this.buttonDeletePosition.Size = new System.Drawing.Size(288, 59);
            this.buttonDeletePosition.TabIndex = 13;
            this.buttonDeletePosition.Text = "Удалить";
            this.buttonDeletePosition.UseVisualStyleBackColor = false;
            this.buttonDeletePosition.Click += new System.EventHandler(this.buttonDeletePosition_Click);
            // 
            // buttonAddPosition
            // 
            this.buttonAddPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.buttonAddPosition.Location = new System.Drawing.Point(11, 737);
            this.buttonAddPosition.Name = "buttonAddPosition";
            this.buttonAddPosition.Size = new System.Drawing.Size(288, 59);
            this.buttonAddPosition.TabIndex = 12;
            this.buttonAddPosition.Text = "Добавить";
            this.buttonAddPosition.UseVisualStyleBackColor = false;
            this.buttonAddPosition.Click += new System.EventHandler(this.buttonAddPosition_Click);
            // 
            // textBoxPositionName
            // 
            this.textBoxPositionName.Location = new System.Drawing.Point(227, 619);
            this.textBoxPositionName.Name = "textBoxPositionName";
            this.textBoxPositionName.Size = new System.Drawing.Size(722, 31);
            this.textBoxPositionName.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Omnibus", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label1.Location = new System.Drawing.Point(3, 609);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 41);
            this.label1.TabIndex = 10;
            this.label1.Text = "Название:";
            // 
            // dataGridViewPositions
            // 
            this.dataGridViewPositions.AllowUserToAddRows = false;
            this.dataGridViewPositions.AllowUserToDeleteRows = false;
            this.dataGridViewPositions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPositions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPositions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPositions.Location = new System.Drawing.Point(4, 6);
            this.dataGridViewPositions.MultiSelect = false;
            this.dataGridViewPositions.Name = "dataGridViewPositions";
            this.dataGridViewPositions.ReadOnly = true;
            this.dataGridViewPositions.RowHeadersVisible = false;
            this.dataGridViewPositions.RowHeadersWidth = 82;
            this.dataGridViewPositions.RowTemplate.Height = 33;
            this.dataGridViewPositions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPositions.Size = new System.Drawing.Size(946, 563);
            this.dataGridViewPositions.TabIndex = 6;
            // 
            // tabPageEducations
            // 
            this.tabPageEducations.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tabPageEducations.Controls.Add(this.button1);
            this.tabPageEducations.Controls.Add(this.buttonDeleteEducation);
            this.tabPageEducations.Controls.Add(this.buttonAddEducation);
            this.tabPageEducations.Controls.Add(this.textBoxEducationName);
            this.tabPageEducations.Controls.Add(this.label3);
            this.tabPageEducations.Controls.Add(this.dataGridViewEducations);
            this.tabPageEducations.Location = new System.Drawing.Point(8, 39);
            this.tabPageEducations.Name = "tabPageEducations";
            this.tabPageEducations.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageEducations.Size = new System.Drawing.Size(958, 832);
            this.tabPageEducations.TabIndex = 2;
            this.tabPageEducations.Text = "Образование";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.button1.Location = new System.Drawing.Point(649, 752);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(288, 59);
            this.button1.TabIndex = 20;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonDeleteEducation
            // 
            this.buttonDeleteEducation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonDeleteEducation.Location = new System.Drawing.Point(332, 752);
            this.buttonDeleteEducation.Name = "buttonDeleteEducation";
            this.buttonDeleteEducation.Size = new System.Drawing.Size(288, 59);
            this.buttonDeleteEducation.TabIndex = 19;
            this.buttonDeleteEducation.Text = "Удалить";
            this.buttonDeleteEducation.UseVisualStyleBackColor = false;
            this.buttonDeleteEducation.Click += new System.EventHandler(this.buttonDeleteEducation_Click);
            // 
            // buttonAddEducation
            // 
            this.buttonAddEducation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.buttonAddEducation.Location = new System.Drawing.Point(14, 752);
            this.buttonAddEducation.Name = "buttonAddEducation";
            this.buttonAddEducation.Size = new System.Drawing.Size(288, 59);
            this.buttonAddEducation.TabIndex = 18;
            this.buttonAddEducation.Text = "Добавить";
            this.buttonAddEducation.UseVisualStyleBackColor = false;
            this.buttonAddEducation.Click += new System.EventHandler(this.buttonAddEducation_Click);
            // 
            // textBoxEducationName
            // 
            this.textBoxEducationName.Location = new System.Drawing.Point(230, 634);
            this.textBoxEducationName.Name = "textBoxEducationName";
            this.textBoxEducationName.Size = new System.Drawing.Size(722, 31);
            this.textBoxEducationName.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Omnibus", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label3.Location = new System.Drawing.Point(6, 624);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(203, 41);
            this.label3.TabIndex = 16;
            this.label3.Text = "Название:";
            // 
            // dataGridViewEducations
            // 
            this.dataGridViewEducations.AllowUserToAddRows = false;
            this.dataGridViewEducations.AllowUserToDeleteRows = false;
            this.dataGridViewEducations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewEducations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewEducations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEducations.Location = new System.Drawing.Point(7, 21);
            this.dataGridViewEducations.MultiSelect = false;
            this.dataGridViewEducations.Name = "dataGridViewEducations";
            this.dataGridViewEducations.ReadOnly = true;
            this.dataGridViewEducations.RowHeadersVisible = false;
            this.dataGridViewEducations.RowHeadersWidth = 82;
            this.dataGridViewEducations.RowTemplate.Height = 33;
            this.dataGridViewEducations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewEducations.Size = new System.Drawing.Size(946, 563);
            this.dataGridViewEducations.TabIndex = 15;
            // 
            // ReferenceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(974, 879);
            this.Controls.Add(this.tabControlReferences);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1000, 950);
            this.MinimumSize = new System.Drawing.Size(1000, 950);
            this.Name = "ReferenceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Справочники";
            this.Load += new System.EventHandler(this.ReferenceForm_Load);
            this.tabControlReferences.ResumeLayout(false);
            this.tabPageDepartments.ResumeLayout(false);
            this.tabPageDepartments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDepartments)).EndInit();
            this.tabPagePositions.ResumeLayout(false);
            this.tabPagePositions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPositions)).EndInit();
            this.tabPageEducations.ResumeLayout(false);
            this.tabPageEducations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEducations)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlReferences;
        private System.Windows.Forms.TabPage tabPageDepartments;
        private System.Windows.Forms.TabPage tabPagePositions;
        private System.Windows.Forms.DataGridView dataGridViewDepartments;
        private System.Windows.Forms.Button buttonAddDepartment;
        private System.Windows.Forms.TextBox textBoxDepartmentName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonDeleteDepartment;
        private System.Windows.Forms.Button buttonDeletePosition;
        private System.Windows.Forms.Button buttonAddPosition;
        private System.Windows.Forms.TextBox textBoxPositionName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewPositions;
        private System.Windows.Forms.Button buttonBack1;
        private System.Windows.Forms.Button buttonBack2;
        private System.Windows.Forms.TabPage tabPageEducations;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button buttonDeleteEducation;
        private System.Windows.Forms.Button buttonAddEducation;
        private System.Windows.Forms.TextBox textBoxEducationName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridViewEducations;
    }
}