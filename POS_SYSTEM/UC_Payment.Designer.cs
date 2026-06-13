namespace POS_SYSTEM
{
    partial class UC_Payment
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            lblPayable = new Label();
            lblNetTotal = new Label();
            lblDiscount = new Label();
            lblCartTotal = new Label();
            button9 = new Button();
            btnProcessPayment = new Button();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            dgvCart = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Qty = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            btnAddQty = new DataGridViewButtonColumn();
            btnSubQty = new DataGridViewButtonColumn();
            btnDelete = new DataGridViewImageColumn();
            label7 = new Label();
            txtSearch = new TextBox();
            label6 = new Label();
            label4 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            panel3 = new Panel();
            dgvProducts = new DataGridView();
            ProductID = new DataGridViewTextBoxColumn();
            ProductName1 = new DataGridViewTextBoxColumn();
            Price1 = new DataGridViewTextBoxColumn();
            CurrentStock1 = new DataGridViewTextBoxColumn();
            cmbCustomer = new ComboBox();
            panel4 = new Panel();
            panel5 = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            label1 = new Label();
            chkPaymentMethod = new CheckBox();
            lblChange = new Label();
            lblChangeDue = new Label();
            txtAmountTendered = new TextBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblPayable
            // 
            lblPayable.Anchor = AnchorStyles.Right;
            lblPayable.AutoSize = true;
            lblPayable.Font = new Font("Segoe UI", 11F);
            lblPayable.Location = new Point(228, 105);
            lblPayable.Name = "lblPayable";
            lblPayable.Size = new Size(60, 20);
            lblPayable.TabIndex = 48;
            lblPayable.Text = "0000.00";
            // 
            // lblNetTotal
            // 
            lblNetTotal.Anchor = AnchorStyles.Right;
            lblNetTotal.AutoSize = true;
            lblNetTotal.Font = new Font("Segoe UI", 11F);
            lblNetTotal.Location = new Point(228, 72);
            lblNetTotal.Name = "lblNetTotal";
            lblNetTotal.Size = new Size(60, 20);
            lblNetTotal.TabIndex = 47;
            lblNetTotal.Text = "0000.00";
            // 
            // lblDiscount
            // 
            lblDiscount.Anchor = AnchorStyles.Right;
            lblDiscount.AutoSize = true;
            lblDiscount.Font = new Font("Segoe UI", 11F);
            lblDiscount.Location = new Point(228, 39);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(60, 20);
            lblDiscount.TabIndex = 46;
            lblDiscount.Text = "0000.00";
            // 
            // lblCartTotal
            // 
            lblCartTotal.Anchor = AnchorStyles.Right;
            lblCartTotal.AutoSize = true;
            lblCartTotal.Font = new Font("Segoe UI", 11F);
            lblCartTotal.Location = new Point(228, 6);
            lblCartTotal.Name = "lblCartTotal";
            lblCartTotal.Size = new Size(60, 20);
            lblCartTotal.TabIndex = 45;
            lblCartTotal.Text = "0000.00";
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(185, 28, 28);
            button9.Cursor = Cursors.Hand;
            button9.Dock = DockStyle.Fill;
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button9.ForeColor = Color.White;
            button9.Location = new Point(3, 55);
            button9.Name = "button9";
            button9.Size = new Size(305, 47);
            button9.TabIndex = 44;
            button9.Text = "Cancel Sale";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // btnProcessPayment
            // 
            btnProcessPayment.BackColor = Color.FromArgb(22, 163, 74);
            btnProcessPayment.Cursor = Cursors.Hand;
            btnProcessPayment.Dock = DockStyle.Fill;
            btnProcessPayment.FlatAppearance.BorderSize = 0;
            btnProcessPayment.FlatStyle = FlatStyle.Flat;
            btnProcessPayment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProcessPayment.ForeColor = Color.White;
            btnProcessPayment.Location = new Point(3, 3);
            btnProcessPayment.Name = "btnProcessPayment";
            btnProcessPayment.Size = new Size(305, 46);
            btnProcessPayment.TabIndex = 43;
            btnProcessPayment.Text = "Process Payment";
            btnProcessPayment.UseVisualStyleBackColor = false;
            btnProcessPayment.Click += btnProcessPayment_Click;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Left;
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label12.Location = new Point(23, 99);
            label12.Name = "label12";
            label12.Size = new Size(73, 33);
            label12.TabIndex = 42;
            label12.Text = "Payable Amount:";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Left;
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label11.Location = new Point(23, 72);
            label11.Name = "label11";
            label11.Size = new Size(80, 21);
            label11.TabIndex = 41;
            label11.Text = "Net Total:";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Left;
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label10.Location = new Point(23, 39);
            label10.Name = "label10";
            label10.Size = new Size(78, 21);
            label10.TabIndex = 40;
            label10.Text = "Discount:";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Left;
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label9.Location = new Point(23, 6);
            label9.Name = "label9";
            label9.Size = new Size(83, 21);
            label9.TabIndex = 39;
            label9.Text = "Cart Total:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(248, 25);
            label8.TabIndex = 38;
            label8.Text = "TRANSACTION SUMMARY";
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToOrderColumns = true;
            dgvCart.AllowUserToResizeRows = false;
            dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { ID, ProductName, Price, Qty, Subtotal, btnAddQty, btnSubQty, btnDelete });
            dgvCart.Location = new Point(3, 28);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvCart.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(914, 332);
            dgvCart.TabIndex = 37;
            dgvCart.CellContentClick += dgvCart_CellContentClick;
            dgvCart.CellMouseMove += dgvCart_CellMouseMove;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.Name = "ID";
            ID.ReadOnly = true;
            ID.Visible = false;
            // 
            // ProductName
            // 
            ProductName.FillWeight = 92.9780045F;
            ProductName.HeaderText = "Product Name";
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            // 
            // Price
            // 
            Price.FillWeight = 92.9780045F;
            Price.HeaderText = "Price";
            Price.Name = "Price";
            Price.ReadOnly = true;
            // 
            // Qty
            // 
            Qty.FillWeight = 92.9780045F;
            Qty.HeaderText = "Qty";
            Qty.Name = "Qty";
            Qty.ReadOnly = true;
            // 
            // Subtotal
            // 
            Subtotal.FillWeight = 92.9780045F;
            Subtotal.HeaderText = "Subtotal";
            Subtotal.Name = "Subtotal";
            Subtotal.ReadOnly = true;
            // 
            // btnAddQty
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(128, 255, 128);
            btnAddQty.DefaultCellStyle = dataGridViewCellStyle2;
            btnAddQty.FillWeight = 92.9780045F;
            btnAddQty.HeaderText = "+";
            btnAddQty.Name = "btnAddQty";
            btnAddQty.ReadOnly = true;
            btnAddQty.UseColumnTextForButtonValue = true;
            // 
            // btnSubQty
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(255, 128, 128);
            btnSubQty.DefaultCellStyle = dataGridViewCellStyle3;
            btnSubQty.FillWeight = 92.9780045F;
            btnSubQty.HeaderText = "-";
            btnSubQty.Name = "btnSubQty";
            btnSubQty.ReadOnly = true;
            btnSubQty.UseColumnTextForButtonValue = true;
            // 
            // btnDelete
            // 
            btnDelete.FillWeight = 142.131973F;
            btnDelete.HeaderText = "";
            btnDelete.Image = Properties.Resources.trash_solid;
            btnDelete.ImageLayout = DataGridViewImageCellLayout.Zoom;
            btnDelete.Name = "btnDelete";
            btnDelete.ReadOnly = true;
            btnDelete.Resizable = DataGridViewTriState.False;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label7.Location = new Point(1, 4);
            label7.Name = "label7";
            label7.Size = new Size(90, 21);
            label7.TabIndex = 36;
            label7.Text = "SALE CART";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Location = new Point(12, 73);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(244, 23);
            txtSearch.TabIndex = 35;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(9, 41);
            label6.Name = "label6";
            label6.Size = new Size(217, 21);
            label6.TabIndex = 34;
            label6.Text = "Scan Barcode or Search (F2):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(7, 8);
            label4.Name = "label4";
            label4.Size = new Size(162, 21);
            label4.TabIndex = 31;
            label4.Text = "Customer (Optional):";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1243, 90);
            panel2.TabIndex = 26;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold);
            label2.Location = new Point(6, 9);
            label2.Name = "label2";
            label2.Size = new Size(238, 37);
            label2.TabIndex = 8;
            label2.Text = "Sales  && Payments";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F);
            label3.Location = new Point(12, 53);
            label3.Name = "label3";
            label3.Size = new Size(118, 20);
            label3.TabIndex = 9;
            label3.Text = "Create New Sale";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label6);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(929, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(311, 144);
            panel1.TabIndex = 50;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(dgvProducts);
            panel3.Controls.Add(cmbCustomer);
            panel3.Controls.Add(label4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(920, 144);
            panel3.TabIndex = 51;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { ProductID, ProductName1, Price1, CurrentStock1 });
            dgvProducts.Cursor = Cursors.Hand;
            dgvProducts.GridColor = SystemColors.Window;
            dgvProducts.Location = new Point(4, 63);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(913, 78);
            dgvProducts.TabIndex = 33;
            dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;
            // 
            // ProductID
            // 
            ProductID.DataPropertyName = "ProductID";
            ProductID.HeaderText = "Product ID";
            ProductID.Name = "ProductID";
            ProductID.ReadOnly = true;
            ProductID.Visible = false;
            // 
            // ProductName1
            // 
            ProductName1.DataPropertyName = "ProductName1";
            ProductName1.HeaderText = "Product Name";
            ProductName1.Name = "ProductName1";
            ProductName1.ReadOnly = true;
            // 
            // Price1
            // 
            Price1.DataPropertyName = "Price1";
            Price1.HeaderText = "Price";
            Price1.Name = "Price1";
            Price1.ReadOnly = true;
            // 
            // CurrentStock1
            // 
            CurrentStock1.DataPropertyName = "CurrentStock1";
            CurrentStock1.HeaderText = "Current Stock";
            CurrentStock1.Name = "CurrentStock1";
            CurrentStock1.ReadOnly = true;
            // 
            // cmbCustomer
            // 
            cmbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(9, 34);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(330, 23);
            cmbCustomer.TabIndex = 32;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(label7);
            panel4.Controls.Add(dgvCart);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 153);
            panel4.Name = "panel4";
            panel4.Size = new Size(920, 363);
            panel4.TabIndex = 52;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(tableLayoutPanel3);
            panel5.Controls.Add(tableLayoutPanel2);
            panel5.Controls.Add(label8);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(929, 153);
            panel5.Name = "panel5";
            panel5.Size = new Size(311, 363);
            panel5.TabIndex = 53;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.AutoScroll = true;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(label1, 0, 5);
            tableLayoutPanel3.Controls.Add(chkPaymentMethod, 1, 6);
            tableLayoutPanel3.Controls.Add(lblChange, 0, 4);
            tableLayoutPanel3.Controls.Add(label12, 0, 3);
            tableLayoutPanel3.Controls.Add(lblNetTotal, 1, 2);
            tableLayoutPanel3.Controls.Add(label11, 0, 2);
            tableLayoutPanel3.Controls.Add(lblDiscount, 1, 1);
            tableLayoutPanel3.Controls.Add(label10, 0, 1);
            tableLayoutPanel3.Controls.Add(label9, 0, 0);
            tableLayoutPanel3.Controls.Add(lblCartTotal, 1, 0);
            tableLayoutPanel3.Controls.Add(lblPayable, 1, 3);
            tableLayoutPanel3.Controls.Add(lblChangeDue, 1, 4);
            tableLayoutPanel3.Controls.Add(txtAmountTendered, 1, 5);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 25);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.Padding = new Padding(20, 0, 20, 0);
            tableLayoutPanel3.RowCount = 7;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel3.Size = new Size(311, 233);
            tableLayoutPanel3.TabIndex = 52;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(23, 165);
            label1.Name = "label1";
            label1.Size = new Size(83, 33);
            label1.TabIndex = 42;
            label1.Text = "Amount Tendered:";
            // 
            // chkPaymentMethod
            // 
            chkPaymentMethod.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            chkPaymentMethod.Appearance = Appearance.Button;
            chkPaymentMethod.BackColor = Color.FromArgb(22, 163, 74);
            chkPaymentMethod.ForeColor = SystemColors.ControlLightLight;
            chkPaymentMethod.Location = new Point(158, 203);
            chkPaymentMethod.Name = "chkPaymentMethod";
            chkPaymentMethod.Size = new Size(130, 24);
            chkPaymentMethod.TabIndex = 50;
            chkPaymentMethod.Text = "CASH";
            chkPaymentMethod.TextAlign = ContentAlignment.MiddleCenter;
            chkPaymentMethod.UseVisualStyleBackColor = false;
            chkPaymentMethod.CheckedChanged += chkPaymentMethod_CheckedChanged;
            // 
            // lblChange
            // 
            lblChange.Anchor = AnchorStyles.Left;
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblChange.Location = new Point(23, 138);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(69, 21);
            lblChange.TabIndex = 42;
            lblChange.Text = "Change:";
            // 
            // lblChangeDue
            // 
            lblChangeDue.Anchor = AnchorStyles.Right;
            lblChangeDue.AutoSize = true;
            lblChangeDue.Font = new Font("Segoe UI", 11F);
            lblChangeDue.Location = new Point(228, 138);
            lblChangeDue.Name = "lblChangeDue";
            lblChangeDue.Size = new Size(60, 20);
            lblChangeDue.TabIndex = 48;
            lblChangeDue.Text = "0000.00";
            // 
            // txtAmountTendered
            // 
            txtAmountTendered.Anchor = AnchorStyles.Right;
            txtAmountTendered.Location = new Point(247, 170);
            txtAmountTendered.Name = "txtAmountTendered";
            txtAmountTendered.Size = new Size(41, 23);
            txtAmountTendered.TabIndex = 51;
            txtAmountTendered.TextChanged += txtAmountTendered_TextChanged;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Controls.Add(btnProcessPayment, 0, 0);
            tableLayoutPanel2.Controls.Add(button9, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Bottom;
            tableLayoutPanel2.Location = new Point(0, 258);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(311, 105);
            tableLayoutPanel2.TabIndex = 49;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 74.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.5F));
            tableLayoutPanel1.Controls.Add(panel3, 0, 0);
            tableLayoutPanel1.Controls.Add(panel5, 1, 1);
            tableLayoutPanel1.Controls.Add(panel1, 1, 0);
            tableLayoutPanel1.Controls.Add(panel4, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 90);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1243, 519);
            tableLayoutPanel1.TabIndex = 54;
            // 
            // UC_Payment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel2);
            Name = "UC_Payment";
            Size = new Size(1243, 609);
            Load += UC_Payment_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblPayable;
        private Label lblNetTotal;
        private Label lblDiscount;
        private Label lblCartTotal;
        private Button button9;
        private Button btnProcessPayment;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private DataGridView dgvCart;
        private Label label7;
        private TextBox txtSearch;
        private Label label6;
        private Label label4;
        private Panel panel2;
        private Label label2;
        private Label label3;
        private Panel panel1;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private ComboBox cmbCustomer;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Qty;
        private DataGridViewTextBoxColumn Subtotal;
        private DataGridViewButtonColumn btnAddQty;
        private DataGridViewButtonColumn btnSubQty;
        private DataGridViewImageColumn btnDelete;
        private DataGridView dgvProducts;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn ProductName1;
        private DataGridViewTextBoxColumn Price1;
        private DataGridViewTextBoxColumn CurrentStock1;
        private CheckBox chkPaymentMethod;
        private TextBox txtAmountTendered;
        private Label lblChange;
        private Label lblChangeDue;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel3;
    }
}
