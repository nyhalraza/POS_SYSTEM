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
    public partial class UC_Reports : UserControl
    {
        string connString = @"Server=.\SQLEXPRESS;Database=POS_DB;Integrated Security=True;TrustServerCertificate=True;";
        public UC_Reports()
        {
            InitializeComponent();
        }

        private void LoadReportData(DateTime start, DateTime end)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // 1. KPI & Summary via Stored Procedure (Revenue, Transactions, AOV, TopProduct in one call)
                using (SqlCommand cmd = new SqlCommand("sp_GetReportKPIs", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Start", start.Date);
                    cmd.Parameters.AddWithValue("@End", end.Date);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            lblTotalRevenue.Text = "$" + Convert.ToDecimal(rdr["Revenue"]).ToString("N2");
                            lblTotalTransactions.Text = rdr["Transactions"].ToString();
                            lblAVO.Text = "$" + Convert.ToDecimal(rdr["AOV"]).ToString("N2");
                            lblTopProduct.Text = rdr["TopProduct"]?.ToString() ?? "No Sales";
                        }
                    }
                }

                // 2. Chart Logic (Daily Trend — no SP available, keep inline)
                string chartQuery = @"SELECT CAST(SalesDate AS DATE) as d, SUM(TotalAmount) as t 
                              FROM Sales 
                              WHERE CAST(SalesDate AS DATE) BETWEEN @start AND @end
                              GROUP BY CAST(SalesDate AS DATE) ORDER BY d ASC";

                SqlDataAdapter sdaChart = new SqlDataAdapter(chartQuery, conn);
                sdaChart.SelectCommand.Parameters.AddWithValue("@start", start.Date);
                sdaChart.SelectCommand.Parameters.AddWithValue("@end", end.Date);
                DataTable dtChart = new DataTable();
                sdaChart.Fill(dtChart);

                chartDailySales.Series["Series1"].Points.Clear();
                foreach (DataRow r in dtChart.Rows)
                {
                    chartDailySales.Series["Series1"].Points.AddXY(Convert.ToDateTime(r["d"]).ToString("dd MMM"), r["t"]);
                }

                // 3. Detailed Grid via Stored Procedure
                using (SqlCommand gridCmd = new SqlCommand("sp_GetDetailedSalesReport", conn))
                {
                    gridCmd.CommandType = CommandType.StoredProcedure;
                    gridCmd.Parameters.AddWithValue("@Start", start.Date);
                    gridCmd.Parameters.AddWithValue("@End", end.Date);

                    SqlDataAdapter sdaGrid = new SqlDataAdapter(gridCmd);
                    DataTable dtGrid = new DataTable();
                    sdaGrid.Fill(dtGrid);
                    dgvReportData.DataSource = dtGrid;
                }
            }
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today;
            LoadReportData(dtpStart.Value, dtpEnd.Value);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dtpStart.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpEnd.Value = DateTime.Today;
            LoadReportData(dtpStart.Value, dtpEnd.Value);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvReportData.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV File (*.csv)|*.csv";
            sfd.FileName = $"Sales_Report_{DateTime.Now:yyyyMMdd}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();

                // Column Headers
                string[] columnNames = dgvReportData.Columns.Cast<DataGridViewColumn>().Select(column => column.HeaderText).ToArray();
                sb.AppendLine(string.Join(",", columnNames));

                // Data Rows
                foreach (DataGridViewRow row in dgvReportData.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string[] cells = row.Cells.Cast<DataGridViewCell>().Select(cell => "\"" + (cell.Value?.ToString()?.Replace("\"", "\"\"") ?? "") + "\"").ToArray();
                        sb.AppendLine(string.Join(",", cells));
                    }
                }

                System.IO.File.WriteAllText(sfd.FileName, sb.ToString());
                MessageBox.Show("Report exported successfully!", "Export Done");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today.AddDays(-1);
            dtpEnd.Value = DateTime.Today.AddDays(-1);
            LoadReportData(dtpStart.Value, dtpEnd.Value);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int diff = (int)DateTime.Today.DayOfWeek;
            dtpStart.Value = DateTime.Today.AddDays(-diff);
            dtpEnd.Value = DateTime.Today;
            LoadReportData(dtpStart.Value, dtpEnd.Value);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dtpStart.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpEnd.Value = DateTime.Today;
            LoadReportData(dtpStart.Value, dtpEnd.Value);
        }

        private void dtpStart_ValueChanged(object sender, EventArgs e)
        {
            LoadReportData(dtpStart.Value, dtpEnd.Value);
        }
    }
}
