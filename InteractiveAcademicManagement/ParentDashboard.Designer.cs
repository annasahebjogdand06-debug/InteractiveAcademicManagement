namespace InteractiveAcademicManagement
{
    partial class ParentDashboard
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
            this.lblParentHeading = new System.Windows.Forms.Label();
            this.lblChildName = new System.Windows.Forms.Label();
            this.lblChildRollNumber = new System.Windows.Forms.Label();
            this.lblChildAttendance = new System.Windows.Forms.Label();
            this.lblChildMarks = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblParentHeading
            // 
            this.lblParentHeading.AutoSize = true;
            this.lblParentHeading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblParentHeading.Location = new System.Drawing.Point(351, 9);
            this.lblParentHeading.Name = "lblParentHeading";
            this.lblParentHeading.Size = new System.Drawing.Size(364, 54);
            this.lblParentHeading.TabIndex = 0;
            this.lblParentHeading.Text = "Parent Dashboard";
            this.lblParentHeading.UseMnemonic = false;
            // 
            // lblChildName
            // 
            this.lblChildName.AutoSize = true;
            this.lblChildName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChildName.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblChildName.Location = new System.Drawing.Point(355, 116);
            this.lblChildName.Name = "lblChildName";
            this.lblChildName.Size = new System.Drawing.Size(293, 32);
            this.lblChildName.TabIndex = 1;
            this.lblChildName.Text = "Child Name: Not Loaded";
            // 
            // lblChildRollNumber
            // 
            this.lblChildRollNumber.AutoSize = true;
            this.lblChildRollNumber.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChildRollNumber.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblChildRollNumber.Location = new System.Drawing.Point(355, 195);
            this.lblChildRollNumber.Name = "lblChildRollNumber";
            this.lblChildRollNumber.Size = new System.Drawing.Size(307, 32);
            this.lblChildRollNumber.TabIndex = 2;
            this.lblChildRollNumber.Text = "Roll Number: Not Loaded";
            // 
            // lblChildAttendance
            // 
            this.lblChildAttendance.AutoSize = true;
            this.lblChildAttendance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChildAttendance.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblChildAttendance.Location = new System.Drawing.Point(355, 285);
            this.lblChildAttendance.Name = "lblChildAttendance";
            this.lblChildAttendance.Size = new System.Drawing.Size(292, 32);
            this.lblChildAttendance.TabIndex = 3;
            this.lblChildAttendance.Text = "Attendence: Not Loaded";
            // 
            // lblChildMarks
            // 
            this.lblChildMarks.AutoSize = true;
            this.lblChildMarks.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChildMarks.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblChildMarks.Location = new System.Drawing.Point(355, 383);
            this.lblChildMarks.Name = "lblChildMarks";
            this.lblChildMarks.Size = new System.Drawing.Size(231, 32);
            this.lblChildMarks.TabIndex = 4;
            this.lblChildMarks.Text = "Marks: Not Loaded";
            // 
            // ParentDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1054, 567);
            this.Controls.Add(this.lblChildMarks);
            this.Controls.Add(this.lblChildAttendance);
            this.Controls.Add(this.lblChildRollNumber);
            this.Controls.Add(this.lblChildName);
            this.Controls.Add(this.lblParentHeading);
            this.Name = "ParentDashboard";
            this.Text = "ParentDashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblParentHeading;
        private System.Windows.Forms.Label lblChildName;
        private System.Windows.Forms.Label lblChildRollNumber;
        private System.Windows.Forms.Label lblChildAttendance;
        private System.Windows.Forms.Label lblChildMarks;
    }
}