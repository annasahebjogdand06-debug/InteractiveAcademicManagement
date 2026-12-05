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
    public partial class StudentDashboard : Form
    {
        private string connectionString =
    "Server=localhost;Database=CollegeManagementDB;Uid=root;Pwd=root;";


       
        public StudentDashboard(string username)
        {
            InitializeComponent();

            try
            {
                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT u.FullName, s.RollNumber
                FROM Users u
                INNER JOIN Students s ON u.UserId = s.UserId
                WHERE u.Username = @username";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@username", username);

                        using (MySqlDataReader reader =
                               command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblStudentName.Text =
                                    "Student Name: " +
                                    reader["FullName"].ToString();

                                lblRollNumber.Text =
                                    "Roll Number: " +
                                    reader["RollNumber"].ToString();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Student record not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load student details: " + ex.Message);
            }
            LoadAttendance(username);
            LoadMarks(username);
        }

        private void LoadAttendance(string username)
        {
            try
            {
                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT
                    COUNT(a.AttendanceId) AS TotalDays,
                    COALESCE(SUM(
                        CASE WHEN a.Status = 'Present'
                        THEN 1 ELSE 0 END
                    ), 0) AS PresentDays
                FROM Users u
                INNER JOIN Students s ON u.UserId = s.UserId
                LEFT JOIN Attendance a ON s.StudentId = a.StudentId
                WHERE u.Username = @username";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@username", username);

                        using (MySqlDataReader reader =
                               command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int totalDays =
                                    Convert.ToInt32(reader["TotalDays"]);

                                int presentDays =
                                    Convert.ToInt32(reader["PresentDays"]);

                                double percentage = totalDays > 0
                                    ? (double)presentDays / totalDays * 100
                                    : 0;

                                lblAttendance.Text =
                                    $"Attendance: {presentDays}/{totalDays} days ({percentage:F1}%)";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load attendance: " + ex.Message);
            }
        }

        private void LoadMarks(string username)
        {
            try
            {
                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT m.SubjectName,
                       m.TotalMarks,
                       m.ObtainedMarks
                FROM Users u
                INNER JOIN Students s ON u.UserId = s.UserId
                INNER JOIN Marks m ON s.StudentId = m.StudentId
                WHERE u.Username = @username
                ORDER BY m.ExamDate DESC, m.MarkId DESC";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@username", username);

                        using (MySqlDataReader reader =
                               command.ExecuteReader())
                        {
                            System.Text.StringBuilder result =
                                new System.Text.StringBuilder();

                            while (reader.Read())
                            {
                                result.AppendLine(
                                    reader["SubjectName"] + ": " +
                                    reader["ObtainedMarks"] + "/" +
                                    reader["TotalMarks"]);
                            }

                            lblMarks.Text = result.Length > 0
                                ? "Marks:\n" + result.ToString()
                                : "Marks: No records found";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load marks: " + ex.Message);
            }
        }

       
    }
}
