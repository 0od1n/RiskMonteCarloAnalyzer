using RiskMonteCarloAnalyzer.Models;

namespace RiskMonteCarloAnalyzer.Core
{
    public class MonteCarloEngine
    {
        private Random random = new Random();

        public SimulationResult RunSimulation(SimulationInput input)
        {
            SimulationResult result = new SimulationResult();

            for (int i = 0; i < input.SimulationCount; i++)
            {
                double income = GenerateRandomValue(
                    input.MinIncome,
                    input.MostLikelyIncome,
                    input.MaxIncome);

                double expense = GenerateRandomValue(
                    input.MinExpense,
                    input.MostLikelyExpense,
                    input.MaxExpense);

                double profit = income - expense;

                result.Profits.Add(profit);
            }

            result.AverageProfit = result.Profits.Average();
            result.MinProfit = result.Profits.Min();
            result.MaxProfit = result.Profits.Max();

            int losses = result.Profits.Count(p => p < input.RiskThreshold);

            result.LossProbability =
                (double)losses / input.SimulationCount * 100;

            return result;
        }

        private double GenerateRandomValue(
            double min,
            double mostLikely,
            double max)
        {
            double randomValue = random.NextDouble();

            if (randomValue < (mostLikely - min) / (max - min))
            {
                return min +
                       Math.Sqrt(
                           randomValue *
                           (max - min) *
                           (mostLikely - min));
            }

            return max -
                   Math.Sqrt(
                       (1 - randomValue) *
                       (max - min) *
                       (max - mostLikely));
        }
    }
}