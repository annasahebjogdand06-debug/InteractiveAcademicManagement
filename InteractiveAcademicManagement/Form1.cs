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
    public partial class LoginForm : Form
    {
        private string connectionString =
    "Server=localhost;Database=CollegeManagementDB;Uid=root;Pwd=root;";
        public LoginForm()
        {
            InitializeComponent();
        }

        private void TestDatabaseConnection()
        {
            try
            {
                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    MessageBox.Show(
                        "Database connected successfully!",
                        "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection failed: " + ex.Message,
                    "Connection Error");
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter username.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter password.");
                txtPassword.Focus();
                return;
            }

            if (cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a role.");
                cmbRole.Focus();
                return;
            }

           
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter username.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter password.");
                txtPassword.Focus();
                return;
            }

            if (cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a role.");
                cmbRole.Focus();
                return;
            }

            try
            {
                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT COUNT(*) FROM Users
                             WHERE Username = @username
                             AND Password = @password
                             AND Role = @role";

                    using (MySqlCommand command =
                           new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@username", txtUsername.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@password", txtPassword.Text);

                        command.Parameters.AddWithValue(
                            "@role", cmbRole.SelectedItem.ToString());

                        int count = Convert.ToInt32(
                            command.ExecuteScalar());

                        if (count == 1)
                        {
                                string role = cmbRole.SelectedItem.ToString();


                                if (role == "Student")
                                {
                                    StudentDashboard dashboard =
                                        new StudentDashboard(txtUsername.Text.Trim());

                                    dashboard.Show();
                                    this.Hide();
                                }
                                else if (role == "Parent")
                                {
                                    ParentDashboard dashboard =
                                        new ParentDashboard(txtUsername.Text.Trim());

                                    dashboard.Show();
                                    this.Hide();
                                }

                                else if (role == "Teacher")
                                {
                                    TeacherDashboard dashboard = new TeacherDashboard();
                                    dashboard.Show();
                                    this.Hide();
                                }


                            }
                            else
                        {
                            MessageBox.Show(
                                "Invalid username, password, or role.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }

       
    }
}
