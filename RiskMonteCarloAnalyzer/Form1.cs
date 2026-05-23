namespace RiskMonteCarloAnalyzer
{
    using System.Drawing;
    using System.Linq;
    using RiskMonteCarloAnalyzer.Models;
    using RiskMonteCarloAnalyzer.Core;
    using RiskMonteCarloAnalyzer.Services;
    public partial class MainForm : Form
    {
        private SimulationResult? currentResult;
        public MainForm()
        {
            InitializeComponent();
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (currentResult == null)
            {
                MessageBox.Show(
                    "Спочатку виконайте моделювання!");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();

            saveDialog.Filter = "CSV files (*.csv)|*.csv";
            saveDialog.FileName = "SimulationResults.csv";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                CsvExporter exporter = new CsvExporter();

                exporter.Export(
                    currentResult,
                    saveDialog.FileName);

                MessageBox.Show(
                    "Файл успішно збережено!");
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            try
            {
                SimulationInput input = new SimulationInput()
                {
                    MinIncome = Convert.ToDouble(txtMinIncome.Text),
                    MostLikelyIncome = Convert.ToDouble(txtMostIncome.Text),
                    MaxIncome = Convert.ToDouble(txtMaxIncome.Text),

                    MinExpense = Convert.ToDouble(txtMinExpense.Text),
                    MostLikelyExpense = Convert.ToDouble(txtMostExpense.Text),
                    MaxExpense = Convert.ToDouble(txtMaxExpense.Text),

                    SimulationCount = Convert.ToInt32(txtSimulationCount.Text),
                    RiskThreshold = Convert.ToDouble(txtRiskThreshold.Text)
                };
                if (input.SimulationCount <= 0)
                {
                    MessageBox.Show("Кількість симуляцій має бути більшою за 0!");
                    return;
                }
                if (input.MinIncome > input.MostLikelyIncome ||
                    input.MostLikelyIncome > input.MaxIncome)
                {
                    MessageBox.Show(
                        "Неправильний порядок доходів!");
                    return;
                }

                if (input.MinExpense > input.MostLikelyExpense ||
                    input.MostLikelyExpense > input.MaxExpense)
                {
                    MessageBox.Show(
                        "Неправильний порядок витрат!");
                    return;
                }
                MonteCarloEngine engine = new MonteCarloEngine();
                currentResult = engine.RunSimulation(input);
                SimulationResult result = currentResult;
                RiskAnalyzer analyzer = new RiskAnalyzer();
                analyzer.Analyze(result);

                lblAverageProfitValue.Text =
                    result.AverageProfit.ToString("F2");

                lblMinProfitValue.Text =
                    result.MinProfit.ToString("F2");

                lblMaxProfitValue.Text =
                    result.MaxProfit.ToString("F2");

                lblLossProbabilityValue.Text =
                    result.LossProbability.ToString("F2") + "%";
                if (result.RiskLevel == "Низький")
                    lblRiskLevelValue.ForeColor = Color.Green;

                else if (result.RiskLevel == "Середній")
                    lblRiskLevelValue.ForeColor = Color.Orange;

                else
                    lblRiskLevelValue.ForeColor = Color.Red;

                lblRiskLevelValue.Text =
                    result.RiskLevel;

                lblValueAtRiskValue.Text =
                    result.ValueAtRisk.ToString("F2");
                dgvResults.Rows.Clear();
                dgvResults.Columns.Clear();

                dgvResults.Columns.Add("Simulation", "№");
                dgvResults.Columns.Add("Profit", "Прибуток");

                for (int i = 0; i < 20; i++)
                {
                    dgvResults.Rows.Add(
                        i + 1,
                        result.Profits[i].ToString("F2"));
                }
                DrawChart(result.Profits.Take(20).ToList());
            }
            catch
            {
                MessageBox.Show(
                    "Будь ласка, заповніть усі поля правильно!");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMinIncome.Clear();
            txtMostIncome.Clear();
            txtMaxIncome.Clear();

            txtMinExpense.Clear();
            txtMostExpense.Clear();
            txtMaxExpense.Clear();

            txtSimulationCount.Clear();
            txtRiskThreshold.Clear();

            lblAverageProfitValue.Text = "-";
            lblMinProfitValue.Text = "-";
            lblMaxProfitValue.Text = "-";
            lblLossProbabilityValue.Text = "-";
            lblRiskLevelValue.Text = "-";
            lblValueAtRiskValue.Text = "-";

            dgvResults.Rows.Clear();
            pnlChart.BackgroundImage = null;
        }
        private void DrawChart(List<double> values)
        {
            Bitmap bmp = new Bitmap(
                pnlChart.Width,
                pnlChart.Height);
            pnlChart.BackgroundImage = null;

            Graphics g = Graphics.FromImage(bmp);
            double max = values.Max();

            int barWidth = pnlChart.Width / values.Count;

            for (int i = 0; i < values.Count; i++)
            {
                int height = (int)
                (
                    values[i] / max *
                    (pnlChart.Height - 20)
                );

                g.FillRectangle(
                    Brushes.DodgerBlue,
                    i * barWidth,
                    pnlChart.Height - height,
                    barWidth - 2,
                    height);
            }

            pnlChart.BackgroundImage = bmp;
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Risk Monte Carlo Analyzer\n\n" +
                "Програма призначена для оцінки ризиків " +
                "методом Монте-Карло.\n\n" +
                "Розробник: Олексієнко Владислав\n" +
                "Група: БІП-2-24",
                "Про програму",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
    }
    }
}
