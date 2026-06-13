namespace POS_SYSTEM
{
    public partial class Dashboard : Form
    {
        public string UserRole;
        public string DisplayName;
        public Dashboard(string role, string name)
        {
            InitializeComponent();
            UserRole = role;
            DisplayName = name;

            lblWelcome.Text = DisplayName;
        }

        private bool isLoggingOut = false;

        private void Dashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isLoggingOut)
            {
                Application.Exit();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to logout, {DisplayName}?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Clear session data
                GlobalData.CurrentUserID = 0;
                GlobalData.CurrentUserName = "";
                GlobalData.CurrentUserRole = "";

                isLoggingOut = true;
                this.Hide();

                LoginScreen login = new LoginScreen();
                login.Show();

                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UC_Dashboard dashboard = new UC_Dashboard();

            // Call the helper method to display it
            addUserControl(dashboard);
        }

        private void addUserControl(UserControl uc)
        {
            // 1. Clear whatever is currently in the middle panel
            panel9.Controls.Clear();

            // 2. Make the new screen fill the whole panel
            uc.Dock = DockStyle.Fill;

            // 3. Add it to the panel and bring it to the front
            panel9.Controls.Add(uc);
            uc.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Create an instance of your Products screen
            UC_Products productsScreen = new UC_Products();

            // Call the helper method to display it
            addUserControl(productsScreen);
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            UC_Dashboard mainStats = new UC_Dashboard();
            addUserControl(mainStats);
            if (GlobalData.CurrentUserRole == "Admin")
            {
                button8.Visible = true;
            }
            else
            {
                button8.Visible = false;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UC_Inventory inventoryScreen = new UC_Inventory();
            addUserControl(inventoryScreen);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            UC_Reports reportsScreen = new UC_Reports();
            addUserControl(reportsScreen);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UC_CustomerManager cmScreen = new UC_CustomerManager();
            addUserControl(cmScreen);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UC_Payment paymentScreen = new UC_Payment();
            addUserControl(paymentScreen);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            UC_UserManager umScreen = new UC_UserManager();
            addUserControl(umScreen);
        }
    }
}
