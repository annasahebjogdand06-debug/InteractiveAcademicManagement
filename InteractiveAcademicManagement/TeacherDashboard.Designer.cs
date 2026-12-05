namespace InteractiveAcademicManagement
{
    partial class TeacherDashboard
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
            this.lblTeacherHeading = new System.Windows.Forms.Label();
            this.lblTeacherName = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.btnManageMarks = new System.Windows.Forms.Button();
            this.btnManageAttendance = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTeacherHeading
            // 
            this.lblTeacherHeading.AutoSize = true;
            this.lblTeacherHeading.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblTeacherHeading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTeacherHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblTeacherHeading.Location = new System.Drawing.Point(339, 23);
            this.lblTeacherHeading.Name = "lblTeacherHeading";
            this.lblTeacherHeading.Size = new System.Drawing.Size(384, 54);
            this.lblTeacherHeading.TabIndex = 0;
            this.lblTeacherHeading.Text = "Teacher Dashboard";
            // 
            // lblTeacherName
            // 
            this.lblTeacherName.AutoSize = true;
            this.lblTeacherName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTeacherName.ForeColor = System.Drawing.SystemColors.InfoText;
            this.lblTeacherName.Location = new System.Drawing.Point(400, 89);
            this.lblTeacherName.Name = "lblTeacherName";
            this.lblTeacherName.Size = new System.Drawing.Size(228, 20);
            this.lblTeacherName.TabIndex = 1;
            this.lblTeacherName.Text = "Teacher Name: Not Loaded";
            // 
            // dgvStudents
            // 
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Location = new System.Drawing.Point(115, 121);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersWidth = 62;
            this.dgvStudents.RowTemplate.Height = 28;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(801, 339);
            this.dgvStudents.TabIndex = 2;
            // 
            // btnManageMarks
            // 
            this.btnManageMarks.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnManageMarks.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageMarks.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnManageMarks.Location = new System.Drawing.Point(115, 508);
            this.btnManageMarks.Name = "btnManageMarks";
            this.btnManageMarks.Size = new System.Drawing.Size(170, 47);
            this.btnManageMarks.TabIndex = 3;
            this.btnManageMarks.Text = "Manage Marks";
            this.btnManageMarks.UseVisualStyleBackColor = false;
            this.btnManageMarks.Click += new System.EventHandler(this.btnManageMarks_Click);
            // 
            // btnManageAttendance
            // 
            this.btnManageAttendance.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnManageAttendance.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageAttendance.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnManageAttendance.Location = new System.Drawing.Point(717, 508);
            this.btnManageAttendance.Name = "btnManageAttendance";
            this.btnManageAttendance.Size = new System.Drawing.Size(199, 47);
            this.btnManageAttendance.TabIndex = 4;
            this.btnManageAttendance.Text = "Manage Attendance";
            this.btnManageAttendance.UseVisualStyleBackColor = false;
            this.btnManageAttendance.Click += new System.EventHandler(this.btnManageAttendance_Click);
            // 
            // TeacherDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1054, 567);
            this.Controls.Add(this.btnManageAttendance);
            this.Controls.Add(this.btnManageMarks);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.lblTeacherName);
            this.Controls.Add(this.lblTeacherHeading);
            this.Name = "TeacherDashboard";
            this.Text = "Teacher Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTeacherHeading;
        private System.Windows.Forms.Label lblTeacherName;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Button btnManageMarks;
        private System.Windows.Forms.Button btnManageAttendance;
    }
}