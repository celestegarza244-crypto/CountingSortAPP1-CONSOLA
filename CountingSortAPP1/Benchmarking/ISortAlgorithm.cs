namespace CountingSortAPP1.Benchmarking
{
    /// <summary>
    /// A sorting algorithm that can be measured by the benchmark.
    /// To add a new algorithm, create a public class with a parameterless constructor that
    /// implements this interface: it is discovered automatically and appears in the UI.
    /// </summary>
    public interface ISortAlgorithm
    {
        /// <summary>Name shown in the UI, the results grid and the chart. Must be unique.</summary>
        string Name { get; }

        /// <summary>
        /// Largest input size the algorithm should be run with (null = no limit).
        /// Used to skip quadratic algorithms on huge inputs.
        /// </summary>
        int? MaxRecommendedSize { get; }

        /// <summary>Sorts <paramref name="data"/> in ascending order, in place.</summary>
        void Sort(int[] data);
    }

    /// <summary>Finds every <see cref="ISortAlgorithm"/> in the assembly, so nothing is registered by hand.</summary>
    public static class SortAlgorithmCatalog
    {
        public static IReadOnlyList<ISortAlgorithm> Discover()
        {
            return typeof(ISortAlgorithm).Assembly
                .GetTypes()
                .Where(type => type is { IsClass: true, IsAbstract: false }
                               && typeof(ISortAlgorithm).IsAssignableFrom(type)
                               && type.GetConstructor(Type.EmptyTypes) != null)
                .Select(type => (ISortAlgorithm)Activator.CreateInstance(type)!)
                .OrderBy(algorithm => algorithm.Name, StringComparer.Ordinal)
                .ToList();
        }
    }
}
