using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace POS_SYSTEM
{
    public partial class UC_UserManager : UserControl
    {
        string connString = @"Server=.\SQLEXPRESS;Database=POS_DB;Integrated Security=True;TrustServerCertificate=True;";

        public UC_UserManager()
        {
            InitializeComponent();
        }
        private int? selectedUserId = null;

        private void LoadUserData()
        {
            string query = "SELECT UserID, FullName, Username, PasswordHash, Role FROM Users WHERE isActive=1";

            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                query += " AND (FullName LIKE @search OR Username LIKE @search)";
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                }

                try
                {
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    dgvUsers.DataSource = dt;

                    if (dgvUsers.Columns.Contains("UserID")) dgvUsers.Columns["UserID"].Visible = false;
                    dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching users: " + ex.Message);
                }
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                selectedUserId = Convert.ToInt32(row.Cells["UserID"].Value);

                txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
                txtFullname.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                txtPassword.Text = row.Cells["PasswordHash"].Value?.ToString() ?? "";
                cmbRole.SelectedItem = row.Cells["Role"].Value?.ToString() ?? "";
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (selectedUserId == null) return;

            // Change the wording to "Deactivate" to be more accurate
            if (MessageBox.Show("Deactivate this user? They will no longer be able to log in, but their history will be preserved.",
                                "Confirm Deactivation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    // SOFT DELETE logic: Just flip the bit
                    string query = "UPDATE Users SET IsActive = 0 WHERE UserID = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", selectedUserId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User deactivated.");
                    ClearFields();
                    LoadUserData();
                }
            }
        }
        private void ClearFields()
        {
            selectedUserId = null;
            txtFullname.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void button8_Click(object sender, EventArgs e)
        {
            selectedUserId = null;
            PerformSave();
        }
        private void PerformSave()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and Password are required.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query;

                if (selectedUserId == null)
                    query = "INSERT INTO Users (FullName, Username, PasswordHash, Role) VALUES (@name, @user, @pass, @role)";
                else
                    query = "UPDATE Users SET FullName=@name, Username=@user, PasswordHash=@pass, Role=@role WHERE UserID=@id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", txtFullname.Text);
                cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                cmd.Parameters.AddWithValue("@role", cmbRole.Text);

                if (selectedUserId != null) cmd.Parameters.AddWithValue("@id", selectedUserId);

                cmd.ExecuteNonQuery();
                MessageBox.Show("User data saved successfully!");
                ClearFields();
                LoadUserData();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (selectedUserId == null)
            {
                MessageBox.Show("Please select a user from the list first!");
                return;
            }
            PerformSave();
        }

        private void UC_UserManager_Load(object sender, EventArgs e)
        {
            LoadUserData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadUserData();
        }
    }
}
