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
    public partial class ParentDashboard : Form
    {
        private string connectionString =
    "Server=localhost;Database=CollegeManagementDB;Uid=root;Pwd=root;";


        public ParentDashboard(string parentUsername)
        {
            InitializeComponent();

            try
            {
                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
               
SELECT
    child.FullName,
    s.RollNumber,

(
    SELECT CONCAT(
        SubjectName, ': ',
        ObtainedMarks, '/', TotalMarks
    )
    FROM Marks
    WHERE StudentId = s.StudentId
    ORDER BY ExamDate DESC, MarkId DESC
    LIMIT 1
) AS MarksInfo,

    (
        SELECT CONCAT(
            Status, ' (', DATE_FORMAT(AttendanceDate, '%d-%m-%Y'), ')'
        )
        FROM Attendance
        WHERE StudentId = s.StudentId
        ORDER BY AttendanceDate DESC
        LIMIT 1
    ) AS AttendanceInfo

                FROM Users parent
                INNER JOIN Parents p
                    ON parent.UserId = p.UserId
                INNER JOIN StudentParents sp
                    ON p.ParentId = sp.ParentId
                INNER JOIN Students s
                    ON sp.StudentId = s.StudentId
                INNER JOIN Users child
                    ON s.UserId = child.UserId
                WHERE parent.Username = @username";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@username", parentUsername);

                        using (MySqlDataReader reader =
                               command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblChildName.Text =
                                    "Child Name: " +
                                    reader["FullName"].ToString();

                                lblChildRollNumber.Text =
                                    "Roll Number: " +
                                    reader["RollNumber"].ToString();

                                // show the student attendences
                                if (reader["AttendanceInfo"] != DBNull.Value)
                                {
                                    lblChildAttendance.Text =
                                        "Attendance: " + reader["AttendanceInfo"].ToString();
                                }
                                else
                                {
                                    lblChildAttendance.Text = "Attendance: No record found";
                                }

                                // show the student marks
                                if (reader["MarksInfo"] != DBNull.Value)
                                {
                                    lblChildMarks.Text =
                                        "Marks: " + reader["MarksInfo"].ToString();
                                }
                                else
                                {
                                    lblChildMarks.Text = "Marks: No record found";
                                }



                            }
                            else
                            {
                                MessageBox.Show(
                                    "No student is linked to this parent.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load child details: " + ex.Message);
            }
        }


    }
}
