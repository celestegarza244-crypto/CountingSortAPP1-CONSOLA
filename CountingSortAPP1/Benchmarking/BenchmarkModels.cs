namespace CountingSortAPP1.Benchmarking
{
    /// <summary>Default values and limits for the benchmark. Everything the UI shows comes from here.</summary>
    public static class BenchmarkDefaults
    {
        public static readonly IReadOnlyList<int> Sizes = new[] { 100, 1_000, 10_000, 100_000 };

        public const int Repetitions = 5;
        public const int MaxRepetitions = 100;

        public const int MinValue = 0;
        public const int MaxValue = 1_000;
        public const int ValueLimit = 1_000_000;   // values are allowed in [-ValueLimit, ValueLimit]

        public const int MaxSize = 10_000_000;
        public const int Seed = 12345;             // same seed -> same data -> comparable runs
    }

    /// <summary>What to measure and how.</summary>
    public sealed record BenchmarkOptions(
        IReadOnlyList<int> Sizes,
        IReadOnlyList<ISortAlgorithm> Algorithms,
        int Repetitions,
        int MinValue,
        int MaxValue,
        int Seed);

    public enum BenchmarkStatus
    {
        Completed,
        Skipped,     // input larger than the algorithm's MaxRecommendedSize
        Failed,      // the algorithm threw an exception
        Incorrect    // the output was not the sorted input
    }

    /// <summary>Timing of one algorithm for one input size (times in milliseconds).</summary>
    public sealed record BenchmarkEntry(
        string Algorithm,
        int Size,
        BenchmarkStatus Status,
        double MedianMs,
        double MeanMs,
        double MinMs)
    {
        public static BenchmarkEntry WithoutTimes(string algorithm, int size, BenchmarkStatus status)
            => new(algorithm, size, status, double.NaN, double.NaN, double.NaN);
    }

    /// <summary>Progress notification sent after each (size, algorithm) measurement starts.</summary>
    public sealed record BenchmarkProgress(int CompletedSteps, int TotalSteps, string Algorithm, int Size);
}
