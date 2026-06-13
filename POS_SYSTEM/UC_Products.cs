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
    public partial class UC_Products : UserControl
    {
        string connString = @"Server=.\SQLEXPRESS;Database=POS_DB;Integrated Security=True;TrustServerCertificate=True;";

        public UC_Products()
        {
            InitializeComponent();
        }

        private void LoadProductData()
        {
            string query = @"SELECT p.ProductID, p.ProductName, c.CategoryName, 
                            p.Price, p.CurrentStock, p.CategoryID
                     FROM Products p
                     INNER JOIN Categories c ON p.CategoryID = c.CategoryID
                     WHERE p.IsActive = 1";

            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                query += " AND p.ProductName LIKE @search";
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                }

                try
                {
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    dgvProducts.DataSource = dt;

                    // 4. UI Cleanup: Hide the raw ID columns from the user
                    if (dgvProducts.Columns.Contains("ProductID"))
                        dgvProducts.Columns["ProductID"].Visible = false;

                    if (dgvProducts.Columns.Contains("CategoryID"))
                        dgvProducts.Columns["CategoryID"].Visible = false;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading catalog: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                string productName = dgvProducts.SelectedRows[0].Cells["ProductName"].Value?.ToString() ?? "";
                int productID = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductID"].Value);

                // Confirmation Pop-up
                DialogResult result = MessageBox.Show($"Are you sure you want to delete '{productName}'?",
                                                      "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        string query = "UPDATE Products SET IsActive = 0 WHERE ProductID = @id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", productID);
                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Product removed from catalog.");
                        LoadProductData(); // Refresh your grid
                    }
                }
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var row = dgvProducts.SelectedRows[0];
                int id = Convert.ToInt32(row.Cells["ProductID"].Value);
                string name = row.Cells["ProductName"].Value?.ToString() ?? "";
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                int stock = Convert.ToInt32(row.Cells["CurrentStock"].Value);
                int catID = Convert.ToInt32(row.Cells["CategoryID"].Value);

                using (frmAdjustStock editForm = new frmAdjustStock(id, name, price, stock, catID))
                {
                    if (editForm.ShowDialog() == DialogResult.OK) LoadProductData();
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (frmAdjustStock addForm = new frmAdjustStock(null))
            {
                if (addForm.ShowDialog() == DialogResult.OK) LoadProductData();
            }
        }

        private void UC_Products_Load(object sender, EventArgs e)
        {
            LoadProductData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProductData();
        }
    }
}
