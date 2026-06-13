using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace POS_SYSTEM
{
    public partial class UC_Dashboard : UserControl
    {
        public UC_Dashboard()
        {
            InitializeComponent();
        }

        

        public void LoadDashboardData()
        {
            string connString = @"Server=.\SQLEXPRESS;Database=POS_DB;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // 1. Load the 4 Key Metrics (Numbers)
                    lblTotalProducts.Text = GetScalar(conn, "SELECT COUNT(*) FROM Products");
                    lblLowStock.Text = GetScalar(conn, "SELECT COUNT(*) FROM Products WHERE CurrentStock < 10");
                    lblTodaySales.Text = "$" + GetScalar(conn, "SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales WHERE CAST(SalesDate AS DATE) = CAST(GETDATE() AS DATE)");
                    lblActiveCustomers.Text = GetScalar(conn, "SELECT COUNT(*) FROM Customers");

                    // 2. Populate the Stock Alerts Grid
                    string query = "SELECT ProductName, CurrentStock, 'LOW' AS Status FROM Products WHERE CurrentStock < 10";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataTable dtAlerts = new DataTable();
                    sda.Fill(dtAlerts);
                    dgvStockAlerts.AutoGenerateColumns = false;
                    dgvStockAlerts.DataSource = dtAlerts;

                    // 3. Populate the Weekly Sales Chart
                    LoadSalesChart(conn);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dashboard Error: " + ex.Message);
                }
                this.Refresh();
            }
        }

        // Helper method to get a single number/value from SQL
        private string GetScalar(SqlConnection conn, string query)
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                return cmd.ExecuteScalar()?.ToString() ?? "0";
            }
        }
        private void LoadSalesChart(SqlConnection conn)
        {
            string chartQuery = @"
                    SELECT CAST(SalesDate AS DATE) as Day, SUM(TotalAmount) as Total 
                    FROM Sales 
                    WHERE SalesDate >= DATEADD(DAY, -7, GETDATE()) 
                    GROUP BY CAST(SalesDate AS DATE) 
                    ORDER BY Day ASC";

            SqlDataAdapter sda = new SqlDataAdapter(chartQuery, conn);
            DataTable dtChart = new DataTable();
            sda.Fill(dtChart);

            // 1. Chart Styling (The "Pro" Look)
            var series = chartSales.Series["Series1"];
            series.Points.Clear();
            series.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series.IsValueShownAsLabel = true; // Shows the $ amount on top of the bar
            series["PointWidth"] = "0.6";      // Makes the bars look sleeker

            foreach (DataRow row in dtChart.Rows)
            {
                // 2. PASS THE DATETIME DIRECTLY, NOT A STRING
                DateTime saleDay = Convert.ToDateTime(row["Day"]);
                series.Points.AddXY(saleDay, row["Total"]);
            }

            // 3. Format the X-Axis so it doesn't show "12:00:00 AM"
            chartSales.ChartAreas[0].AxisX.LabelStyle.Format = "MMM dd"; // e.Store: Apr 29
            chartSales.ChartAreas[0].AxisX.Interval = 1;
        }

        private void UC_Dashboard_Load_1(object sender, EventArgs e)
        {
            LoadDashboardData();

        }


    }
}
