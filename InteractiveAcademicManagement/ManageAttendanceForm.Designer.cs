namespace InteractiveAcademicManagement
{
    partial class ManageAttendanceForm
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
            this.lblStudent = new System.Windows.Forms.Label();
            this.cmbStudent = new System.Windows.Forms.ComboBox();
            this.lblAttendanceDate = new System.Windows.Forms.Label();
            this.dtpAttendanceDate = new System.Windows.Forms.DateTimePicker();
            this.rdoPresent = new System.Windows.Forms.RadioButton();
            this.rdoAbsent = new System.Windows.Forms.RadioButton();
            this.btnSaveAttendance = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblStudent
            // 
            this.lblStudent.AutoSize = true;
            this.lblStudent.Location = new System.Drawing.Point(234, 127);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(115, 20);
            this.lblStudent.TabIndex = 0;
            this.lblStudent.Text = "Select Student";
            // 
            // cmbStudent
            // 
            this.cmbStudent.FormattingEnabled = true;
            this.cmbStudent.Location = new System.Drawing.Point(406, 127);
            this.cmbStudent.Name = "cmbStudent";
            this.cmbStudent.Size = new System.Drawing.Size(171, 28);
            this.cmbStudent.TabIndex = 1;
            // 
            // lblAttendanceDate
            // 
            this.lblAttendanceDate.AutoSize = true;
            this.lblAttendanceDate.Location = new System.Drawing.Point(238, 198);
            this.lblAttendanceDate.Name = "lblAttendanceDate";
            this.lblAttendanceDate.Size = new System.Drawing.Size(131, 20);
            this.lblAttendanceDate.TabIndex = 2;
            this.lblAttendanceDate.Text = "Attendance Date";
            // 
            // dtpAttendanceDate
            // 
            this.dtpAttendanceDate.Location = new System.Drawing.Point(406, 198);
            this.dtpAttendanceDate.Name = "dtpAttendanceDate";
            this.dtpAttendanceDate.Size = new System.Drawing.Size(200, 26);
            this.dtpAttendanceDate.TabIndex = 3;
            // 
            // rdoPresent
            // 
            this.rdoPresent.AutoSize = true;
            this.rdoPresent.Checked = true;
            this.rdoPresent.Location = new System.Drawing.Point(222, 282);
            this.rdoPresent.Name = "rdoPresent";
            this.rdoPresent.Size = new System.Drawing.Size(89, 24);
            this.rdoPresent.TabIndex = 4;
            this.rdoPresent.TabStop = true;
            this.rdoPresent.Text = "Present";
            this.rdoPresent.UseVisualStyleBackColor = true;
            // 
            // rdoAbsent
            // 
            this.rdoAbsent.AutoSize = true;
            this.rdoAbsent.Location = new System.Drawing.Point(397, 282);
            this.rdoAbsent.Name = "rdoAbsent";
            this.rdoAbsent.Size = new System.Drawing.Size(85, 24);
            this.rdoAbsent.TabIndex = 5;
            this.rdoAbsent.TabStop = true;
            this.rdoAbsent.Text = "Absent";
            this.rdoAbsent.UseVisualStyleBackColor = true;
            // 
            // btnSaveAttendance
            // 
            this.btnSaveAttendance.Location = new System.Drawing.Point(368, 371);
            this.btnSaveAttendance.Name = "btnSaveAttendance";
            this.btnSaveAttendance.Size = new System.Drawing.Size(183, 50);
            this.btnSaveAttendance.TabIndex = 6;
            this.btnSaveAttendance.Text = "Save Attendance";
            this.btnSaveAttendance.UseVisualStyleBackColor = true;
            this.btnSaveAttendance.Click += new System.EventHandler(this.btnSaveAttendance_Click);
            // 
            // ManageAttendanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 594);
            this.Controls.Add(this.btnSaveAttendance);
            this.Controls.Add(this.rdoAbsent);
            this.Controls.Add(this.rdoPresent);
            this.Controls.Add(this.dtpAttendanceDate);
            this.Controls.Add(this.lblAttendanceDate);
            this.Controls.Add(this.cmbStudent);
            this.Controls.Add(this.lblStudent);
            this.Name = "ManageAttendanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Attendance";
            this.Load += new System.EventHandler(this.ManageAttendanceForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.ComboBox cmbStudent;
        private System.Windows.Forms.Label lblAttendanceDate;
        private System.Windows.Forms.DateTimePicker dtpAttendanceDate;
        private System.Windows.Forms.RadioButton rdoPresent;
        private System.Windows.Forms.RadioButton rdoAbsent;
        private System.Windows.Forms.Button btnSaveAttendance;
    }
}