using System.Collections.Generic;

namespace RiskMonteCarloAnalyzer.Models
{
    public class SimulationResult
    {
        public List<double> Profits { get; set; } = new List<double>();

        public double AverageProfit { get; set; }
        public double MinProfit { get; set; }
        public double MaxProfit { get; set; }
        public double LossProbability { get; set; }
        public double StandardDeviation { get; set; }
        public double ValueAtRisk { get; set; }
        public string RiskLevel { get; set; } = string.Empty;
    }
}