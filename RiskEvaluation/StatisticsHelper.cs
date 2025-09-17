namespace RiskEvaluation;

public struct StatisticsResult
{
    public double Mean { get; init; }
    public double Variance { get; init; }
    public double StandardDeviation { get; init; }
    public double SemiVariance { get; init; }
    public double SemiStandardDeviation { get; init; }
    public double CoefficientOfVariation { get; init; }
}

public static class StatisticsHelper
{
    public static StatisticsResult CalculateStatistics(double[] probabilities, double[] outcomes)
    {
        double mean = CalculateMean(probabilities, outcomes);
        double variance = CalculateVariance(probabilities, outcomes, mean);
        double standardDeviation = CalculateStandardDeviation(variance);
        double semiVariance = CalculateSemivariance(probabilities, outcomes, mean);
        double semiStandardDeviation = CalculateSemiStandardDeviation(semiVariance);
        double coefficientOfVariation = CalculateCoefficientOfVariation(standardDeviation, mean);

        return new StatisticsResult
        {
            Mean = mean,
            Variance = variance,
            StandardDeviation = standardDeviation,
            SemiVariance = semiVariance,
            SemiStandardDeviation = semiStandardDeviation,
            CoefficientOfVariation = coefficientOfVariation
        };
    }

    public static double CalculateMean(double[] probabilities, double[] outcomes)
    {
        double sum = 0.0;
        for (int i = 0; i < probabilities.Length; i++)
            sum += probabilities[i] * outcomes[i];
        return sum;
    }

    public static double CalculateVariance(double[] probabilities, double[] outcomes, double mean)
    {
        double sum = 0.0;
        for (int i = 0; i < probabilities.Length; i++)
            sum += probabilities[i] * Math.Pow(outcomes[i] - mean, 2);
        return sum;
    }

    public static double CalculateStandardDeviation(double variance) => Math.Sqrt(variance);

    public static double CalculateSemivariance(double[] probabilities, double[] outcomes, double mean)
    {
        double sum = 0.0;
        for (int i = 0; i < probabilities.Length; i++)
        {
            if (outcomes[i] < mean)
                sum += probabilities[i] * Math.Pow(outcomes[i] - mean, 2);
        }
        return sum;
    }

    public static double CalculateSemiStandardDeviation(double semiVariance) => Math.Sqrt(semiVariance);

    public static double CalculateCoefficientOfVariation(double standardDeviation, double mean)
        => (mean != 0.0) ? standardDeviation / mean : double.PositiveInfinity;
}
