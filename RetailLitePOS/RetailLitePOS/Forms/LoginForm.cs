using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RetailLitePOS.Data;
using RetailLitePOS.Utils;

namespace RetailLitePOS.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string passwordHash = PasswordHelper.Hash(password);

            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                using (SqlCommand command = new SqlCommand(
                    "SELECT UserId, Role FROM Users WHERE Username = @username AND PasswordHash = @password",
                    connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", passwordHash);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string role = reader.GetString(1);

                            this.Hide();
                            DashboardForm dashboard = new DashboardForm(role);
                            dashboard.Show();
                        }
                        else
                        {
                            MessageBox.Show("Invalid credentials.", "Login Failed",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
    }
}