namespace POS_SYSTEM
{
    partial class UC_Reports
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel9 = new Panel();
            dgvReportData = new DataGridView();
            label6 = new Label();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            label3 = new Label();
            button2 = new Button();
            label2 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel1 = new Panel();
            lblTotalRevenue = new Label();
            lblTotalRev = new Label();
            panel2 = new Panel();
            lblTotalTransactions = new Label();
            label1 = new Label();
            panel3 = new Panel();
            lblTopProduct = new Label();
            label4 = new Label();
            panel4 = new Panel();
            lblAVO = new Label();
            label7 = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            panel5 = new Panel();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            btnToday = new Button();
            chartDailySales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            SalesDate = new DataGridViewTextBoxColumn();
            Customer = new DataGridViewTextBoxColumn();
            TotalAmount = new DataGridViewTextBoxColumn();
            Items = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvReportData).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDailySales).BeginInit();
            SuspendLayout();
            // 
            // panel9
            // 
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(0, 0);
            panel9.Name = "panel9";
            panel9.Size = new Size(1243, 605);
            panel9.TabIndex = 8;
            // 
            // dgvReportData
            // 
            dgvReportData.AllowUserToAddRows = false;
            dgvReportData.AllowUserToDeleteRows = false;
            dgvReportData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportData.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReportData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReportData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportData.Columns.AddRange(new DataGridViewColumn[] { SalesDate, Customer, TotalAmount, Items });
            dgvReportData.Dock = DockStyle.Fill;
            dgvReportData.Location = new Point(3, 21);
            dgvReportData.Name = "dgvReportData";
            dgvReportData.RowHeadersVisible = false;
            dgvReportData.Size = new Size(1231, 135);
            dgvReportData.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 0);
            label6.Name = "label6";
            label6.Size = new Size(128, 15);
            label6.TabIndex = 0;
            label6.Text = "Detailed Report Data:";
            // 
            // dtpStart
            // 
            dtpStart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dtpStart.Location = new Point(3, 55);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(200, 23);
            dtpStart.TabIndex = 6;
            dtpStart.ValueChanged += dtpStart_ValueChanged;
            // 
            // dtpEnd
            // 
            dtpEnd.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dtpEnd.Location = new Point(209, 55);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(200, 23);
            dtpEnd.TabIndex = 5;
            dtpEnd.ValueChanged += dtpStart_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 18);
            label3.Name = "label3";
            label3.Size = new Size(213, 21);
            label3.TabIndex = 4;
            label3.Text = "FILTERS AND DATE RANGE:";
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button2.BackColor = Color.FromArgb(51, 65, 85);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(1055, 37);
            button2.Name = "button2";
            button2.Size = new Size(179, 45);
            button2.TabIndex = 1;
            button2.Text = "EXPORT";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(353, 37);
            label2.TabIndex = 0;
            label2.Text = "REPORTS AND ANALYTICS";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.White;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(label2, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 4);
            tableLayoutPanel1.Controls.Add(panel5, 0, 2);
            tableLayoutPanel1.Controls.Add(chartDailySales, 0, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 125F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1243, 605);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 4;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.Controls.Add(panel1, 0, 0);
            tableLayoutPanel2.Controls.Add(panel2, 1, 0);
            tableLayoutPanel2.Controls.Add(panel3, 2, 0);
            tableLayoutPanel2.Controls.Add(panel4, 3, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 53);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(1237, 119);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(238, 242, 255);
            panel1.Controls.Add(lblTotalRevenue);
            panel1.Controls.Add(lblTotalRev);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(303, 113);
            panel1.TabIndex = 0;
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblTotalRevenue.Location = new Point(5, 39);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(56, 65);
            lblTotalRevenue.TabIndex = 0;
            lblTotalRevenue.Text = "$";
            // 
            // lblTotalRev
            // 
            lblTotalRev.AutoSize = true;
            lblTotalRev.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalRev.Location = new Point(5, 5);
            lblTotalRev.Name = "lblTotalRev";
            lblTotalRev.Size = new Size(133, 21);
            lblTotalRev.TabIndex = 0;
            lblTotalRev.Text = "TOTAL REVENUE";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(238, 242, 255);
            panel2.Controls.Add(lblTotalTransactions);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(312, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(303, 113);
            panel2.TabIndex = 1;
            // 
            // lblTotalTransactions
            // 
            lblTotalTransactions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalTransactions.AutoSize = true;
            lblTotalTransactions.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblTotalTransactions.Location = new Point(3, 39);
            lblTotalTransactions.Name = "lblTotalTransactions";
            lblTotalTransactions.Size = new Size(56, 65);
            lblTotalTransactions.TabIndex = 0;
            lblTotalTransactions.Text = "$";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(5, 5);
            label1.Name = "label1";
            label1.Size = new Size(181, 21);
            label1.TabIndex = 0;
            label1.Text = "TOTAL TRANSACTIONS";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(238, 242, 255);
            panel3.Controls.Add(lblTopProduct);
            panel3.Controls.Add(label4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(621, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(303, 113);
            panel3.TabIndex = 2;
            // 
            // lblTopProduct
            // 
            lblTopProduct.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTopProduct.AutoSize = true;
            lblTopProduct.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblTopProduct.Location = new Point(6, 39);
            lblTopProduct.Name = "lblTopProduct";
            lblTopProduct.Size = new Size(56, 65);
            lblTopProduct.TabIndex = 0;
            lblTopProduct.Text = "$";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(6, 5);
            label4.Name = "label4";
            label4.Size = new Size(186, 21);
            label4.TabIndex = 0;
            label4.Text = "TOP SELLING PRODUCT";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(238, 242, 255);
            panel4.Controls.Add(lblAVO);
            panel4.Controls.Add(label7);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(930, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(304, 113);
            panel4.TabIndex = 3;
            // 
            // lblAVO
            // 
            lblAVO.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAVO.AutoSize = true;
            lblAVO.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblAVO.Location = new Point(6, 39);
            lblAVO.Name = "lblAVO";
            lblAVO.Size = new Size(56, 65);
            lblAVO.TabIndex = 0;
            lblAVO.Text = "$";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(6, 5);
            label7.Name = "label7";
            label7.Size = new Size(202, 21);
            label7.TabIndex = 0;
            label7.Text = "AVG VALUE ORDER (AVO)";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(label6, 0, 0);
            tableLayoutPanel3.Controls.Add(dgvReportData, 0, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 443);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 11.9496851F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 88.0503159F));
            tableLayoutPanel3.Size = new Size(1237, 159);
            tableLayoutPanel3.TabIndex = 7;
            // 
            // panel5
            // 
            panel5.Controls.Add(button6);
            panel5.Controls.Add(button5);
            panel5.Controls.Add(button4);
            panel5.Controls.Add(button3);
            panel5.Controls.Add(btnToday);
            panel5.Controls.Add(button2);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(dtpStart);
            panel5.Controls.Add(dtpEnd);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 178);
            panel5.Name = "panel5";
            panel5.Size = new Size(1237, 94);
            panel5.TabIndex = 8;
            // 
            // button6
            // 
            button6.Anchor = AnchorStyles.Left;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Location = new Point(739, 55);
            button6.Name = "button6";
            button6.Size = new Size(75, 23);
            button6.TabIndex = 7;
            button6.Text = "[This Year]";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.Anchor = AnchorStyles.Left;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Location = new Point(652, 55);
            button5.Name = "button5";
            button5.Size = new Size(84, 23);
            button5.TabIndex = 7;
            button5.Text = "[This Month]";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Left;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Location = new Point(572, 55);
            button4.Name = "button4";
            button4.Size = new Size(77, 23);
            button4.TabIndex = 7;
            button4.Text = "[This Week]";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Left;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(494, 55);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 7;
            button3.Text = "[Yesterday]";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btnToday
            // 
            btnToday.Anchor = AnchorStyles.Left;
            btnToday.AutoSize = true;
            btnToday.FlatAppearance.BorderSize = 0;
            btnToday.FlatStyle = FlatStyle.Flat;
            btnToday.ForeColor = SystemColors.ControlText;
            btnToday.Location = new Point(416, 54);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(75, 25);
            btnToday.TabIndex = 7;
            btnToday.Text = "[Today]";
            btnToday.UseVisualStyleBackColor = true;
            btnToday.Click += btnToday_Click;
            // 
            // chartDailySales
            // 
            chartArea1.Name = "ChartArea1";
            chartDailySales.ChartAreas.Add(chartArea1);
            chartDailySales.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartDailySales.Legends.Add(legend1);
            chartDailySales.Location = new Point(3, 278);
            chartDailySales.Name = "chartDailySales";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartDailySales.Series.Add(series1);
            chartDailySales.Size = new Size(1237, 159);
            chartDailySales.TabIndex = 9;
            chartDailySales.Text = "chart2";
            // 
            // SalesDate
            // 
            SalesDate.DataPropertyName = "SalesDate";
            SalesDate.HeaderText = "Date";
            SalesDate.Name = "SalesDate";
            // 
            // Customer
            // 
            Customer.DataPropertyName = "Customer";
            Customer.HeaderText = "Customer Name";
            Customer.Name = "Customer";
            // 
            // TotalAmount
            // 
            TotalAmount.DataPropertyName = "TotalAmount";
            TotalAmount.HeaderText = "Total Paid";
            TotalAmount.Name = "TotalAmount";
            // 
            // Items
            // 
            Items.DataPropertyName = "Items";
            Items.HeaderText = "Items";
            Items.Name = "Items";
            // 
            // UC_Reports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel9);
            Name = "UC_Reports";
            Size = new Size(1243, 605);
            ((System.ComponentModel.ISupportInitialize)dgvReportData).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartDailySales).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel9;
        private Label label3;
        private Button button2;
        private Label label2;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private DataGridView dgvReportData;
        private Label label6;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private TableLayoutPanel tableLayoutPanel3;
        private Panel panel5;
        private Label lblTotalRev;
        private Label lblTotalRevenue;
        private Label lblTotalTransactions;
        private Label label1;
        private Label lblTopProduct;
        private Label label4;
        private Label lblAVO;
        private Label label7;
        private Button btnToday;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDailySales;
        private DataGridViewTextBoxColumn SalesDate;
        private DataGridViewTextBoxColumn Customer;
        private DataGridViewTextBoxColumn TotalAmount;
        private DataGridViewTextBoxColumn Items;
    }
}
