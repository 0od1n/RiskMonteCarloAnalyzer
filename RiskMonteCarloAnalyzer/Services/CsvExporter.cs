using System.Text;
using RiskMonteCarloAnalyzer.Models;

namespace RiskMonteCarloAnalyzer.Services
{
    public class CsvExporter
    {
        public void Export(SimulationResult result, string filePath)
        {
            StringBuilder csv = new StringBuilder();

            csv.AppendLine("№;Прибуток");

            for (int i = 0; i < result.Profits.Count; i++)
            {
                csv.AppendLine(
                    $"{i + 1};{result.Profits[i]:F2}");
            }

            File.WriteAllText(
                filePath,
                csv.ToString(),
                Encoding.UTF8);
        }
    }
}