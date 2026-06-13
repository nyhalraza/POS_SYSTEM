namespace POS_SYSTEM
{
    partial class UC_CustomerManager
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
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            txtSearch = new TextBox();
            label1 = new Label();
            dgvCustomers = new DataGridView();
            CustomerID = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            RegistrationDate = new DataGridViewTextBoxColumn();
            label3 = new Label();
            panel4 = new Panel();
            txtMemberStatus = new TextBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            button8 = new Button();
            btnClear = new Button();
            button9 = new Button();
            button10 = new Button();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtCustomerName = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            panel3 = new Panel();
            label2 = new Label();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            panel4.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1278, 680);
            panel1.TabIndex = 20;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 74.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.5F));
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(panel4, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 90);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1278, 590);
            tableLayoutPanel1.TabIndex = 20;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.None;
            panel2.Controls.Add(txtSearch);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(dgvCustomers);
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(946, 584);
            panel2.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(674, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(267, 23);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(521, 6);
            label1.Name = "label1";
            label1.Size = new Size(151, 15);
            label1.TabIndex = 6;
            label1.Text = "Search Customer by Name:";
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToOrderColumns = true;
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { CustomerID, FullName, Phone, Email, RegistrationDate });
            dgvCustomers.Location = new Point(4, 27);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(937, 552);
            dgvCustomers.TabIndex = 5;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // CustomerID
            // 
            CustomerID.DataPropertyName = "CustomerID";
            CustomerID.HeaderText = "Customer ID";
            CustomerID.Name = "CustomerID";
            CustomerID.Visible = false;
            // 
            // FullName
            // 
            FullName.DataPropertyName = "FullName";
            FullName.HeaderText = "Full Name";
            FullName.Name = "FullName";
            FullName.ReadOnly = true;
            // 
            // Phone
            // 
            Phone.DataPropertyName = "Phone";
            Phone.HeaderText = "Phone";
            Phone.Name = "Phone";
            Phone.ReadOnly = true;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // RegistrationDate
            // 
            RegistrationDate.DataPropertyName = "RegistrationDate";
            RegistrationDate.HeaderText = "RegistrationDate";
            RegistrationDate.Name = "RegistrationDate";
            RegistrationDate.ReadOnly = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(4, 3);
            label3.Name = "label3";
            label3.Size = new Size(110, 21);
            label3.TabIndex = 5;
            label3.Text = "Customer List";
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.None;
            panel4.Controls.Add(txtMemberStatus);
            panel4.Controls.Add(tableLayoutPanel2);
            panel4.Controls.Add(txtEmail);
            panel4.Controls.Add(txtPhone);
            panel4.Controls.Add(txtCustomerName);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(label5);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(955, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(320, 584);
            panel4.TabIndex = 19;
            // 
            // txtMemberStatus
            // 
            txtMemberStatus.Location = new Point(8, 182);
            txtMemberStatus.Name = "txtMemberStatus";
            txtMemberStatus.ReadOnly = true;
            txtMemberStatus.Size = new Size(303, 23);
            txtMemberStatus.TabIndex = 20;
            txtMemberStatus.Visible = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(button8, 0, 0);
            tableLayoutPanel2.Controls.Add(btnClear, 1, 1);
            tableLayoutPanel2.Controls.Add(button9, 1, 0);
            tableLayoutPanel2.Controls.Add(button10, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Bottom;
            tableLayoutPanel2.Location = new Point(0, 499);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(318, 83);
            tableLayoutPanel2.TabIndex = 19;
            // 
            // button8
            // 
            button8.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button8.BackColor = Color.FromArgb(22, 163, 74);
            button8.Cursor = Cursors.Hand;
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button8.ForeColor = Color.White;
            button8.Location = new Point(3, 3);
            button8.Name = "button8";
            button8.Size = new Size(153, 35);
            button8.TabIndex = 15;
            button8.Text = "Add New";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnClear.BackColor = Color.FromArgb(100, 116, 139);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(162, 44);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(153, 36);
            btnClear.TabIndex = 18;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // button9
            // 
            button9.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button9.BackColor = Color.FromArgb(79, 70, 229);
            button9.Cursor = Cursors.Hand;
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button9.ForeColor = Color.White;
            button9.Location = new Point(162, 3);
            button9.Name = "button9";
            button9.Size = new Size(153, 35);
            button9.TabIndex = 16;
            button9.Text = "Edit Customer";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button10
            // 
            button10.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button10.BackColor = Color.FromArgb(185, 28, 28);
            button10.Cursor = Cursors.Hand;
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button10.ForeColor = Color.White;
            button10.Location = new Point(3, 44);
            button10.Name = "button10";
            button10.Size = new Size(153, 36);
            button10.TabIndex = 17;
            button10.Text = "Delete Customer";
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(8, 144);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(304, 23);
            txtEmail.TabIndex = 13;
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.Location = new Point(9, 84);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(303, 23);
            txtPhone.TabIndex = 12;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerName.Location = new Point(9, 31);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(303, 23);
            txtCustomerName.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label7.Location = new Point(4, 120);
            label7.Name = "label7";
            label7.Size = new Size(116, 21);
            label7.TabIndex = 8;
            label7.Text = "Email Address:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(4, 62);
            label6.Name = "label6";
            label6.Size = new Size(125, 21);
            label6.TabIndex = 7;
            label6.Text = "Phone Number:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(4, 7);
            label5.Name = "label5";
            label5.Size = new Size(132, 21);
            label5.TabIndex = 6;
            label5.Text = "Customer Name:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(241, 245, 249);
            panel3.BorderStyle = BorderStyle.None;
            panel3.Controls.Add(label2);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1278, 90);
            panel3.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 9);
            label2.Name = "label2";
            label2.Size = new Size(306, 37);
            label2.TabIndex = 5;
            label2.Text = "Customer Management";
            // 
            // UC_CustomerManager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "UC_CustomerManager";
            Size = new Size(1278, 680);
            Load += UC_CustomerManager_Load;
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel3;
        private Label label2;
        private Panel panel2;
        private DataGridView dgvCustomers;
        private Label label3;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel4;
        private Button btnClear;
        private Button button10;
        private Button button9;
        private Button button8;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtCustomerName;
        private Label label7;
        private Label label6;
        private Label label5;
        private TableLayoutPanel tableLayoutPanel2;
        private TextBox txtSearch;
        private Label label1;
        private TextBox txtMemberStatus;
        private DataGridViewTextBoxColumn CustomerID;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn RegistrationDate;
    }
}
