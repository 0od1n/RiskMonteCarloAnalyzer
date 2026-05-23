using RiskMonteCarloAnalyzer.Models;

namespace RiskMonteCarloAnalyzer.Core
{
    public class RiskAnalyzer
    {
        public void Analyze(SimulationResult result)
        {
            result.StandardDeviation = CalculateStandardDeviation(result.Profits);
            result.ValueAtRisk = CalculateValueAtRisk(result.Profits, 5);
            result.RiskLevel = GetRiskLevel(result.LossProbability);
        }

        private double CalculateStandardDeviation(List<double> values)
        {
            double average = values.Average();
            double sum = values.Sum(v => Math.Pow(v - average, 2));

            return Math.Sqrt(sum / values.Count);
        }

        private double CalculateValueAtRisk(List<double> values, double percent)
        {
            List<double> sortedValues = values.OrderBy(v => v).ToList();
            int index = (int)(sortedValues.Count * percent / 100);

            return sortedValues[index];
        }

        private string GetRiskLevel(double lossProbability)
        {
            if (lossProbability < 20)
                return "Низький";

            if (lossProbability < 50)
                return "Середній";

            return "Високий";
        }
    }
}