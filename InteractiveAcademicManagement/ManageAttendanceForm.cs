using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

namespace InteractiveAcademicManagement
{
    public partial class ManageAttendanceForm : Form
    {
        string connectionString = "server=localhost;database=collegemanagementdb;uid=root;pwd=root;";
        public ManageAttendanceForm()
        {
            InitializeComponent();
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

        private void ManageAttendanceForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbStudent.SelectedValue == null)
                {
                    MessageBox.Show("Please select a student.");
                    return;
                }

                int studentId = Convert.ToInt32(cmbStudent.SelectedValue);

                string status = rdoPresent.Checked ? "Present" : "Absent";

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = @"INSERT INTO attendance
                         (StudentId, AttendanceDate, Status)
                         VALUES
                         (@StudentId, @AttendanceDate, @Status)";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentId", studentId);
                        cmd.Parameters.AddWithValue("@AttendanceDate", dtpAttendanceDate.Value.Date);
                        cmd.Parameters.AddWithValue("@Status", status);

                        con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Attendance saved successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
