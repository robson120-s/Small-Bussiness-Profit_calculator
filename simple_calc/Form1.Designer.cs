namespace simple_calc
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageDashboard;
        private System.Windows.Forms.TabPage tabPageProducts;
        private System.Windows.Forms.TabPage tabPageSales;
        private System.Windows.Forms.TabPage tabPageGoals;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblMonthlyProgress;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.ProgressBar progressBarMonthly;
        private System.Windows.Forms.Label lblProgressText;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Panel panelQuickStats;
        private System.Windows.Forms.Panel panelProgress;
        private System.Windows.Forms.DataGridView dataGridRecentSales;
        private System.Windows.Forms.Label lblGoalAmount;
        private System.Windows.Forms.Label lblCurrentProfit;
        private System.Windows.Forms.Label lblProgressPercentage;
        private System.Windows.Forms.Label lblSalesCount;
        private System.Windows.Forms.Label lblAverageProfit;
        private System.Windows.Forms.Label lblDaysRemaining;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelStats = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblProgressText = new System.Windows.Forms.Label();
            this.progressBarMonthly = new System.Windows.Forms.ProgressBar();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblMonthlyProgress = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageDashboard = new System.Windows.Forms.TabPage();
            this.panelQuickStats = new System.Windows.Forms.Panel();
            this.lblDaysRemaining = new System.Windows.Forms.Label();
            this.lblAverageProfit = new System.Windows.Forms.Label();
            this.lblSalesCount = new System.Windows.Forms.Label();
            this.panelProgress = new System.Windows.Forms.Panel();
            this.lblProgressPercentage = new System.Windows.Forms.Label();
            this.lblCurrentProfit = new System.Windows.Forms.Label();
            this.lblGoalAmount = new System.Windows.Forms.Label();
            this.dataGridRecentSales = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPageProducts = new System.Windows.Forms.TabPage();
            this.tabPageSales = new System.Windows.Forms.TabPage();
            this.tabPageGoals = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.product3 = new System.Windows.Forms.Label();
            this.product2 = new System.Windows.Forms.Label();
            this.product1 = new System.Windows.Forms.Label();
            this.topProductsTitle = new System.Windows.Forms.Label();
            this.panelTopProducts = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabPageDashboard.SuspendLayout();
            this.panelQuickStats.SuspendLayout();
            this.panelProgress.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridRecentSales)).BeginInit();
            this.panelTopProducts.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelSidebar.Controls.Add(this.panelStats);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(227, 479);
            this.panelSidebar.TabIndex = 0;
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.panelStats.Controls.Add(this.label1);
            this.panelStats.Controls.Add(this.lblProgressText);
            this.panelStats.Controls.Add(this.progressBarMonthly);
            this.panelStats.Controls.Add(this.lblTotalSales);
            this.panelStats.Controls.Add(this.lblMonthlyProgress);
            this.panelStats.Location = new System.Drawing.Point(10, 120);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(200, 162);
            this.panelStats.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(11, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 22);
            this.label1.TabIndex = 5;
            this.label1.Text = "Total Goal: 30000$";
            // 
            // lblProgressText
            // 
            this.lblProgressText.AutoSize = true;
            this.lblProgressText.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblProgressText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.lblProgressText.Location = new System.Drawing.Point(15, 83);
            this.lblProgressText.Name = "lblProgressText";
            this.lblProgressText.Size = new System.Drawing.Size(68, 13);
            this.lblProgressText.TabIndex = 4;
            this.lblProgressText.Text = "45% of goal";
            // 
            // progressBarMonthly
            // 
            this.progressBarMonthly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.progressBarMonthly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.progressBarMonthly.Location = new System.Drawing.Point(15, 60);
            this.progressBarMonthly.Name = "progressBarMonthly";
            this.progressBarMonthly.Size = new System.Drawing.Size(163, 20);
            this.progressBarMonthly.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBarMonthly.TabIndex = 3;
            this.progressBarMonthly.Value = 45;
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.Font = new System.Drawing.Font("Modern No. 20", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSales.ForeColor = System.Drawing.Color.White;
            this.lblTotalSales.Location = new System.Drawing.Point(12, 127);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(90, 17);
            this.lblTotalSales.TabIndex = 2;
            this.lblTotalSales.Text = "Total Sales: 0";
            // 
            // lblMonthlyProgress
            // 
            this.lblMonthlyProgress.AutoSize = true;
            this.lblMonthlyProgress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMonthlyProgress.ForeColor = System.Drawing.Color.White;
            this.lblMonthlyProgress.Location = new System.Drawing.Point(15, 30);
            this.lblMonthlyProgress.Name = "lblMonthlyProgress";
            this.lblMonthlyProgress.Size = new System.Drawing.Size(127, 19);
            this.lblMonthlyProgress.TabIndex = 1;
            this.lblMonthlyProgress.Text = "Monthly Progress";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(227, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(659, 60);
            this.panelHeader.TabIndex = 1;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(20, 15);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(302, 30);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Profit Calculator Dashboard";
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPageDashboard);
            this.tabControlMain.Controls.Add(this.tabPageProducts);
            this.tabControlMain.Controls.Add(this.tabPageSales);
            this.tabControlMain.Controls.Add(this.tabPageGoals);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.ItemSize = new System.Drawing.Size(120, 30);
            this.tabControlMain.Location = new System.Drawing.Point(227, 60);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(659, 419);
            this.tabControlMain.TabIndex = 2;
            // 
            // tabPageDashboard
            // 
            this.tabPageDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.tabPageDashboard.Controls.Add(this.label2);
            this.tabPageDashboard.Controls.Add(this.panelQuickStats);
            this.tabPageDashboard.Controls.Add(this.panelProgress);
            this.tabPageDashboard.Controls.Add(this.dataGridRecentSales);
            this.tabPageDashboard.Location = new System.Drawing.Point(4, 34);
            this.tabPageDashboard.Name = "tabPageDashboard";
            this.tabPageDashboard.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDashboard.Size = new System.Drawing.Size(651, 381);
            this.tabPageDashboard.TabIndex = 0;
            this.tabPageDashboard.Text = "Dashboard";
            // 
            // panelQuickStats
            // 
            this.panelQuickStats.BackColor = System.Drawing.Color.White;
            this.panelQuickStats.Controls.Add(this.lblDaysRemaining);
            this.panelQuickStats.Controls.Add(this.lblAverageProfit);
            this.panelQuickStats.Controls.Add(this.lblSalesCount);
            this.panelQuickStats.Location = new System.Drawing.Point(342, 20);
            this.panelQuickStats.Name = "panelQuickStats";
            this.panelQuickStats.Size = new System.Drawing.Size(238, 150);
            this.panelQuickStats.TabIndex = 1;
            // 
            // lblDaysRemaining
            // 
            this.lblDaysRemaining.AutoSize = true;
            this.lblDaysRemaining.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaysRemaining.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblDaysRemaining.Location = new System.Drawing.Point(30, 110);
            this.lblDaysRemaining.Name = "lblDaysRemaining";
            this.lblDaysRemaining.Size = new System.Drawing.Size(160, 21);
            this.lblDaysRemaining.TabIndex = 2;
            this.lblDaysRemaining.Text = "Days Remaining: 15";
            // 
            // lblAverageProfit
            // 
            this.lblAverageProfit.AutoSize = true;
            this.lblAverageProfit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverageProfit.ForeColor = System.Drawing.Color.Black;
            this.lblAverageProfit.Location = new System.Drawing.Point(30, 66);
            this.lblAverageProfit.Name = "lblAverageProfit";
            this.lblAverageProfit.Size = new System.Drawing.Size(192, 21);
            this.lblAverageProfit.TabIndex = 1;
            this.lblAverageProfit.Text = "Avg Profit/Sale: $152.36";
            // 
            // lblSalesCount
            // 
            this.lblSalesCount.AutoSize = true;
            this.lblSalesCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesCount.ForeColor = System.Drawing.Color.Black;
            this.lblSalesCount.Location = new System.Drawing.Point(30, 30);
            this.lblSalesCount.Name = "lblSalesCount";
            this.lblSalesCount.Size = new System.Drawing.Size(117, 21);
            this.lblSalesCount.TabIndex = 0;
            this.lblSalesCount.Text = "Total Sales: 89";
            // 
            // panelProgress
            // 
            this.panelProgress.BackColor = System.Drawing.Color.White;
            this.panelProgress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelProgress.Controls.Add(this.lblProgressPercentage);
            this.panelProgress.Controls.Add(this.lblCurrentProfit);
            this.panelProgress.Controls.Add(this.lblGoalAmount);
            this.panelProgress.Controls.Add(this.panelTopProducts);
            this.panelProgress.Location = new System.Drawing.Point(20, 20);
            this.panelProgress.Name = "panelProgress";
            this.panelProgress.Size = new System.Drawing.Size(300, 150);
            this.panelProgress.TabIndex = 0;
            // 
            // lblProgressPercentage
            // 
            this.lblProgressPercentage.AutoSize = true;
            this.lblProgressPercentage.Font = new System.Drawing.Font("Modern No. 20", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgressPercentage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblProgressPercentage.Location = new System.Drawing.Point(20, 20);
            this.lblProgressPercentage.Name = "lblProgressPercentage";
            this.lblProgressPercentage.Size = new System.Drawing.Size(87, 34);
            this.lblProgressPercentage.TabIndex = 0;
            this.lblProgressPercentage.Text = "45.2%";
            // 
            // lblCurrentProfit
            // 
            this.lblCurrentProfit.AutoSize = true;
            this.lblCurrentProfit.Font = new System.Drawing.Font("Lucida Fax", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentProfit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCurrentProfit.Location = new System.Drawing.Point(23, 75);
            this.lblCurrentProfit.Name = "lblCurrentProfit";
            this.lblCurrentProfit.Size = new System.Drawing.Size(145, 18);
            this.lblCurrentProfit.TabIndex = 1;
            this.lblCurrentProfit.Text = "Current: $13,560";
            // 
            // lblGoalAmount
            // 
            this.lblGoalAmount.AutoSize = true;
            this.lblGoalAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGoalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.lblGoalAmount.Location = new System.Drawing.Point(23, 100);
            this.lblGoalAmount.Name = "lblGoalAmount";
            this.lblGoalAmount.Size = new System.Drawing.Size(106, 21);
            this.lblGoalAmount.TabIndex = 2;
            this.lblGoalAmount.Text = "Goal: $30,000";
            // 
            // dataGridRecentSales
            // 
            this.dataGridRecentSales.BackgroundColor = System.Drawing.Color.White;
            this.dataGridRecentSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridRecentSales.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.dataGridRecentSales.Location = new System.Drawing.Point(21, 228);
            this.dataGridRecentSales.Name = "dataGridRecentSales";
            this.dataGridRecentSales.Size = new System.Drawing.Size(559, 134);
            this.dataGridRecentSales.TabIndex = 2;
            this.dataGridRecentSales.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridRecentSales_CellContentClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Date";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Product";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Qty";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Amount";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Profit";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // tabPageProducts
            // 
            this.tabPageProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.tabPageProducts.Location = new System.Drawing.Point(4, 34);
            this.tabPageProducts.Name = "tabPageProducts";
            this.tabPageProducts.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageProducts.Size = new System.Drawing.Size(609, 370);
            this.tabPageProducts.TabIndex = 1;
            this.tabPageProducts.Text = "Products";
            // 
            // tabPageSales
            // 
            this.tabPageSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.tabPageSales.Location = new System.Drawing.Point(4, 34);
            this.tabPageSales.Name = "tabPageSales";
            this.tabPageSales.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSales.Size = new System.Drawing.Size(609, 370);
            this.tabPageSales.TabIndex = 2;
            this.tabPageSales.Text = "Sales";
            // 
            // tabPageGoals
            // 
            this.tabPageGoals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.tabPageGoals.Location = new System.Drawing.Point(4, 34);
            this.tabPageGoals.Name = "tabPageGoals";
            this.tabPageGoals.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGoals.Size = new System.Drawing.Size(609, 370);
            this.tabPageGoals.TabIndex = 3;
            this.tabPageGoals.Text = "Goals";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(234, 197);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 22);
            this.label2.TabIndex = 4;
            this.label2.Text = "RECENT SALES";
            // 
            // product3
            // 
            this.product3.Location = new System.Drawing.Point(0, 0);
            this.product3.Name = "product3";
            this.product3.Size = new System.Drawing.Size(100, 23);
            this.product3.TabIndex = 3;
            // 
            // product2
            // 
            this.product2.Location = new System.Drawing.Point(0, 0);
            this.product2.Name = "product2";
            this.product2.Size = new System.Drawing.Size(100, 23);
            this.product2.TabIndex = 2;
            // 
            // product1
            // 
            this.product1.Location = new System.Drawing.Point(0, 0);
            this.product1.Name = "product1";
            this.product1.Size = new System.Drawing.Size(100, 23);
            this.product1.TabIndex = 1;
            // 
            // topProductsTitle
            // 
            this.topProductsTitle.Location = new System.Drawing.Point(0, 0);
            this.topProductsTitle.Name = "topProductsTitle";
            this.topProductsTitle.Size = new System.Drawing.Size(100, 23);
            this.topProductsTitle.TabIndex = 0;
            // 
            // panelTopProducts
            // 
            this.panelTopProducts.Controls.Add(this.topProductsTitle);
            this.panelTopProducts.Controls.Add(this.product1);
            this.panelTopProducts.Controls.Add(this.product2);
            this.panelTopProducts.Controls.Add(this.product3);
            this.panelTopProducts.Location = new System.Drawing.Point(3, 3);
            this.panelTopProducts.Name = "panelTopProducts";
            this.panelTopProducts.Size = new System.Drawing.Size(292, 142);
            this.panelTopProducts.TabIndex = 3;
            this.panelTopProducts.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTopProducts_Paint);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(886, 479);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Small Business Profit Calculator";
            this.panelSidebar.ResumeLayout(false);
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabPageDashboard.ResumeLayout(false);
            this.tabPageDashboard.PerformLayout();
            this.panelQuickStats.ResumeLayout(false);
            this.panelQuickStats.PerformLayout();
            this.panelProgress.ResumeLayout(false);
            this.panelProgress.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridRecentSales)).EndInit();
            this.panelTopProducts.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelTopProducts;
        private System.Windows.Forms.Label topProductsTitle;
        private System.Windows.Forms.Label product1;
        private System.Windows.Forms.Label product2;
        private System.Windows.Forms.Label product3;
    }
}