using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace InteractiveAcademicManagement
{
    public partial class TeacherDashboard : Form
    {

        private string connectionString =
            "Server=localhost;Database=CollegeManagementDB;Uid=root;Pwd=root;";

        public TeacherDashboard()
        {
            InitializeComponent();

            using (MySqlConnection connection =
                   new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
        SELECT u.FullName, t.EmployeeCode
        FROM Users u
        INNER JOIN Teachers t ON u.UserId = t.UserId
        WHERE u.Username = @username";

                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", "teacher1");

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTeacherName.Text =
                                "Teacher Name: " + reader["FullName"].ToString()
                                + " | Employee Code: "
                                + reader["EmployeeCode"].ToString();
                        }
                    }
                }
            }


            try
            {
                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT
                    s.StudentId,
                    u.FullName AS StudentName,
                    s.RollNumber,
                    s.ClassName,
                    s.Phone,
                    s.Email
                FROM Students s
                INNER JOIN Users u
                    ON s.UserId = u.UserId";

                    using (MySqlDataAdapter adapter =
                           new MySqlDataAdapter(query, connection))
                    {
                        System.Data.DataTable table =
                            new System.Data.DataTable();

                        adapter.Fill(table);
                        dgvStudents.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load students: " + ex.Message);
            }
        }

        private void btnManageMarks_Click(object sender, EventArgs e)
        {
            using (ManageMarksForm form = new ManageMarksForm())
            {
                form.ShowDialog();
            }
        }

        private void btnManageAttendance_Click(object sender, EventArgs e)
        {
            ManageAttendanceForm attendanceForm = new ManageAttendanceForm();
            attendanceForm.ShowDialog();
        }
    }
}
