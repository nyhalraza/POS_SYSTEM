using Microsoft.Data.SqlClient;
using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace POS_SYSTEM
{
    public partial class frmAdjustStock : Form
    {
        private string connString = @"Server=.\SQLEXPRESS;Database=POS_DB;Integrated Security=True;TrustServerCertificate=True;";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SelectedProductID { get; set; } // Nullable to handle "Add" mode

        private int currentCategoryID;

        // Constructor: Default values make it work for "Add" mode if called without arguments
        public frmAdjustStock(int? id = null, string name = "", decimal price = 0, int stock = 0, int catID = 0)
        {
            InitializeComponent();
            LoadCategories(); // Fill the dropdown first

            SelectedProductID = id;
            currentCategoryID = catID;
            if (SelectedProductID != null)
            {

                lblCategory.Visible = false;
                cmbCategory.Visible = false;
                this.Text = "Edit Product";
                lblTitle.Text = "EDIT PRODUCT";
                lblProductName.Text = name;
                txtPrice.Text = price.ToString();
                numStock.Value = stock;
                cmbCategory.SelectedValue = catID;

                
            }
            else
            {
                this.Text = "Add New Product";
                lblTitle.Text = "ADD NEW PRODUCT";
                lblProductName.Text = "";
                txtPrice.Text = "0";
                numStock.Value = 0;
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("sp_ViewCategories", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.SelectedIndex = -1; // Default to empty
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation: Only check category if we are in ADD mode
            if (string.IsNullOrEmpty(lblProductName.Text) || (SelectedProductID == null && cmbCategory.SelectedValue == null))
            {
                MessageBox.Show("Please fill in the Product Name and select a Category.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // 1. Tag for Audit Trigger
                string setContextQuery = "EXEC sp_set_session_context @key = N'UserID', @value = @uid;";
                using (SqlCommand cmdContext = new SqlCommand(setContextQuery, conn))
                {
                    cmdContext.Parameters.AddWithValue("@uid", GlobalData.CurrentUserID);
                    cmdContext.ExecuteNonQuery();
                }

                // 2. INSERT vs UPDATE via Stored Procedures
                SqlCommand cmd;
                if (SelectedProductID == null)
                {
                    cmd = new SqlCommand("sp_InsertProduct", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", lblProductName.Text);
                    cmd.Parameters.AddWithValue("@CatID", cmbCategory.SelectedValue);
                    cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@Stock", (int)numStock.Value);
                    cmd.Parameters.AddWithValue("@Barcode", "");
                }
                else
                {
                    cmd = new SqlCommand("sp_UpdateProduct", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", SelectedProductID);
                    cmd.Parameters.AddWithValue("@Name", lblProductName.Text);
                    cmd.Parameters.AddWithValue("@CatID", currentCategoryID);
                    cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@Stock", (int)numStock.Value);
                    cmd.Parameters.AddWithValue("@IsActive", true);
                    cmd.Parameters.AddWithValue("@Barcode", "");
                }

                cmd.ExecuteNonQuery();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();
    }
}