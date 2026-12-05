namespace InteractiveAcademicManagement
{
    partial class ManageMarksForm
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
            this.lblMarksHeading = new System.Windows.Forms.Label();
            this.cmbStudent = new System.Windows.Forms.ComboBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.txtSubjectName = new System.Windows.Forms.TextBox();
            this.lal = new System.Windows.Forms.Label();
            this.txtTotalMarks = new System.Windows.Forms.TextBox();
            this.lblObtainedMarks = new System.Windows.Forms.Label();
            this.txtObtainedMarks = new System.Windows.Forms.TextBox();
            this.lblExamDate = new System.Windows.Forms.Label();
            this.dtpExamDate = new System.Windows.Forms.DateTimePicker();
            this.btnSaveMarks = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblMarksHeading
            // 
            this.lblMarksHeading.AutoSize = true;
            this.lblMarksHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarksHeading.Location = new System.Drawing.Point(219, 9);
            this.lblMarksHeading.Name = "lblMarksHeading";
            this.lblMarksHeading.Size = new System.Drawing.Size(347, 37);
            this.lblMarksHeading.TabIndex = 0;
            this.lblMarksHeading.Text = "Manage Student Marks";
            // 
            // cmbStudent
            // 
            this.cmbStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudent.FormattingEnabled = true;
            this.cmbStudent.Location = new System.Drawing.Point(354, 163);
            this.cmbStudent.Name = "cmbStudent";
            this.cmbStudent.Size = new System.Drawing.Size(242, 28);
            this.cmbStudent.TabIndex = 1;
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Location = new System.Drawing.Point(222, 243);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(113, 20);
            this.lblSubject.TabIndex = 2;
            this.lblSubject.Text = "Subject Name:";
            // 
            // txtSubjectName
            // 
            this.txtSubjectName.Location = new System.Drawing.Point(366, 240);
            this.txtSubjectName.Name = "txtSubjectName";
            this.txtSubjectName.Size = new System.Drawing.Size(200, 26);
            this.txtSubjectName.TabIndex = 3;
            // 
            // lal
            // 
            this.lal.AutoSize = true;
            this.lal.Location = new System.Drawing.Point(222, 291);
            this.lal.Name = "lal";
            this.lal.Size = new System.Drawing.Size(91, 20);
            this.lal.TabIndex = 4;
            this.lal.Text = "Total Marks";
            // 
            // txtTotalMarks
            // 
            this.txtTotalMarks.Location = new System.Drawing.Point(366, 291);
            this.txtTotalMarks.Name = "txtTotalMarks";
            this.txtTotalMarks.Size = new System.Drawing.Size(200, 26);
            this.txtTotalMarks.TabIndex = 5;
            // 
            // lblObtainedMarks
            // 
            this.lblObtainedMarks.AutoSize = true;
            this.lblObtainedMarks.Location = new System.Drawing.Point(222, 342);
            this.lblObtainedMarks.Name = "lblObtainedMarks";
            this.lblObtainedMarks.Size = new System.Drawing.Size(125, 20);
            this.lblObtainedMarks.TabIndex = 6;
            this.lblObtainedMarks.Text = "Obtained Marks:";
            // 
            // txtObtainedMarks
            // 
            this.txtObtainedMarks.Location = new System.Drawing.Point(366, 339);
            this.txtObtainedMarks.Name = "txtObtainedMarks";
            this.txtObtainedMarks.Size = new System.Drawing.Size(200, 26);
            this.txtObtainedMarks.TabIndex = 7;
            // 
            // lblExamDate
            // 
            this.lblExamDate.AutoSize = true;
            this.lblExamDate.Location = new System.Drawing.Point(222, 390);
            this.lblExamDate.Name = "lblExamDate";
            this.lblExamDate.Size = new System.Drawing.Size(92, 20);
            this.lblExamDate.TabIndex = 8;
            this.lblExamDate.Text = "Exam Date:";
            // 
            // dtpExamDate
            // 
            this.dtpExamDate.Location = new System.Drawing.Point(366, 390);
            this.dtpExamDate.Name = "dtpExamDate";
            this.dtpExamDate.Size = new System.Drawing.Size(200, 26);
            this.dtpExamDate.TabIndex = 9;
            // 
            // btnSaveMarks
            // 
            this.btnSaveMarks.Location = new System.Drawing.Point(392, 479);
            this.btnSaveMarks.Name = "btnSaveMarks";
            this.btnSaveMarks.Size = new System.Drawing.Size(137, 40);
            this.btnSaveMarks.TabIndex = 10;
            this.btnSaveMarks.Text = "Save Marks";
            this.btnSaveMarks.UseVisualStyleBackColor = true;
            this.btnSaveMarks.Click += new System.EventHandler(this.btnSaveMarks_Click);
            // 
            // ManageMarksForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(958, 554);
            this.Controls.Add(this.btnSaveMarks);
            this.Controls.Add(this.dtpExamDate);
            this.Controls.Add(this.lblExamDate);
            this.Controls.Add(this.txtObtainedMarks);
            this.Controls.Add(this.lblObtainedMarks);
            this.Controls.Add(this.txtTotalMarks);
            this.Controls.Add(this.lal);
            this.Controls.Add(this.txtSubjectName);
            this.Controls.Add(this.lblSubject);
            this.Controls.Add(this.cmbStudent);
            this.Controls.Add(this.lblMarksHeading);
            this.Name = "ManageMarksForm";
            this.Text = "ManageMarksForm";
            this.Load += new System.EventHandler(this.ManageMarksForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMarksHeading;
        private System.Windows.Forms.ComboBox cmbStudent;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.TextBox txtSubjectName;
        private System.Windows.Forms.Label lal;
        private System.Windows.Forms.TextBox txtTotalMarks;
        private System.Windows.Forms.Label lblObtainedMarks;
        private System.Windows.Forms.TextBox txtObtainedMarks;
        private System.Windows.Forms.Label lblExamDate;
        private System.Windows.Forms.DateTimePicker dtpExamDate;
        private System.Windows.Forms.Button btnSaveMarks;
    }
}