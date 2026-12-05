using System;
using System.Collections.Generic;
using System.ComponentModel;

using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using MySql.Data.MySqlClient;

using System.Data;
using System.Windows.Forms;



namespace InteractiveAcademicManagement
{
    public partial class ManageMarksForm : Form
    {

        private string connectionString =
            "Server=localhost;Database=CollegeManagementDB;Uid=root;Pwd=root;";


        public ManageMarksForm()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = @"SELECT s.StudentId, u.FullName, s.RollNumber
                             FROM students s
                             INNER JOIN users u ON s.UserId = u.UserId
                             WHERE u.Role = 'Student'";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbStudent.DataSource = dt;
                    cmbStudent.DisplayMember = "FullName";
                    cmbStudent.ValueMember = "StudentId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnSaveMarks_Click(object sender, EventArgs e)
        {

            try
            {
                if (cmbStudent.SelectedValue == null ||
                    string.IsNullOrWhiteSpace(txtSubjectName.Text) ||
                    string.IsNullOrWhiteSpace(txtTotalMarks.Text) ||
                    string.IsNullOrWhiteSpace(txtObtainedMarks.Text))
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                int studentId = Convert.ToInt32(cmbStudent.SelectedValue);
                string subject = txtSubjectName.Text.Trim();

                decimal totalMarks = Convert.ToDecimal(txtTotalMarks.Text);
                decimal obtainedMarks = Convert.ToDecimal(txtObtainedMarks.Text);

                if (totalMarks <= 0 || obtainedMarks < 0 ||
                    obtainedMarks > totalMarks)
                {
                    MessageBox.Show("Please enter valid marks.");
                    return;
                }

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = @"INSERT INTO marks
                (StudentId, SubjectName, TotalMarks, ObtainedMarks, ExamDate)
                VALUES
                (@StudentId, @SubjectName, @TotalMarks, @ObtainedMarks, @ExamDate)";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentId", studentId);
                        cmd.Parameters.AddWithValue("@SubjectName", subject);
                        cmd.Parameters.AddWithValue("@TotalMarks", totalMarks);
                        cmd.Parameters.AddWithValue("@ObtainedMarks", obtainedMarks);
                        cmd.Parameters.AddWithValue("@ExamDate", dtpExamDate.Value.Date);

                        con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Marks saved successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ManageMarksForm_Load(object sender, EventArgs e)
                    
        {
            LoadStudents();
        }
        
    }
}
