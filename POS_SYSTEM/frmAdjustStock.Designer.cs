namespace POS_SYSTEM
{
    partial class frmAdjustStock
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            label2 = new Label();
            label3 = new Label();
            lblProductName = new TextBox();
            numStock = new NumericUpDown();
            btnSave = new Button();
            label5 = new Label();
            btnCancel = new Button();
            txtPrice = new TextBox();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(75, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(142, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add/Edit Product";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 46);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 1;
            label2.Text = "Product Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 82);
            label3.Name = "label3";
            label3.Size = new Size(82, 15);
            label3.TabIndex = 2;
            label3.Text = "Current Stock:";
            // 
            // lblProductName
            // 
            lblProductName.Location = new Point(105, 42);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(165, 23);
            lblProductName.TabIndex = 3;
            // 
            // numStock
            // 
            numStock.Location = new Point(105, 78);
            numStock.Name = "numStock";
            numStock.Size = new Size(165, 23);
            numStock.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(22, 163, 74);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(12, 202);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 23);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 117);
            label5.Name = "label5";
            label5.Size = new Size(36, 15);
            label5.TabIndex = 2;
            label5.Text = "Price:";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(185, 28, 28);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(150, 202);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 23);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(105, 110);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(165, 23);
            txtPrice.TabIndex = 3;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(105, 143);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(121, 23);
            cmbCategory.TabIndex = 6;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(12, 148);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(58, 15);
            lblCategory.TabIndex = 7;
            lblCategory.Text = "Category:";
            // 
            // frmAdjustStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 238);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(numStock);
            Controls.Add(txtPrice);
            Controls.Add(lblProductName);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAdjustStock";
            Text = "frmAdjustStock";
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label2;
        private Label label3;
        private TextBox lblProductName;
        private NumericUpDown numStock;
        private Button btnSave;
        private Label label5;
        private Button btnCancel;
        private TextBox txtPrice;
        private ComboBox cmbCategory;
        private Label lblCategory;
    }
}