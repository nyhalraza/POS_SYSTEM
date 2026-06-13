namespace POS_SYSTEM
{
    partial class UC_Dashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel9 = new Panel();
            panel2 = new Panel();
            label2 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblTotalProducts = new Label();
            label3 = new Label();
            label6 = new Label();
            label10 = new Label();
            lblActiveCustomers = new Label();
            lblTodaySales = new Label();
            label8 = new Label();
            lblLowStock = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            label11 = new Label();
            label12 = new Label();
            chartSales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dgvStockAlerts = new DataGridView();
            ProductName = new DataGridViewTextBoxColumn();
            CurrentStock = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            panel9.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartSales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStockAlerts).BeginInit();
            SuspendLayout();
            // 
            // panel9
            // 
            panel9.Controls.Add(panel2);
            panel9.Controls.Add(tableLayoutPanel1);
            panel9.Controls.Add(tableLayoutPanel2);
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(0, 0);
            panel9.Name = "panel9";
            panel9.Size = new Size(1277, 678);
            panel9.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(241, 245, 249);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1277, 53);
            panel2.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 9);
            label2.Name = "label2";
            label2.Size = new Size(150, 37);
            label2.TabIndex = 0;
            label2.Text = "Dashboard";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.OutsetPartial;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(lblTotalProducts, 0, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 0);
            tableLayoutPanel1.Controls.Add(label6, 1, 0);
            tableLayoutPanel1.Controls.Add(label10, 3, 0);
            tableLayoutPanel1.Controls.Add(lblActiveCustomers, 3, 1);
            tableLayoutPanel1.Controls.Add(lblTodaySales, 2, 1);
            tableLayoutPanel1.Controls.Add(label8, 2, 0);
            tableLayoutPanel1.Controls.Add(lblLowStock, 1, 1);
            tableLayoutPanel1.Location = new Point(3, 59);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1271, 115);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblTotalProducts
            // 
            lblTotalProducts.Dock = DockStyle.Fill;
            lblTotalProducts.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            lblTotalProducts.ForeColor = Color.FromArgb(22, 163, 74);
            lblTotalProducts.Location = new Point(6, 32);
            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Size = new Size(308, 80);
            lblTotalProducts.TabIndex = 0;
            lblTotalProducts.Text = "#";
            lblTotalProducts.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(22, 163, 74);
            label3.Location = new Point(6, 3);
            label3.Name = "label3";
            label3.Size = new Size(308, 26);
            label3.TabIndex = 0;
            label3.Text = "Total Products";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(220, 38, 38);
            label6.Location = new Point(323, 3);
            label6.Name = "label6";
            label6.Size = new Size(308, 26);
            label6.TabIndex = 0;
            label6.Text = "Low Stock Alerts";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Fill;
            label10.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(124, 58, 237);
            label10.Location = new Point(957, 3);
            label10.Name = "label10";
            label10.Size = new Size(308, 26);
            label10.TabIndex = 0;
            label10.Text = "Active Customers";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblActiveCustomers
            // 
            lblActiveCustomers.Dock = DockStyle.Fill;
            lblActiveCustomers.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            lblActiveCustomers.ForeColor = Color.FromArgb(124, 58, 237);
            lblActiveCustomers.Location = new Point(957, 32);
            lblActiveCustomers.Name = "lblActiveCustomers";
            lblActiveCustomers.Size = new Size(308, 80);
            lblActiveCustomers.TabIndex = 0;
            lblActiveCustomers.Text = "#";
            lblActiveCustomers.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTodaySales
            // 
            lblTodaySales.Dock = DockStyle.Fill;
            lblTodaySales.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            lblTodaySales.ForeColor = Color.FromArgb(59, 130, 246);
            lblTodaySales.Location = new Point(640, 32);
            lblTodaySales.Name = "lblTodaySales";
            lblTodaySales.Size = new Size(308, 80);
            lblTodaySales.TabIndex = 0;
            lblTodaySales.Text = "#";
            lblTodaySales.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(59, 130, 246);
            label8.Location = new Point(640, 3);
            label8.Name = "label8";
            label8.Size = new Size(308, 26);
            label8.TabIndex = 0;
            label8.Text = "Today's Sales";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLowStock
            // 
            lblLowStock.Dock = DockStyle.Fill;
            lblLowStock.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            lblLowStock.ForeColor = Color.FromArgb(220, 38, 38);
            lblLowStock.Location = new Point(323, 32);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(308, 80);
            lblLowStock.TabIndex = 0;
            lblLowStock.Text = "#";
            lblLowStock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.BackColor = Color.White;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.Controls.Add(label11, 0, 0);
            tableLayoutPanel2.Controls.Add(label12, 1, 0);
            tableLayoutPanel2.Controls.Add(chartSales, 1, 1);
            tableLayoutPanel2.Controls.Add(dgvStockAlerts, 0, 1);
            tableLayoutPanel2.Location = new Point(0, 174);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 95F));
            tableLayoutPanel2.Size = new Size(1277, 504);
            tableLayoutPanel2.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.White;
            label11.Dock = DockStyle.Fill;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(3, 0);
            label11.Name = "label11";
            label11.Size = new Size(824, 25);
            label11.TabIndex = 0;
            label11.Text = "RECENT STOCK ALERTS";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Dock = DockStyle.Fill;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(833, 0);
            label12.Name = "label12";
            label12.Size = new Size(441, 25);
            label12.TabIndex = 0;
            label12.Text = "SALES OVERVIEW (THIS WEEK)";
            // 
            // chartSales
            // 
            chartArea1.Name = "ChartArea1";
            chartSales.ChartAreas.Add(chartArea1);
            chartSales.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartSales.Legends.Add(legend1);
            chartSales.Location = new Point(833, 28);
            chartSales.Name = "chartSales";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartSales.Series.Add(series1);
            chartSales.Size = new Size(441, 473);
            chartSales.TabIndex = 1;
            chartSales.Text = "chart1";
            // 
            // dgvStockAlerts
            // 
            dgvStockAlerts.AllowUserToAddRows = false;
            dgvStockAlerts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStockAlerts.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStockAlerts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvStockAlerts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStockAlerts.Columns.AddRange(new DataGridViewColumn[] { ProductName, CurrentStock, Status });
            dgvStockAlerts.Dock = DockStyle.Fill;
            dgvStockAlerts.Location = new Point(3, 28);
            dgvStockAlerts.Name = "dgvStockAlerts";
            dgvStockAlerts.RowHeadersVisible = false;
            dgvStockAlerts.Size = new Size(824, 473);
            dgvStockAlerts.TabIndex = 1;
            // 
            // ProductName
            // 
            ProductName.DataPropertyName = "ProductName";
            ProductName.HeaderText = "ProductName";
            ProductName.Name = "ProductName";
            // 
            // CurrentStock
            // 
            CurrentStock.DataPropertyName = "CurrentStock";
            CurrentStock.HeaderText = "CurrentStock";
            CurrentStock.Name = "CurrentStock";
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            dataGridViewCellStyle2.ForeColor = Color.Red;
            Status.DefaultCellStyle = dataGridViewCellStyle2;
            Status.HeaderText = "Status";
            Status.Name = "Status";
            // 
            // UC_Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel9);
            Name = "UC_Dashboard";
            Size = new Size(1277, 678);
            Load += UC_Dashboard_Load_1;
            panel9.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartSales).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStockAlerts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel9;
        private Panel panel2;
        private Label label2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSales;
        private Label label12;
        private DataGridView dgvStockAlerts;
        private Label label11;
        private Label lblTotalProducts;
        private Label label3;
        private Label lblLowStock;
        private Label label6;
        private Label lblActiveCustomers;
        private Label label10;
        private Label lblTodaySales;
        private Label label8;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn CurrentStock;
        private DataGridViewTextBoxColumn Status;
        public TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
    }
}
