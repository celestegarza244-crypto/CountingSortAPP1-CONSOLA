using System.Globalization;
using System.Text;

namespace CountingSortAPP1.Benchmarking
{
    /// <summary>Writes benchmark results as CSV (one row per algorithm and size, invariant culture).</summary>
    public static class BenchmarkCsvExporter
    {
        public static void Write(string path, IEnumerable<BenchmarkEntry> entries)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Algorithm,Size,Status,MedianMs,MeanMs,MinMs");

            foreach (BenchmarkEntry entry in entries)
            {
                csv.AppendLine(string.Join(",",
                    Escape(entry.Algorithm),
                    entry.Size.ToString(CultureInfo.InvariantCulture),
                    entry.Status,
                    FormatTime(entry.MedianMs),
                    FormatTime(entry.MeanMs),
                    FormatTime(entry.MinMs)));
            }

            File.WriteAllText(path, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static string FormatTime(double milliseconds)
            => double.IsNaN(milliseconds) ? "" : milliseconds.ToString("R", CultureInfo.InvariantCulture);

        private static string Escape(string field)
            => field.Contains(',') || field.Contains('"')
                ? "\"" + field.Replace("\"", "\"\"") + "\""
                : field;
    }
}
