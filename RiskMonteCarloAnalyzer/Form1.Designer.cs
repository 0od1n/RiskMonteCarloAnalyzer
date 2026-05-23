namespace RiskMonteCarloAnalyzer
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbResults = new GroupBox();
            lblTableTitle = new Label();
            lblChartTitle = new Label();
            pnlChart = new Panel();
            dgvResults = new DataGridView();
            lblValueAtRiskValue = new Label();
            lblRiskLevelValue = new Label();
            lblLossProbabilityValue = new Label();
            lblMaxProfitValue = new Label();
            lblMinProfitValue = new Label();
            lblAverageProfitValue = new Label();
            lblValueAtRisk = new Label();
            lblRiskLevel = new Label();
            lblLossProbability = new Label();
            lblMaxProfit = new Label();
            lblMinProfit = new Label();
            lblAverageProfit = new Label();
            gbInput = new GroupBox();
            txtRiskThreshold = new TextBox();
            lblRiskThreshold = new Label();
            txtSimulationCount = new TextBox();
            lblSimulationCount = new Label();
            txtMaxExpense = new TextBox();
            lblMaxExpense = new Label();
            txtMostExpense = new TextBox();
            lblMostExpense = new Label();
            txtMinExpense = new TextBox();
            lblMinExpense = new Label();
            txtMaxIncome = new TextBox();
            lblMaxIncome = new Label();
            txtMostIncome = new TextBox();
            lblMostIncome = new Label();
            txtMinIncome = new TextBox();
            lblMinIncome = new Label();
            btnRun = new Button();
            btnClear = new Button();
            btnExportCsv = new Button();
            btnAbout = new Button();
            gbResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            gbInput.SuspendLayout();
            SuspendLayout();
            // 
            // gbResults
            // 
            gbResults.BackColor = SystemColors.ButtonFace;
            gbResults.Controls.Add(lblTableTitle);
            gbResults.Controls.Add(lblChartTitle);
            gbResults.Controls.Add(pnlChart);
            gbResults.Controls.Add(dgvResults);
            gbResults.Controls.Add(lblValueAtRiskValue);
            gbResults.Controls.Add(lblRiskLevelValue);
            gbResults.Controls.Add(lblLossProbabilityValue);
            gbResults.Controls.Add(lblMaxProfitValue);
            gbResults.Controls.Add(lblMinProfitValue);
            gbResults.Controls.Add(lblAverageProfitValue);
            gbResults.Controls.Add(lblValueAtRisk);
            gbResults.Controls.Add(lblRiskLevel);
            gbResults.Controls.Add(lblLossProbability);
            gbResults.Controls.Add(lblMaxProfit);
            gbResults.Controls.Add(lblMinProfit);
            gbResults.Controls.Add(lblAverageProfit);
            gbResults.Location = new Point(360, 20);
            gbResults.Name = "gbResults";
            gbResults.Size = new Size(600, 520);
            gbResults.TabIndex = 0;
            gbResults.TabStop = false;
            gbResults.Text = "Результати аналізу";
            // 
            // lblTableTitle
            // 
            lblTableTitle.AutoSize = true;
            lblTableTitle.Location = new Point(73, 227);
            lblTableTitle.Name = "lblTableTitle";
            lblTableTitle.Size = new Size(160, 20);
            lblTableTitle.TabIndex = 0;
            lblTableTitle.Text = "Результати симуляцій";
            // 
            // lblChartTitle
            // 
            lblChartTitle.AutoSize = true;
            lblChartTitle.Location = new Point(395, 227);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(121, 20);
            lblChartTitle.TabIndex = 1;
            lblChartTitle.Text = "Графік прибутку";
            // 
            // pnlChart
            // 
            pnlChart.BorderStyle = BorderStyle.FixedSingle;
            pnlChart.Location = new Point(320, 253);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(280, 250);
            pnlChart.TabIndex = 20;
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(16, 253);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.RowHeadersWidth = 51;
            dgvResults.Size = new Size(280, 250);
            dgvResults.TabIndex = 16;
            // 
            // lblValueAtRiskValue
            // 
            lblValueAtRiskValue.AutoSize = true;
            lblValueAtRiskValue.Location = new Point(320, 189);
            lblValueAtRiskValue.Name = "lblValueAtRiskValue";
            lblValueAtRiskValue.Size = new Size(15, 20);
            lblValueAtRiskValue.TabIndex = 11;
            lblValueAtRiskValue.Text = "-";
            // 
            // lblRiskLevelValue
            // 
            lblRiskLevelValue.AutoSize = true;
            lblRiskLevelValue.Location = new Point(320, 156);
            lblRiskLevelValue.Name = "lblRiskLevelValue";
            lblRiskLevelValue.Size = new Size(15, 20);
            lblRiskLevelValue.TabIndex = 10;
            lblRiskLevelValue.Text = "-";
            // 
            // lblLossProbabilityValue
            // 
            lblLossProbabilityValue.AutoSize = true;
            lblLossProbabilityValue.Location = new Point(320, 124);
            lblLossProbabilityValue.Name = "lblLossProbabilityValue";
            lblLossProbabilityValue.Size = new Size(15, 20);
            lblLossProbabilityValue.TabIndex = 9;
            lblLossProbabilityValue.Text = "-";
            // 
            // lblMaxProfitValue
            // 
            lblMaxProfitValue.AutoSize = true;
            lblMaxProfitValue.Location = new Point(320, 90);
            lblMaxProfitValue.Name = "lblMaxProfitValue";
            lblMaxProfitValue.Size = new Size(15, 20);
            lblMaxProfitValue.TabIndex = 8;
            lblMaxProfitValue.Text = "-";
            // 
            // lblMinProfitValue
            // 
            lblMinProfitValue.AutoSize = true;
            lblMinProfitValue.Location = new Point(320, 57);
            lblMinProfitValue.Name = "lblMinProfitValue";
            lblMinProfitValue.Size = new Size(15, 20);
            lblMinProfitValue.TabIndex = 7;
            lblMinProfitValue.Text = "-";
            // 
            // lblAverageProfitValue
            // 
            lblAverageProfitValue.AutoSize = true;
            lblAverageProfitValue.Location = new Point(320, 25);
            lblAverageProfitValue.Name = "lblAverageProfitValue";
            lblAverageProfitValue.Size = new Size(15, 20);
            lblAverageProfitValue.TabIndex = 6;
            lblAverageProfitValue.Text = "-";
            // 
            // lblValueAtRisk
            // 
            lblValueAtRisk.AutoSize = true;
            lblValueAtRisk.Location = new Point(16, 189);
            lblValueAtRisk.Name = "lblValueAtRisk";
            lblValueAtRisk.Size = new Size(95, 20);
            lblValueAtRisk.TabIndex = 5;
            lblValueAtRisk.Text = "Value at Risk:";
            // 
            // lblRiskLevel
            // 
            lblRiskLevel.AutoSize = true;
            lblRiskLevel.Location = new Point(16, 156);
            lblRiskLevel.Name = "lblRiskLevel";
            lblRiskLevel.Size = new Size(109, 20);
            lblRiskLevel.TabIndex = 4;
            lblRiskLevel.Text = "Рівень ризику:";
            // 
            // lblLossProbability
            // 
            lblLossProbability.AutoSize = true;
            lblLossProbability.Location = new Point(16, 123);
            lblLossProbability.Name = "lblLossProbability";
            lblLossProbability.Size = new Size(147, 20);
            lblLossProbability.TabIndex = 3;
            lblLossProbability.Text = "Ймовірність збитку:";
            // 
            // lblMaxProfit
            // 
            lblMaxProfit.AutoSize = true;
            lblMaxProfit.Location = new Point(16, 90);
            lblMaxProfit.Name = "lblMaxProfit";
            lblMaxProfit.Size = new Size(187, 20);
            lblMaxProfit.TabIndex = 2;
            lblMaxProfit.Text = "Максимальний прибуток:";
            // 
            // lblMinProfit
            // 
            lblMinProfit.AutoSize = true;
            lblMinProfit.Location = new Point(16, 57);
            lblMinProfit.Name = "lblMinProfit";
            lblMinProfit.Size = new Size(173, 20);
            lblMinProfit.TabIndex = 1;
            lblMinProfit.Text = "Мінімальний прибуток:";
            // 
            // lblAverageProfit
            // 
            lblAverageProfit.AutoSize = true;
            lblAverageProfit.Location = new Point(16, 25);
            lblAverageProfit.Name = "lblAverageProfit";
            lblAverageProfit.Size = new Size(145, 20);
            lblAverageProfit.TabIndex = 0;
            lblAverageProfit.Text = "Середній прибуток:";
            // 
            // gbInput
            // 
            gbInput.Controls.Add(txtRiskThreshold);
            gbInput.Controls.Add(lblRiskThreshold);
            gbInput.Controls.Add(txtSimulationCount);
            gbInput.Controls.Add(lblSimulationCount);
            gbInput.Controls.Add(txtMaxExpense);
            gbInput.Controls.Add(lblMaxExpense);
            gbInput.Controls.Add(txtMostExpense);
            gbInput.Controls.Add(lblMostExpense);
            gbInput.Controls.Add(txtMinExpense);
            gbInput.Controls.Add(lblMinExpense);
            gbInput.Controls.Add(txtMaxIncome);
            gbInput.Controls.Add(lblMaxIncome);
            gbInput.Controls.Add(txtMostIncome);
            gbInput.Controls.Add(lblMostIncome);
            gbInput.Controls.Add(txtMinIncome);
            gbInput.Controls.Add(lblMinIncome);
            gbInput.Location = new Point(20, 20);
            gbInput.Name = "gbInput";
            gbInput.Size = new Size(320, 520);
            gbInput.TabIndex = 1;
            gbInput.TabStop = false;
            gbInput.Text = "Параметри моделювання";
            // 
            // txtRiskThreshold
            // 
            txtRiskThreshold.Location = new Point(153, 253);
            txtRiskThreshold.Name = "txtRiskThreshold";
            txtRiskThreshold.Size = new Size(100, 27);
            txtRiskThreshold.TabIndex = 15;
            // 
            // lblRiskThreshold
            // 
            lblRiskThreshold.Location = new Point(6, 253);
            lblRiskThreshold.Name = "lblRiskThreshold";
            lblRiskThreshold.Size = new Size(150, 25);
            lblRiskThreshold.TabIndex = 14;
            lblRiskThreshold.Text = "Поріг ризику";
            lblRiskThreshold.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSimulationCount
            // 
            txtSimulationCount.Location = new Point(153, 220);
            txtSimulationCount.Name = "txtSimulationCount";
            txtSimulationCount.Size = new Size(100, 27);
            txtSimulationCount.TabIndex = 13;
            // 
            // lblSimulationCount
            // 
            lblSimulationCount.Location = new Point(6, 220);
            lblSimulationCount.Name = "lblSimulationCount";
            lblSimulationCount.Size = new Size(150, 25);
            lblSimulationCount.TabIndex = 12;
            lblSimulationCount.Text = "Кількість симуляцій";
            lblSimulationCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMaxExpense
            // 
            txtMaxExpense.Location = new Point(153, 187);
            txtMaxExpense.Name = "txtMaxExpense";
            txtMaxExpense.Size = new Size(100, 27);
            txtMaxExpense.TabIndex = 11;
            // 
            // lblMaxExpense
            // 
            lblMaxExpense.Location = new Point(6, 187);
            lblMaxExpense.Name = "lblMaxExpense";
            lblMaxExpense.Size = new Size(150, 25);
            lblMaxExpense.TabIndex = 10;
            lblMaxExpense.Text = "Макс. витрати";
            lblMaxExpense.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMostExpense
            // 
            txtMostExpense.Location = new Point(153, 154);
            txtMostExpense.Name = "txtMostExpense";
            txtMostExpense.Size = new Size(100, 27);
            txtMostExpense.TabIndex = 9;
            // 
            // lblMostExpense
            // 
            lblMostExpense.Location = new Point(6, 154);
            lblMostExpense.Name = "lblMostExpense";
            lblMostExpense.Size = new Size(150, 25);
            lblMostExpense.TabIndex = 8;
            lblMostExpense.Text = "Ймовірні витрати";
            lblMostExpense.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMinExpense
            // 
            txtMinExpense.Location = new Point(153, 121);
            txtMinExpense.Name = "txtMinExpense";
            txtMinExpense.Size = new Size(100, 27);
            txtMinExpense.TabIndex = 7;
            // 
            // lblMinExpense
            // 
            lblMinExpense.Location = new Point(6, 121);
            lblMinExpense.Name = "lblMinExpense";
            lblMinExpense.Size = new Size(150, 25);
            lblMinExpense.TabIndex = 6;
            lblMinExpense.Text = "Мінімальні витрати";
            lblMinExpense.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMaxIncome
            // 
            txtMaxIncome.Location = new Point(153, 88);
            txtMaxIncome.Name = "txtMaxIncome";
            txtMaxIncome.Size = new Size(100, 27);
            txtMaxIncome.TabIndex = 5;
            // 
            // lblMaxIncome
            // 
            lblMaxIncome.Location = new Point(6, 88);
            lblMaxIncome.Name = "lblMaxIncome";
            lblMaxIncome.Size = new Size(150, 25);
            lblMaxIncome.TabIndex = 4;
            lblMaxIncome.Text = "Макс. дохід";
            lblMaxIncome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMostIncome
            // 
            txtMostIncome.Location = new Point(153, 55);
            txtMostIncome.Name = "txtMostIncome";
            txtMostIncome.Size = new Size(100, 27);
            txtMostIncome.TabIndex = 3;
            // 
            // lblMostIncome
            // 
            lblMostIncome.Location = new Point(6, 55);
            lblMostIncome.Name = "lblMostIncome";
            lblMostIncome.Size = new Size(150, 25);
            lblMostIncome.TabIndex = 2;
            lblMostIncome.Text = "Ймовірний дохід";
            lblMostIncome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMinIncome
            // 
            txtMinIncome.Location = new Point(153, 23);
            txtMinIncome.Name = "txtMinIncome";
            txtMinIncome.Size = new Size(100, 27);
            txtMinIncome.TabIndex = 1;
            txtMinIncome.TextChanged += textBox1_TextChanged;
            // 
            // lblMinIncome
            // 
            lblMinIncome.Location = new Point(6, 23);
            lblMinIncome.Name = "lblMinIncome";
            lblMinIncome.Size = new Size(150, 25);
            lblMinIncome.TabIndex = 0;
            lblMinIncome.Text = "Мінімальний дохід";
            lblMinIncome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnRun
            // 
            btnRun.BackColor = Color.FromArgb(46, 204, 113);
            btnRun.FlatAppearance.BorderSize = 0;
            btnRun.FlatStyle = FlatStyle.Flat;
            btnRun.ForeColor = Color.White;
            btnRun.Location = new Point(473, 546);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(110, 35);
            btnRun.TabIndex = 17;
            btnRun.Text = "Запустити";
            btnRun.UseVisualStyleBackColor = false;
            btnRun.Click += btnRun_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(149, 155, 166);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(614, 546);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 35);
            btnClear.TabIndex = 18;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnExportCsv
            // 
            btnExportCsv.BackColor = Color.FromArgb(52, 152, 219);
            btnExportCsv.FlatAppearance.BorderSize = 0;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.ForeColor = Color.White;
            btnExportCsv.Location = new Point(755, 546);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(110, 35);
            btnExportCsv.TabIndex = 19;
            btnExportCsv.Text = "Експорт CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // btnAbout
            // 
            btnAbout.BackColor = Color.MediumPurple;
            btnAbout.FlatAppearance.BorderSize = 0;
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.ForeColor = Color.White;
            btnAbout.Location = new Point(26, 546);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(130, 35);
            btnAbout.TabIndex = 16;
            btnAbout.Text = "Про програму";
            btnAbout.UseVisualStyleBackColor = false;
            btnAbout.Click += btnAbout_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 603);
            Controls.Add(btnAbout);
            Controls.Add(btnExportCsv);
            Controls.Add(btnClear);
            Controls.Add(btnRun);
            Controls.Add(gbInput);
            Controls.Add(gbResults);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Risk Monte Carlo Analyzer";
            Load += MainForm_Load;
            gbResults.ResumeLayout(false);
            gbResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            gbInput.ResumeLayout(false);
            gbInput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbResults;
        private GroupBox gbInput;
        private TextBox txtMinIncome;
        private Label lblMinIncome;
        private TextBox txtRiskThreshold;
        private Label lblRiskThreshold;
        private TextBox txtSimulationCount;
        private Label lblSimulationCount;
        private TextBox txtMaxExpense;
        private Label lblMaxExpense;
        private TextBox txtMostExpense;
        private Label lblMostExpense;
        private TextBox txtMinExpense;
        private Label lblMinExpense;
        private TextBox txtMaxIncome;
        private Label lblMaxIncome;
        private TextBox txtMostIncome;
        private Label lblMostIncome;
        private Label lblValueAtRisk;
        private Label lblRiskLevel;
        private Label lblLossProbability;
        private Label lblMaxProfit;
        private Label lblMinProfit;
        private Label lblAverageProfit;
        private DataGridView dgvResults;
        private Label lblValueAtRiskValue;
        private Label lblRiskLevelValue;
        private Label lblLossProbabilityValue;
        private Label lblMaxProfitValue;
        private Label lblMinProfitValue;
        private Label lblAverageProfitValue;
        private Button btnRun;
        private Button btnClear;
        private Button btnExportCsv;
        private Panel pnlChart;
        private Label lblTableTitle;
        private Label lblChartTitle;
        private Button btnAbout;
    }
}
