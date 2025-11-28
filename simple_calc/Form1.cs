using System;
using System.Drawing;
using System.Windows.Forms;

namespace simple_calc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeDashboard();
            ApplyModernStyling();
            StyleDataGridView(); // Only style, no data loading
        }

        private void InitializeDashboard()
        {
            progressBarMonthly.Value = 45;
            lblProgressText.Text = "45% of monthly goal";
            lblTotalSales.Text = "Total Sales: $2,250";

            tabControlMain.SelectedIndexChanged += TabControlMain_SelectedIndexChanged;
        }

        private void StyleDataGridView()
        {
            // Only apply styling, data is already in designer
            dataGridRecentSales.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle()
            {
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            dataGridRecentSales.EnableHeadersVisualStyles = false;
            dataGridRecentSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridRecentSales.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
        }

        private void UpdateDashboardMetrics()
        {
            lblProgressPercentage.Text = "45.2%";
            lblCurrentProfit.Text = "Current: $13,560";
            lblGoalAmount.Text = "Goal: $30,000";
            lblSalesCount.Text = "Total Sales: 89";
            lblAverageProfit.Text = "Avg Profit/Sale: $152.36";
            lblDaysRemaining.Text = "Days Remaining: 15";
        }

        private void TabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateHeaderText();
        }

        private void UpdateHeaderText()
        {
            string[] headers = {
                "Profit Calculator Dashboard",
                "Product Management",
                "Sales Recording",
                "Goal Setting & Tracking"
            };

            if (tabControlMain.SelectedIndex < headers.Length)
            {
                lblHeader.Text = headers[tabControlMain.SelectedIndex];
            }
        }

        private void ApplyModernStyling()
        {
            this.BackColor = Color.FromArgb(236, 240, 241);
            tabControlMain.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            panelProgress.BorderStyle = BorderStyle.FixedSingle;
            panelQuickStats.BorderStyle = BorderStyle.FixedSingle;
            panelTopProducts.BorderStyle = BorderStyle.FixedSingle;

            UpdateHeaderText();
        }

        private void Label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Monthly Profit Goal: $30,000\nCurrent Progress: $13,560 (45.2%)", "Goal Information");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Console.WriteLine("Form loaded successfully!");
        }

        private void dataGridRecentSales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelTopProducts_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}