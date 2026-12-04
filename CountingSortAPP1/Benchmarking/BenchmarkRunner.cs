using System.Diagnostics;

namespace CountingSortAPP1.Benchmarking
{
    /// <summary>
    /// Runs the benchmark. It does not depend on any control, so it can be tested on its own
    /// and executed on a background thread.
    ///
    /// Method:
    ///  - The same random input is used for every algorithm of a given size.
    ///  - Each algorithm gets a warm-up on a small input first (JIT compilation is not measured).
    ///  - Only the call to Sort is timed; copying the input and verifying the output are not.
    ///  - Every output is checked against a reference sort, so a fast but wrong algorithm is flagged.
    ///  - The median is the main statistic because it is robust against outliers (GC, scheduling).
    /// </summary>
    public static class BenchmarkRunner
    {
        private const int WarmUpSize = 2_000;
        private const int WarmUpRounds = 3;

        /// <summary>
        /// Returns the entries measured so far. If <paramref name="token"/> is cancelled, the run
        /// stops between measurements and the partial results are returned.
        /// </summary>
        public static List<BenchmarkEntry> Run(
            BenchmarkOptions options, IProgress<BenchmarkProgress>? progress, CancellationToken token)
        {
            var results = new List<BenchmarkEntry>();
            int totalSteps = options.Sizes.Count * options.Algorithms.Count;
            int completedSteps = 0;

            WarmUp(options);

            foreach (int size in options.Sizes)
            {
                int[] source = GenerateData(size, options);
                int[] expected = (int[])source.Clone();
                Array.Sort(expected);

                foreach (ISortAlgorithm algorithm in options.Algorithms)
                {
                    if (token.IsCancellationRequested) return results;

                    progress?.Report(new BenchmarkProgress(completedSteps, totalSteps, algorithm.Name, size));
                    results.Add(Measure(algorithm, source, expected, options.Repetitions));
                    completedSteps++;
                }
            }

            return results;
        }

        private static int[] GenerateData(int size, BenchmarkOptions options)
        {
            var random = new Random(options.Seed);
            int[] data = new int[size];
            for (int i = 0; i < data.Length; i++)
                data[i] = (int)random.NextInt64(options.MinValue, (long)options.MaxValue + 1);
            return data;
        }

        private static void WarmUp(BenchmarkOptions options)
        {
            int[] source = GenerateData(WarmUpSize, options);
            foreach (ISortAlgorithm algorithm in options.Algorithms)
            {
                for (int round = 0; round < WarmUpRounds; round++)
                {
                    int[] copy = (int[])source.Clone();
                    try { algorithm.Sort(copy); }
                    catch (Exception) { break; }   // the failure is reported later by Measure
                }
            }
        }

        private static BenchmarkEntry Measure(
            ISortAlgorithm algorithm, int[] source, int[] expected, int repetitions)
        {
            if (algorithm.MaxRecommendedSize is int limit && source.Length > limit)
                return BenchmarkEntry.WithoutTimes(algorithm.Name, source.Length, BenchmarkStatus.Skipped);

            var timings = new double[repetitions];
            int[] work = new int[source.Length];

            GC.Collect();
            GC.WaitForPendingFinalizers();

            try
            {
                for (int repetition = 0; repetition < repetitions; repetition++)
                {
                    Array.Copy(source, work, source.Length);

                    long start = Stopwatch.GetTimestamp();
                    algorithm.Sort(work);
                    timings[repetition] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

                    if (!work.AsSpan().SequenceEqual(expected))
                        return BenchmarkEntry.WithoutTimes(algorithm.Name, source.Length, BenchmarkStatus.Incorrect);
                }
            }
            catch (Exception)
            {
                return BenchmarkEntry.WithoutTimes(algorithm.Name, source.Length, BenchmarkStatus.Failed);
            }

            return new BenchmarkEntry(
                algorithm.Name, source.Length, BenchmarkStatus.Completed,
                Median(timings), timings.Average(), timings.Min());
        }

        private static double Median(double[] values)
        {
            double[] sorted = (double[])values.Clone();
            Array.Sort(sorted);
            int middle = sorted.Length / 2;
            return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
        }
    }
}
