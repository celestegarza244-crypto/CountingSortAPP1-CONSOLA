namespace CountingSortAPP1.Benchmarking
{
    /// <summary>
    /// Classic array-based Counting Sort (count, accumulate, place from right to left).
    /// It uses the same phases as the educational engine, without the step-by-step trace,
    /// so the measurement reflects the algorithm and not the text output.
    /// </summary>
    public sealed class CountingSortAlgorithm : ISortAlgorithm
    {
        public string Name => "Counting Sort";
        public int? MaxRecommendedSize => null;

        public void Sort(int[] data)
        {
            if (data.Length < 2) return;

            int min = data[0];
            int max = data[0];
            for (int i = 1; i < data.Length; i++)
            {
                if (data[i] < min) min = data[i];
                else if (data[i] > max) max = data[i];
            }

            long range = (long)max - min + 1;
            if (range > Array.MaxLength)
                throw new InvalidOperationException("The value range is too large for an array-based Counting Sort.");

            int[] counts = new int[range];
            foreach (int value in data)
                counts[value - min]++;

            for (int i = 1; i < counts.Length; i++)
                counts[i] += counts[i - 1];

            int[] output = new int[data.Length];
            for (int i = data.Length - 1; i >= 0; i--)
            {
                int value = data[i];
                output[--counts[value - min]] = value;
            }

            Array.Copy(output, data, data.Length);
        }
    }

    /// <summary>The runtime's built-in sort (introspective sort).</summary>
    public sealed class ArraySortAlgorithm : ISortAlgorithm
    {
        public string Name => "Array.Sort (Introsort)";
        public int? MaxRecommendedSize => null;

        public void Sort(int[] data) => Array.Sort(data);
    }

    /// <summary>LINQ's OrderBy, copied back into the array so it sorts in place like the others.</summary>
    public sealed class LinqOrderByAlgorithm : ISortAlgorithm
    {
        public string Name => "LINQ OrderBy";
        public int? MaxRecommendedSize => null;

        public void Sort(int[] data)
        {
            int[] sorted = data.OrderBy(value => value).ToArray();
            Array.Copy(sorted, data, data.Length);
        }
    }

    /// <summary>Top-down Merge Sort with a single auxiliary buffer.</summary>
    public sealed class MergeSortAlgorithm : ISortAlgorithm
    {
        public string Name => "Merge Sort";
        public int? MaxRecommendedSize => null;

        public void Sort(int[] data)
        {
            if (data.Length < 2) return;
            MergeSort(data, new int[data.Length], 0, data.Length);
        }

        // Sorts the half-open range [start, end).
        private static void MergeSort(int[] data, int[] buffer, int start, int end)
        {
            if (end - start < 2) return;

            int middle = start + (end - start) / 2;
            MergeSort(data, buffer, start, middle);
            MergeSort(data, buffer, middle, end);

            Array.Copy(data, start, buffer, start, end - start);
            int left = start, right = middle, target = start;
            while (left < middle && right < end)
                data[target++] = buffer[left] <= buffer[right] ? buffer[left++] : buffer[right++];
            while (left < middle) data[target++] = buffer[left++];
            while (right < end) data[target++] = buffer[right++];
        }
    }

    /// <summary>
    /// Quick Sort with median-of-three pivot and three-way partitioning (handles many repeated
    /// values well), recursing on the smaller side so the stack depth stays logarithmic.
    /// </summary>
    public sealed class QuickSortAlgorithm : ISortAlgorithm
    {
        private const int InsertionSortThreshold = 16;

        public string Name => "Quick Sort";
        public int? MaxRecommendedSize => null;

        public void Sort(int[] data)
        {
            if (data.Length < 2) return;
            QuickSort(data, 0, data.Length - 1);
        }

        // Sorts the inclusive range [low, high].
        private static void QuickSort(int[] data, int low, int high)
        {
            while (low < high)
            {
                if (high - low < InsertionSortThreshold)
                {
                    InsertionSortAlgorithm.SortRange(data, low, high);
                    return;
                }

                int pivot = MedianOfThree(data[low], data[low + (high - low) / 2], data[high]);
                int lessEnd = low, greaterStart = high, index = low;
                while (index <= greaterStart)
                {
                    if (data[index] < pivot) Swap(data, lessEnd++, index++);
                    else if (data[index] > pivot) Swap(data, index, greaterStart--);
                    else index++;
                }

                // [low, lessEnd - 1] < pivot, [greaterStart + 1, high] > pivot
                if (lessEnd - low < high - greaterStart)
                {
                    QuickSort(data, low, lessEnd - 1);
                    low = greaterStart + 1;
                }
                else
                {
                    QuickSort(data, greaterStart + 1, high);
                    high = lessEnd - 1;
                }
            }
        }

        private static int MedianOfThree(int a, int b, int c)
        {
            if (a < b) return b < c ? b : (a < c ? c : a);
            return a < c ? a : (b < c ? c : b);
        }

        private static void Swap(int[] data, int i, int j) => (data[i], data[j]) = (data[j], data[i]);
    }

    /// <summary>Insertion Sort: O(n²), so it is skipped for large inputs.</summary>
    public sealed class InsertionSortAlgorithm : ISortAlgorithm
    {
        public string Name => "Insertion Sort";
        public int? MaxRecommendedSize => 50_000;

        public void Sort(int[] data)
        {
            if (data.Length < 2) return;
            SortRange(data, 0, data.Length - 1);
        }

        // Sorts the inclusive range [low, high]; also used by Quick Sort for small ranges.
        internal static void SortRange(int[] data, int low, int high)
        {
            for (int i = low + 1; i <= high; i++)
            {
                int key = data[i];
                int j = i - 1;
                while (j >= low && data[j] > key)
                {
                    data[j + 1] = data[j];
                    j--;
                }
                data[j + 1] = key;
            }
        }
    }
}
