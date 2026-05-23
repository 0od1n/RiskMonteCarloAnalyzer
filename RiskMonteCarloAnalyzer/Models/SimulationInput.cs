namespace RiskMonteCarloAnalyzer.Models
{
    public class SimulationInput
    {
        public double MinIncome { get; set; }
        public double MostLikelyIncome { get; set; }
        public double MaxIncome { get; set; }

        public double MinExpense { get; set; }
        public double MostLikelyExpense { get; set; }
        public double MaxExpense { get; set; }

        public int SimulationCount { get; set; }
        public double RiskThreshold { get; set; }
    }
}