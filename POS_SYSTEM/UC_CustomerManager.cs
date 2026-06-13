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
    public partial class UC_CustomerManager : UserControl
    {
        string connString = @"Server=.\SQLEXPRESS;Database=POS_DB;Integrated Security=True;TrustServerCertificate=True;";

        public UC_CustomerManager()
        {
            InitializeComponent();
        }
        private int? selectedCustomerId = null;

        private void LoadCustomerData()
        {
            // We fetch the new RegistrationDate column as well
            string query = "SELECT CustomerID, FullName, Phone, Email, RegistrationDate FROM Customers WHERE isActive=1";

            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                query += " AND (FullName LIKE @search OR Phone LIKE @search)";
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(txtSearch.Text))
                    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dgvCustomers.DataSource = dt;

                // UI Cleanup
                if (dgvCustomers.Columns.Contains("CustomerID")) dgvCustomers.Columns["CustomerID"].Visible = false;

                dgvCustomers.Columns["RegistrationDate"].DefaultCellStyle.Format = "dd-MMM-yyyy";
                dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void PerformSave()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Name and Phone are required!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand cmd;

                if (selectedCustomerId == null)
                {
                    // Insert via Stored Procedure (auto-sets RegistrationDate and IsActive)
                    cmd = new SqlCommand("sp_InsertCustomer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", txtCustomerName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                }
                else
                {
                    // Update via Stored Procedure
                    cmd = new SqlCommand("sp_UpdateCustomer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", selectedCustomerId);
                    cmd.Parameters.AddWithValue("@Name", txtCustomerName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@IsActive", true);
                }

                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer saved successfully!");
                ClearFields();
                LoadCustomerData();
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedCustomerId = null;
            txtCustomerName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                selectedCustomerId = Convert.ToInt32(row.Cells["CustomerID"].Value);

                txtCustomerName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";

                if (row.Cells["RegistrationDate"].Value != null)
                {
                    DateTime regDate = Convert.ToDateTime(row.Cells["RegistrationDate"].Value);
                    int months = ((DateTime.Now.Year - regDate.Year) * 12) + DateTime.Now.Month - regDate.Month;

                    txtMemberStatus.Text = $"Member for {months} months";
                    txtMemberStatus.Visible = true;
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == null) return;

            if (MessageBox.Show("Deactivate this user? They will no longer be able to log in, but their history will be preserved.",
                                "Confirm Deactivation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "UPDATE Customers SET IsActive = 0 WHERE CustomerID = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", selectedCustomerId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User deactivated.");
                    ClearFields();
                    LoadCustomerData();
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            selectedCustomerId = null;
            PerformSave();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == null)
            {
                MessageBox.Show("Please select a customer from the list first!");
                return;
            }
            PerformSave();
        }

        private void UC_CustomerManager_Load(object sender, EventArgs e)
        {
            LoadCustomerData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomerData();
        }
    }
}
