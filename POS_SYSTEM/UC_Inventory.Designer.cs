namespace POS_SYSTEM
{
    partial class UC_Inventory
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panel9 = new Panel();
            panel1 = new Panel();
            label4 = new Label();
            label3 = new Label();
            chkLowStock = new CheckBox();
            cmbCategory = new ComboBox();
            btnPrintReport = new Button();
            btnAdjsutStock = new Button();
            txtSearch = new TextBox();
            panel2 = new Panel();
            label1 = new Label();
            label2 = new Label();
            panel7 = new Panel();
            dgvInventory = new DataGridView();
            ProductName = new DataGridViewTextBoxColumn();
            ProductID = new DataGridViewTextBoxColumn();
            CategoryID = new DataGridViewTextBoxColumn();
            UnitPrice = new DataGridViewTextBoxColumn();
            CurrentStock = new DataGridViewTextBoxColumn();
            LastUpdated = new DataGridViewTextBoxColumn();
            panel9.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            SuspendLayout();
            // 
            // panel9
            // 
            panel9.Controls.Add(panel1);
            panel9.Controls.Add(panel2);
            panel9.Controls.Add(panel7);
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(0, 0);
            panel9.Name = "panel9";
            panel9.Size = new Size(1283, 680);
            panel9.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(chkLowStock);
            panel1.Controls.Add(cmbCategory);
            panel1.Controls.Add(btnPrintReport);
            panel1.Controls.Add(btnAdjsutStock);
            panel1.Controls.Add(txtSearch);
            panel1.Location = new Point(0, 90);
            panel1.Name = "panel1";
            panel1.Size = new Size(1283, 90);
            panel1.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 13);
            label4.Name = "label4";
            label4.Size = new Size(224, 25);
            label4.TabIndex = 4;
            label4.Text = "Search By Product Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(302, 13);
            label3.Name = "label3";
            label3.Size = new Size(88, 25);
            label3.TabIndex = 4;
            label3.Text = "Category";
            // 
            // chkLowStock
            // 
            chkLowStock.AutoSize = true;
            chkLowStock.Font = new Font("Segoe UI", 9F);
            chkLowStock.Location = new Point(518, 60);
            chkLowStock.Name = "chkLowStock";
            chkLowStock.Size = new Size(140, 19);
            chkLowStock.TabIndex = 3;
            chkLowStock.Text = "Show Low Stock Only";
            chkLowStock.UseVisualStyleBackColor = true;
            chkLowStock.CheckedChanged += chkLowStock_CheckedChanged;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(302, 61);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(194, 23);
            cmbCategory.TabIndex = 2;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // btnPrintReport
            // 
            btnPrintReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrintReport.BackColor = Color.FromArgb(51, 65, 85);
            btnPrintReport.Cursor = Cursors.Hand;
            btnPrintReport.FlatAppearance.BorderSize = 0;
            btnPrintReport.FlatStyle = FlatStyle.Flat;
            btnPrintReport.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnPrintReport.ForeColor = Color.White;
            btnPrintReport.Location = new Point(1101, 43);
            btnPrintReport.Name = "btnPrintReport";
            btnPrintReport.Size = new Size(179, 45);
            btnPrintReport.TabIndex = 1;
            btnPrintReport.Text = "PRINT REPORT";
            btnPrintReport.UseVisualStyleBackColor = false;
            btnPrintReport.Click += btnPrintReport_Click;
            // 
            // btnAdjsutStock
            // 
            btnAdjsutStock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdjsutStock.BackColor = Color.FromArgb(79, 70, 229);
            btnAdjsutStock.Cursor = Cursors.Hand;
            btnAdjsutStock.FlatAppearance.BorderSize = 0;
            btnAdjsutStock.FlatStyle = FlatStyle.Flat;
            btnAdjsutStock.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnAdjsutStock.ForeColor = Color.White;
            btnAdjsutStock.Location = new Point(919, 43);
            btnAdjsutStock.Name = "btnAdjsutStock";
            btnAdjsutStock.Size = new Size(179, 45);
            btnAdjsutStock.TabIndex = 1;
            btnAdjsutStock.Text = "ADJUST STOCK";
            btnAdjsutStock.UseVisualStyleBackColor = false;
            btnAdjsutStock.Click += button1_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 61);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(287, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(241, 245, 249);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1283, 90);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 53);
            label1.Name = "label1";
            label1.Size = new Size(378, 20);
            label1.TabIndex = 1;
            label1.Text = "Monitor stock levels, reorder alerts and adjust inventory.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 9);
            label2.Name = "label2";
            label2.Size = new Size(282, 37);
            label2.TabIndex = 0;
            label2.Text = "Inventory Monitoring";
            // 
            // panel7
            // 
            panel7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel7.BackColor = Color.White;
            panel7.Controls.Add(dgvInventory);
            panel7.Location = new Point(3, 185);
            panel7.Name = "panel7";
            panel7.Size = new Size(1277, 490);
            panel7.TabIndex = 3;
            // 
            // dgvInventory
            // 
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvInventory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Columns.AddRange(new DataGridViewColumn[] { ProductName, ProductID, CategoryID, UnitPrice, CurrentStock, LastUpdated });
            dgvInventory.Dock = DockStyle.Fill;
            dgvInventory.Location = new Point(0, 0);
            dgvInventory.Name = "dgvInventory";
            dgvInventory.RowHeadersVisible = false;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(1277, 490);
            dgvInventory.TabIndex = 1;
            // 
            // ProductName
            // 
            ProductName.DataPropertyName = "ProductName";
            ProductName.HeaderText = "Product Name";
            ProductName.Name = "ProductName";
            // 
            // ProductID
            // 
            ProductID.DataPropertyName = "ProductID";
            ProductID.HeaderText = "Product ID";
            ProductID.Name = "ProductID";
            ProductID.Visible = false;
            // 
            // CategoryID
            // 
            CategoryID.DataPropertyName = "CategoryID";
            CategoryID.HeaderText = "Category ID";
            CategoryID.Name = "CategoryID";
            CategoryID.Visible = false;
            // 
            // UnitPrice
            // 
            UnitPrice.DataPropertyName = "UnitPrice";
            UnitPrice.HeaderText = "Unit Price";
            UnitPrice.Name = "UnitPrice";
            // 
            // CurrentStock
            // 
            CurrentStock.DataPropertyName = "CurrentStock";
            CurrentStock.HeaderText = "Current Stock";
            CurrentStock.Name = "CurrentStock";
            // 
            // LastUpdated
            // 
            LastUpdated.DataPropertyName = "LastAction";
            LastUpdated.HeaderText = "Last Action";
            LastUpdated.Name = "LastUpdated";
            // 
            // UC_Inventory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel9);
            Name = "UC_Inventory";
            Size = new Size(1283, 680);
            Load += UC_Inventory_Load;
            panel9.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel9;
        private Panel panel1;
        private Button btnPrintReport;
        private Button btnAdjsutStock;
        private TextBox txtSearch;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Panel panel7;
        private DataGridView dgvInventory;
        private Label label3;
        private CheckBox chkLowStock;
        private ComboBox cmbCategory;
        private Label label4;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn CategoryID;
        private DataGridViewTextBoxColumn UnitPrice;
        private DataGridViewTextBoxColumn CurrentStock;
        private DataGridViewTextBoxColumn LastUpdated;
    }
}
