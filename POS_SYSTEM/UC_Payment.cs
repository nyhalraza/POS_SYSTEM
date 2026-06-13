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
    public partial class UC_Payment : UserControl
    {
        string connString = @"Server=.\SQLEXPRESS;Database=POS_DB;Integrated Security=True;TrustServerCertificate=True;";
        public UC_Payment()
        {
            InitializeComponent();
        }
        private void LoadCustomerList()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT CustomerID, FullName FROM Customers WHERE IsActive = 1";
                SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                cmbCustomer.DataSource = dt;
                cmbCustomer.DisplayMember = "FullName";
                cmbCustomer.ValueMember = "CustomerID";
                cmbCustomer.SelectedIndex = -1; // Keep it empty initially
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2)
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }



        private void CalculateTotals()
        {
            decimal cartTotal = 0;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                // Calculate the subtotal for the current row
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                int qty = Convert.ToInt32(row.Cells["Qty"].Value);
                decimal subtotal = price * qty;

                // Update the subtotal cell visually
                row.Cells["Subtotal"].Value = subtotal;

                cartTotal += subtotal;
            }

            // Update the Labels
            lblCartTotal.Text = cartTotal.ToString("N2"); 

            decimal discountAmount = 0.00m;
            lblDiscount.Text = discountAmount.ToString("N2");

            decimal netTotal = cartTotal - discountAmount;
            lblNetTotal.Text = netTotal.ToString("N2");

            // The final amount the customer actually pays
            lblPayable.Text = netTotal.ToString("N2");
        }

        private void dgvCart_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex >= 0 && dgvCart.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                dgvCart.Cursor = Cursors.Hand;
            }
            else
            {
                dgvCart.Cursor = Cursors.Default;
            }
        }
        private void AddToCart(int productId, string name, decimal price)
        {
            bool exists = false;
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (Convert.ToInt32(row.Cells["ID"].Value) == productId)
                {
                    int currentQty = Convert.ToInt32(row.Cells["Qty"].Value);
                    row.Cells["Qty"].Value = currentQty + 1;
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                // Matches the columns we set up: ID, Name, Price, Qty, Subtotal
                dgvCart.Rows.Add(productId, name, price, 1, price);
            }

            CalculateTotals();
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string searchText = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchText)) return;

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // Search by Barcode OR Name
                    string query = "SELECT ProductID, ProductName, Price, CurrentStock FROM Products WHERE (Barcode = @search OR ProductName = @search) AND IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", searchText);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int id = (int)reader["ProductID"];
                        string name = reader["ProductName"]?.ToString() ?? "";
                        decimal price = (decimal)reader["Price"];
                        int stock = (int)reader["CurrentStock"];

                        if (stock > 0)
                        {
                            AddToCart(id, name, price);
                            txtSearch.Clear();
                            txtSearch.Focus();
                        }
                        else
                        {
                            MessageBox.Show("This product is out of stock!", "Inventory Alert");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Product not found.", "Search Error");
                    }
                }
                e.SuppressKeyPress = true; // Prevents the 'ding' sound on Enter
            }
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            // 1. Basic Validation
            if (dgvCart.Rows.Count == 0) return;

            decimal totalPayable = Convert.ToDecimal(lblPayable.Text);
            string paymentMethod = chkPaymentMethod.Checked ? "CARD" : "CASH";
            decimal tendered = 0;

            // 2. Validate Payment
            if (paymentMethod == "CASH")
            {
                if (!decimal.TryParse(txtAmountTendered.Text, out tendered) || tendered < totalPayable)
                {
                    MessageBox.Show("Invalid Amount Tendered. Cash must be greater than or equal to the total.", "Payment Error");
                    return;
                }
            }
            else
            {
                tendered = totalPayable; // For Card, tendered is always the exact amount
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 3. Insert Sale via Stored Procedure
                    SqlCommand saleCmd = new SqlCommand("sp_InsertSale", conn, transaction);
                    saleCmd.CommandType = CommandType.StoredProcedure;
                    saleCmd.Parameters.AddWithValue("@CustID", cmbCustomer.SelectedValue ?? (object)DBNull.Value);
                    saleCmd.Parameters.AddWithValue("@UserID", GlobalData.CurrentUserID);
                    saleCmd.Parameters.AddWithValue("@Total", totalPayable);
                    saleCmd.Parameters.AddWithValue("@Method", paymentMethod);
                    saleCmd.Parameters.AddWithValue("@Tendered", tendered);

                    int newSaleId = Convert.ToInt32(saleCmd.ExecuteScalar());

                    // 4. Loop through cart — SP handles detail insert AND stock update automatically
                    foreach (DataGridViewRow row in dgvCart.Rows)
                    {
                        int pId = Convert.ToInt32(row.Cells["ID"].Value);
                        int qty = Convert.ToInt32(row.Cells["Qty"].Value);
                        decimal unitPrice = Convert.ToDecimal(row.Cells["Price"].Value);

                        SqlCommand detailCmd = new SqlCommand("sp_InsertSalesDetail", conn, transaction);
                        detailCmd.CommandType = CommandType.StoredProcedure;
                        detailCmd.Parameters.AddWithValue("@SaleID", newSaleId);
                        detailCmd.Parameters.AddWithValue("@ProdID", pId);
                        detailCmd.Parameters.AddWithValue("@Qty", qty);
                        detailCmd.Parameters.AddWithValue("@Price", unitPrice);
                        detailCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show($"Transaction Successful!\nSale ID: {newSaleId}\nChange: {lblChangeDue.Text}", "Success");

                    ClearSale(); // Resets the UI
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Transaction Failed: " + ex.Message, "Error");
                }
            }
        }

        private void UC_Payment_Load(object sender, EventArgs e)
        {
            LoadCustomerList();
            cmbCustomer.SelectedIndex = -1;
            txtSearch.Focus();
        }

        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Ignore header clicks
            if (e.RowIndex < 0) return;

            // 2. Identify the column and the row
            string colName = dgvCart.Columns[e.ColumnIndex].Name;
            var row = dgvCart.Rows[e.RowIndex];

            // 3. Get current values for the math
            int qty = Convert.ToInt32(row.Cells["Qty"].Value);
            decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

            // --- ADD BUTTON ---
            if (colName == "btnAddQty") 
            {
                qty++;
                row.Cells["Qty"].Value = qty;
                row.Cells["Subtotal"].Value = qty * price;
            }
            // --- REMOVE BUTTON ---
            else if (colName == "btnSubQty") 
            {
                if (qty > 1)
                {
                    qty--;
                    row.Cells["Qty"].Value = qty;
                    row.Cells["Subtotal"].Value = qty * price;
                }
            }
            // --- DELETE BUTTON ---
            else if (colName == "btnDelete")
            {
                string pName = row.Cells["ProductName"].Value?.ToString() ?? "";
                var result = MessageBox.Show($"Remove {pName} from cart?", "Delete Item",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dgvCart.Rows.RemoveAt(e.RowIndex);
                }
            }

            // 4. Update the bottom totals labels
            CalculateTotals();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to cancel this sale and clear the cart?",
                                                      "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    ClearSale();
                }
            }
        }

        private void ClearSale()
        {
            dgvCart.Rows.Clear();
            cmbCustomer.SelectedIndex = -1;
            txtSearch.Clear();

            CalculateTotals();

            txtSearch.Focus();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProductTable();
        }

        private void LoadProductTable()
        {

            string query = @"SELECT ProductID, ProductName as [ProductName1], Price as [Price1], CurrentStock as [CurrentStock1] FROM Products WHERE IsActive = 1";

            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                query += " AND (ProductName LIKE @search OR Barcode LIKE @search)";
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

                    if (dgvProducts.Columns.Contains("ProductID"))
                        dgvProducts.Columns["ProductID"].Visible = false;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading catalog: " + ex.Message);
                }
            }
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                int id = Convert.ToInt32(row.Cells["ProductID"].Value);
                string name = row.Cells["ProductName1"].Value?.ToString() ?? "";
                decimal price = Convert.ToDecimal(row.Cells["Price1"].Value);
                int stock = Convert.ToInt32(row.Cells["CurrentStock1"].Value);

                if (stock > 0)
                {
                    AddToCart(id, name, price);
                }
                else
                {
                    MessageBox.Show("Out of stock!", "Inventory Alert");
                }
            }

        }

        private void chkPaymentMethod_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPaymentMethod.Checked)
            {
                chkPaymentMethod.Text = "CARD";
                chkPaymentMethod.BackColor = Color.DodgerBlue;
                chkPaymentMethod.ForeColor = Color.White;

                txtAmountTendered.Enabled = false;
                txtAmountTendered.Clear();
                lblChangeDue.Text = "0.00";
            }
            else
            {
                chkPaymentMethod.Text = "CASH";
                chkPaymentMethod.BackColor = Color.MediumSeaGreen;
                chkPaymentMethod.ForeColor = Color.White;

                txtAmountTendered.Enabled = true;
                txtAmountTendered.Focus();
            }
        }

        private void txtAmountTendered_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal netTotal = Convert.ToDecimal(lblPayable.Text);
                decimal tendered = 0;

                if (!string.IsNullOrEmpty(txtAmountTendered.Text))
                {
                    tendered = Convert.ToDecimal(txtAmountTendered.Text);
                }

                decimal change = tendered - netTotal;

                if (change >= 0)
                {
                    lblChangeDue.Text = change.ToString("N2");
                    lblChangeDue.ForeColor = Color.Green;
                }
                else
                {
                    lblChangeDue.Text = "0.00";
                    lblChangeDue.ForeColor = Color.Red;
                }
            }
            catch
            {
                lblChangeDue.Text = "0.00";
            }
        }
    }

}
