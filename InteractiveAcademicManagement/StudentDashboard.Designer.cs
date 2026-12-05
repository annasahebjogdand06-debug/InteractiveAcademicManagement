namespace InteractiveAcademicManagement
{
    partial class StudentDashboard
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
            this.lblStudentHeading = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblRollNumber = new System.Windows.Forms.Label();
            this.lblAttendance = new System.Windows.Forms.Label();
            this.lblMarks = new System.Windows.Forms.Label();
            this.lblNotices = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblStudentHeading
            // 
            this.lblStudentHeading.AutoSize = true;
            this.lblStudentHeading.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblStudentHeading.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentHeading.Location = new System.Drawing.Point(391, 9);
            this.lblStudentHeading.Name = "lblStudentHeading";
            this.lblStudentHeading.Size = new System.Drawing.Size(309, 45);
            this.lblStudentHeading.TabIndex = 0;
            this.lblStudentHeading.Text = "Student Dashboard";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentName.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblStudentName.Location = new System.Drawing.Point(323, 166);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(276, 26);
            this.lblStudentName.TabIndex = 1;
            this.lblStudentName.Text = "Student Name: Not Loaded";
            this.lblStudentName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRollNumber
            // 
            this.lblRollNumber.AutoSize = true;
            this.lblRollNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRollNumber.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblRollNumber.Location = new System.Drawing.Point(323, 226);
            this.lblRollNumber.Name = "lblRollNumber";
            this.lblRollNumber.Size = new System.Drawing.Size(258, 26);
            this.lblRollNumber.TabIndex = 2;
            this.lblRollNumber.Text = "Roll Number: Not Loaded";
            this.lblRollNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAttendance
            // 
            this.lblAttendance.AutoSize = true;
            this.lblAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttendance.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblAttendance.Location = new System.Drawing.Point(323, 288);
            this.lblAttendance.Name = "lblAttendance";
            this.lblAttendance.Size = new System.Drawing.Size(246, 26);
            this.lblAttendance.TabIndex = 3;
            this.lblAttendance.Text = "Attendance: Not Loaded";
            this.lblAttendance.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMarks
            // 
            this.lblMarks.AutoSize = true;
            this.lblMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarks.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblMarks.Location = new System.Drawing.Point(323, 353);
            this.lblMarks.Name = "lblMarks";
            this.lblMarks.Size = new System.Drawing.Size(195, 26);
            this.lblMarks.TabIndex = 4;
            this.lblMarks.Text = "Marks: Not Loaded";
            this.lblMarks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNotices
            // 
            this.lblNotices.AutoSize = true;
            this.lblNotices.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotices.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblNotices.Location = new System.Drawing.Point(406, 520);
            this.lblNotices.Name = "lblNotices";
            this.lblNotices.Size = new System.Drawing.Size(209, 26);
            this.lblNotices.TabIndex = 5;
            this.lblNotices.Text = "Notices: Not Loaded";
            this.lblNotices.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // StudentDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1054, 567);
            this.Controls.Add(this.lblNotices);
            this.Controls.Add(this.lblMarks);
            this.Controls.Add(this.lblAttendance);
            this.Controls.Add(this.lblRollNumber);
            this.Controls.Add(this.lblStudentName);
            this.Controls.Add(this.lblStudentHeading);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "StudentDashboard";
            this.Text = "StudentDashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStudentHeading;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblRollNumber;
        private System.Windows.Forms.Label lblAttendance;
        private System.Windows.Forms.Label lblMarks;
        private System.Windows.Forms.Label lblNotices;
    }
}