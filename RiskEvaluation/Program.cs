using RiskEvaluation;
using System;

class Program
{
    static void Main()
    {
        double[] probabilities1 = { 0.7, 0.3 };
        double[] outcomes1 = { 9000.0, 7000.0 };

        double[] probabilities2 = { 0.4, 0.6 };
        double[] outcomes2 = { 13000.0, 7500.0 };

        var stats1 = StatisticsHelper.CalculateStatistics(probabilities1, outcomes1);
        var stats2 = StatisticsHelper.CalculateStatistics(probabilities2, outcomes2);

        PrintStatistics("Company 1", stats1);
        PrintStatistics("Company 2", stats2);

        Console.WriteLine();
        Console.WriteLine("Risk comparison:");
        Console.WriteLine(stats1.Variance < stats2.Variance
            ? " - By variance: Company 1 is less risky."
            : " - By variance: Company 2 is less risky.");

        Console.WriteLine(stats1.CoefficientOfVariation < stats2.CoefficientOfVariation
            ? " - By coefficient of variation: Company 1 is less risky."
            : " - By coefficient of variation: Company 2 is less risky.");

        Console.WriteLine(stats1.SemiVariance < stats2.SemiVariance
            ? " - By semivariance (only unfavorable deviations): Company 1 is less risky."
            : " - By semivariance: Company 2 is less risky.");
    }

    static void PrintStatistics(string title, StatisticsResult stats)
    {
        Console.WriteLine("---- " + title + " ----");
        Console.WriteLine($"Expected profit (M)         : {stats.Mean:F2}");
        Console.WriteLine($"Variance (Var)             : {stats.Variance:F2}");
        Console.WriteLine($"Standard deviation (σ)      : {stats.StandardDeviation:F4}");
        Console.WriteLine($"Semivariance (SV)           : {stats.SemiVariance:F2}");
        Console.WriteLine($"Semi-standard deviation     : {stats.SemiStandardDeviation:F4}");
        Console.WriteLine($"Coefficient of variation CV : {stats.CoefficientOfVariation:P4}");
        Console.WriteLine();
    }
}
