using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace POS_SYSTEM
{
    public partial class UC_Inventory : UserControl
    {
        string connString = @"Server=.\SQLEXPRESS;Database=POS_DB;Integrated Security=True;TrustServerCertificate=True;";

        public UC_Inventory()
        {
            InitializeComponent();
        }
        private void LoadInventoryData()
        {
            // 1. The base query
            string query = @"SELECT p.ProductID, p.ProductName, p.Price AS UnitPrice, p.CurrentStock,
                     (SELECT MAX(ChangeDate) FROM AuditLog WHERE TableName = 'Products' AND RecordID = p.ProductID) AS LastAction
                     FROM Products p
                     WHERE 1=1 AND isActive = 1";

            // 2. Add Category Filter (if not "All")
            if (cmbCategory.SelectedIndex > 0)
            {
                query += " AND p.CategoryID = @catID";
            }

            // 3. Add Text Search Filter (if not empty)
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                query += " AND p.ProductName LIKE @search";
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);

                // 4. Map the parameters
                if (cmbCategory.SelectedIndex > 0)
                {
                    cmd.Parameters.AddWithValue("@catID", cmbCategory.SelectedValue);
                }

                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    // Use % wildcards so it finds the text anywhere in the name
                    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                }

                try
                {
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    dgvInventory.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Filter Error: " + ex.Message);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadInventoryData();

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e) => LoadInventoryData();

        private void chkLowStock_CheckedChanged(object sender, EventArgs e) => LoadInventoryData();

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count > 0)
            {
                // 1. Pull the hidden ID and visible data
                int id = Convert.ToInt32(dgvInventory.SelectedRows[0].Cells["ProductID"].Value);
                string name = dgvInventory.SelectedRows[0].Cells["ProductName"].Value?.ToString() ?? "";
                decimal price = Convert.ToDecimal(dgvInventory.SelectedRows[0].Cells["UnitPrice"].Value);
                int stock = Convert.ToInt32(dgvInventory.SelectedRows[0].Cells["CurrentStock"].Value);

                // 2. Pass them to the mini-screen constructor
                using (frmAdjustStock adjustForm = new frmAdjustStock(id, name, price, stock))
                {
                    if (adjustForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadInventoryData(); // Refresh the grid after the save
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a full row to adjust stock.");
            }
        }

        private void UC_Inventory_Load(object sender, EventArgs e)
        {
            LoadInventoryData();
            LoadCategoriesForFilter();
        }
        private void LoadCategoriesForFilter()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("sp_ViewCategories", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                // Create a dummy row for "All Categories"
                DataRow row = dt.NewRow();
                row["CategoryID"] = 0;
                row["CategoryName"] = "All Categories";
                dt.Rows.InsertAt(row, 0); // Put it at the very top

                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";

                cmbCategory.SelectedIndex = 0; // Default to "All Categories"
            }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (dgvInventory.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Info");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv)|*.csv";
            sfd.FileName = $"Inventory_Report_{DateTime.Now:yyyyMMdd}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
            try
            {
                StringBuilder sb = new StringBuilder();

            // 1. Create Headers (Only for Visible Columns)
            var visibleColumns = dgvInventory.Columns.Cast<DataGridViewColumn>()
                                 .Where(column => column.Visible).ToList();

            string header = string.Join(",", visibleColumns.Select(column => $"\"{column.HeaderText}\""));
            sb.AppendLine(header);

            // 2. Add Row Data
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (!row.IsNewRow)
                {
                    string line = string.Join(",", visibleColumns.Select(column => 
                        $"\"{row.Cells[column.Index].Value?.ToString()?.Replace("\"", "\"\"") ?? ""}\""));
                    sb.AppendLine(line);
                }
            }

            // 3. Write to File
            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Report generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error exporting data: " + ex.Message, "Error");
        }
    }
        }
    }
}
