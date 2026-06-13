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

namespace POS_SYSTEM
{
    public partial class LoginScreen : Form
    {
        public LoginScreen()
        {
            InitializeComponent();

        }

        private void LoginScreen_Load(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            string connString = @"Server=.\SQLEXPRESS;Database=POS_DB;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = @"SELECT UserID, FullName, Role FROM Users 
                             WHERE Username=@user AND PasswordHash=@pass AND IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        if (dt.Rows.Count == 1)
                        {
                            int userId = Convert.ToInt32(dt.Rows[0]["UserID"]);
                            string fullName = dt.Rows[0]["FullName"]?.ToString() ?? "";
                            string role = dt.Rows[0]["Role"]?.ToString() ?? "";

                            GlobalData.CurrentUserID = userId;
                            GlobalData.CurrentUserName = fullName;
                            GlobalData.CurrentUserRole = role; 

                            MessageBox.Show($"Welcome back, {fullName}!", "Login Successful");

                            this.Hide();
                            Dashboard main = new Dashboard(role, fullName);
                            main.Show();
                        }
                        else
                        {
                            MessageBox.Show("Invalid credentials or account is deactivated.", "Access Denied");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Connection Error: " + ex.Message);
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '●';
            }
        }
    }
}
