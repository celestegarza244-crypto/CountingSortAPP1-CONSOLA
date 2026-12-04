using System.Globalization;
using System.Text;
using CountingSortAPP1.Benchmarking;

namespace CountingSortAPP1
{
    /// <summary>
    /// Interfaz de consola. Reemplaza a Form1 y BenchmarkForm; el algoritmo (CountingSortEngine)
    /// y el benchmark (carpeta Benchmarking) se usan tal cual, sin cambios.
    /// </summary>
    internal static class Program
    {
        private const int MaxElements = 1000;   // máximo de elementos (aleatorios y escritos a mano)
        private static readonly Random Rng = new();
        private static readonly string[] Words =
            { "manzana", "pera", "uva", "sandía", "naranja", "fresa", "kiwi", "mango", "cereza", "piña" };

        // Separadores aceptados al escribir los elementos. La coma separa elementos (3,5 se lee como 3 y 5).
        private static readonly char[] Separators = { ',', ' ', ';', '\n', '\r', '\t' };

        private enum DataType { Integer = 1, Words, Letters, Mixed }

        // Estado de la sesión (equivale a lo que mostraba la ventana principal)
        private static List<string> elements = new();
        private static bool? ascending;   // null = sin orden elegido

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "Counting Sort";

            while (true)
            {
                ShowMenu();
                switch (Console.ReadLine()?.Trim())
                {
                    case "1": EnterElements(); break;
                    case "2": RandomElements(); break;
                    case "3": ChooseOrder(); break;
                    case "4": SortElements(); break;
                    case "5": RunBenchmark(); break;
                    case "6": Clean(); break;
                    case "0": return;
                    case null: return;   // fin de la entrada (Ctrl+Z / Ctrl+D)
                    default: ShowError("Opción no válida."); break;
                }
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("==================== COUNTING SORT ====================");
            Console.WriteLine($"Total de elementos: {elements.Count} | Orden: {GetOrderText()}");
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine(" 1. Escribir elementos");
            Console.WriteLine(" 2. Generar elementos aleatorios");
            Console.WriteLine(" 3. Elegir orden (ascendente / descendente)");
            Console.WriteLine(" 4. ORDENAR");
            Console.WriteLine(" 5. Comparar rendimiento (benchmark)");
            Console.WriteLine(" 6. Limpiar");
            Console.WriteLine(" 0. Salir");
            Console.Write("Opción: ");
        }

        private static string GetOrderText() =>
            ascending is null ? "Sin orden" : ascending.Value ? "Ascendente" : "Descendente";

        private static void EnterElements()
        {
            Console.WriteLine("Escriba los elementos separados por coma, espacio o punto y coma:");
            string text = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(text))
            {
                ShowError("Por favor, ingrese elementos para ordenar.");
                return;
            }

            List<string> read = text.Split(Separators, StringSplitOptions.RemoveEmptyEntries).ToList();

            // Texto como ",,," o ";" pasa la validación anterior pero no contiene ningún elemento.
            if (read.Count == 0)
            {
                ShowError("No se encontró ningún elemento. Escriba valores separados por coma, espacio o punto y coma.");
                return;
            }
            if (read.Count > MaxElements)
            {
                ShowError($"Hay demasiados elementos ({read.Count}). El máximo es {MaxElements}.");
                return;
            }
            if (CountingSortEngine.HasDecimals(read))
            {
                ShowError("Este programa no acepta números decimales. Ingrese solo números enteros (sin punto decimal).");
                return;
            }

            elements = read;
            Console.WriteLine($"Total de elementos: {elements.Count}");
        }

        private static void RandomElements()
        {
            int quantity = AskInt($"Cantidad de elementos (1 a {MaxElements}) [10]: ", 10);
            if (quantity <= 0 || quantity > MaxElements)
            {
                ShowError($"Por favor, ingrese una cantidad válida de elementos (1 a {MaxElements}).");
                return;
            }

            Console.WriteLine("Tipo de dato: 1. Enteros  2. Palabras  3. Letras  4. Mezclado");
            int type = AskInt("Tipo [1]: ", 1);
            if (type < 1 || type > 4)
            {
                ShowError("Seleccione un tipo de dato.");
                return;
            }
            var dataType = (DataType)type;

            int min = 1, max = 100;
            if (dataType == DataType.Integer || dataType == DataType.Mixed)
            {
                min = AskInt("Desde [1]: ", 1);
                max = AskInt("Hasta [100]: ", 100);
                if (min == int.MinValue || max == int.MinValue)
                {
                    ShowError("Escriba números enteros válidos.");
                    return;
                }
                if (min > max)
                {
                    ShowError("El rango no es válido: \"Desde\" debe ser menor o igual que \"Hasta\".");
                    return;
                }
            }

            elements = BuildRandomElements(dataType, quantity, min, max);
            Console.WriteLine("Elementos generados:");
            Console.WriteLine(string.Join(", ", elements));
            Console.WriteLine($"Total de elementos: {elements.Count}");
        }

        // Toma un grupo pequeño de valores distintos y llena los elementos con ese grupo,
        // para que los valores se repitan varias veces (ideal para Counting Sort).
        private static List<string> BuildRandomElements(DataType type, int quantity, int min, int max)
        {
            List<string> pool = BuildPool(type, quantity, min, max);
            var result = new List<string>(pool);
            while (result.Count < quantity)
                result.Add(pool[Rng.Next(pool.Count)]);

            return Shuffle(result).ToList();
        }

        // Devuelve los valores distintos que se van a repetir. Siempre hay menos valores distintos
        // que elementos (cuando hay 2 o más), así que siempre habrá repetidos.
        private static List<string> BuildPool(DataType type, int quantity, int min, int max)
        {
            int poolSize = quantity <= 1 ? 1 : Math.Min(quantity - 1, (int)Math.Ceiling(quantity / 2.5));

            if (type == DataType.Integer) return RandomNumbers(min, max, poolSize);
            if (type == DataType.Words) return Shuffle(Words).Take(poolSize).ToList();
            if (type == DataType.Letters) return RandomLetters(poolSize);

            return BuildMixedPool(min, max, poolSize);
        }

        // MEZCLADO: números (del rango), palabras y letras se toman en turnos aleatorios.
        private static List<string> BuildMixedPool(int min, int max, int poolSize)
        {
            var sources = new List<List<string>>
            {
                RandomNumbers(min, max, poolSize),
                Shuffle(Words).Take(poolSize).ToList(),
                RandomLetters(poolSize)
            };

            var pool = new List<string>();
            while (pool.Count < poolSize)
            {
                List<List<string>> available = sources.Where(x => x.Count > 0).ToList();
                if (available.Count == 0) break;

                List<string> source = available[Rng.Next(available.Count)];
                pool.Add(source[0]);
                source.RemoveAt(0);
            }
            return pool;
        }

        // Números distintos al azar SIN construir la lista completa del rango.
        private static List<string> RandomNumbers(int min, int max, int count)
        {
            long size = (long)max - min + 1;
            if (size <= count)
                return Shuffle(Enumerable.Range(min, (int)size).Select(n => n.ToString())).ToList();

            var uniqueNumbers = new HashSet<int>();
            while (uniqueNumbers.Count < count)
                uniqueNumbers.Add((int)Rng.NextInt64(min, (long)max + 1));
            return Shuffle(uniqueNumbers.Select(n => n.ToString())).ToList();
        }

        private static List<string> RandomLetters(int count) =>
            Shuffle(Enumerable.Range('A', 26).Select(c => ((char)c).ToString())).Take(count).ToList();

        private static IEnumerable<string> Shuffle(IEnumerable<string> source) =>
            source.OrderBy(_ => Rng.Next());

        private static void ChooseOrder()
        {
            Console.Write("Orden: 1. Ascendente  2. Descendente: ");
            switch (Console.ReadLine()?.Trim())
            {
                case "1": ascending = true; break;
                case "2": ascending = false; break;
                default: ShowError("Por favor, seleccione un orden (Ascendente o Descendente)."); return;
            }
            Console.WriteLine($"Orden: {GetOrderText()}");
        }

        private static void SortElements()
        {
            if (elements.Count == 0)
            {
                ShowError("Por favor, ingrese elementos para ordenar.");
                return;
            }
            if (ascending is null)
            {
                // En la ventana había que marcar un radio button; aquí se pregunta en el momento.
                ChooseOrder();
                if (ascending is null) return;
            }

            try
            {
                // El resultado sale de nuestro propio Counting Sort (no del OrderBy de LINQ).
                SortResult result = CountingSortEngine.Sort(elements, ascending!.Value);
                ShowResult(result);
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
        }

        private static void ShowResult(SortResult result)
        {
            Console.WriteLine();
            Console.WriteLine("---------------- PROCESO ----------------");
            Console.WriteLine(result.Process);

            Console.WriteLine("---------------- TABLA DE CONTEOS ----------------");
            int width = Math.Max("Elemento".Length, result.Counts.Max(c => c.Key.Length));
            Console.WriteLine($"{"Elemento".PadRight(width)} | Conteo");
            Console.WriteLine($"{new string('-', width)}-+-------");
            foreach (var count in result.Counts)
                Console.WriteLine($"{count.Key.PadRight(width)} | {count.Value}");

            Console.WriteLine();
            Console.WriteLine("---------------- RESULTADO ----------------");
            Console.WriteLine(string.Join(", ", result.Sorted));
            Console.WriteLine($"Total de elementos: {result.Sorted.Count} | Orden: {GetOrderText()}");
        }

        private static void Clean()
        {
            elements = new List<string>();
            ascending = null;
            Console.WriteLine("LISTO...");
        }

        private static void RunBenchmark()
        {
            Console.WriteLine();
            Console.WriteLine("============ COMPARAR RENDIMIENTO (BENCHMARK) ============");
            if (IsDebugBuild())
                Console.WriteLine(BenchmarkText.DebugWarning);

            if (!TryBuildOptions(out BenchmarkOptions? options) || options is null)
                return;

            Console.WriteLine("Presione Ctrl+C para cancelar y ver los resultados parciales.");

            using var cts = new CancellationTokenSource();
            ConsoleCancelEventHandler onCancel = (_, e) =>
            {
                e.Cancel = true;   // no cerrar el programa, solo cancelar el benchmark
                cts.Cancel();
                Console.WriteLine(BenchmarkText.Cancelling);
            };
            Console.CancelKeyPress += onCancel;

            List<BenchmarkEntry> results;
            try
            {
                var progress = new ConsoleProgress();
                results = BenchmarkRunner.Run(options, progress, cts.Token);
            }
            catch (Exception ex)
            {
                ShowError(string.Format(BenchmarkText.RunError, ex.Message));
                return;
            }
            finally
            {
                Console.CancelKeyPress -= onCancel;
            }

            Console.WriteLine(cts.IsCancellationRequested ? BenchmarkText.Cancelled : BenchmarkText.Finished);
            PrintResults(options, results);
            OfferExport(results);
        }

        // Lectura y validación de la configuración. Muestra un mensaje y devuelve false si algo está mal.
        private static bool TryBuildOptions(out BenchmarkOptions? options)
        {
            options = null;

            Console.Write($"Tamaños [{string.Join(", ", BenchmarkDefaults.Sizes)}]: ");
            string sizesText = Console.ReadLine() ?? "";
            string[] tokens = string.IsNullOrWhiteSpace(sizesText)
                ? BenchmarkDefaults.Sizes.Select(x => x.ToString()).ToArray()
                : sizesText.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0)
            {
                ShowError(BenchmarkText.NoSizes);
                return false;
            }

            var sizes = new SortedSet<int>();
            foreach (string token in tokens)
            {
                if (!int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out int size)
                    || size < 1 || size > BenchmarkDefaults.MaxSize)
                {
                    ShowError(string.Format(BenchmarkText.InvalidSizes, BenchmarkDefaults.MaxSize));
                    return false;
                }
                sizes.Add(size);
            }

            int repetitions = AskInt($"Repeticiones (1 a {BenchmarkDefaults.MaxRepetitions}) [{BenchmarkDefaults.Repetitions}]: ",
                                     BenchmarkDefaults.Repetitions);
            if (repetitions < 1 || repetitions > BenchmarkDefaults.MaxRepetitions)
            {
                ShowError($"Las repeticiones deben estar entre 1 y {BenchmarkDefaults.MaxRepetitions}.");
                return false;
            }

            int minValue = AskInt($"Valor mínimo [{BenchmarkDefaults.MinValue}]: ", BenchmarkDefaults.MinValue);
            int maxValue = AskInt($"Valor máximo [{BenchmarkDefaults.MaxValue}]: ", BenchmarkDefaults.MaxValue);
            if (minValue < -BenchmarkDefaults.ValueLimit || maxValue > BenchmarkDefaults.ValueLimit)
            {
                ShowError($"Los valores deben estar entre {-BenchmarkDefaults.ValueLimit:N0} y {BenchmarkDefaults.ValueLimit:N0}.");
                return false;
            }
            if (minValue > maxValue)
            {
                ShowError(BenchmarkText.InvalidRange);
                return false;
            }

            IReadOnlyList<ISortAlgorithm> all = SortAlgorithmCatalog.Discover();
            Console.WriteLine("Algoritmos:");
            for (int i = 0; i < all.Count; i++)
                Console.WriteLine($"  {i + 1}. {all[i].Name}");
            Console.Write("Números a comparar, separados por coma [todos]: ");
            string selection = Console.ReadLine() ?? "";

            var selected = new List<ISortAlgorithm>();
            if (string.IsNullOrWhiteSpace(selection))
            {
                selected.AddRange(all);
            }
            else
            {
                foreach (string token in selection.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!int.TryParse(token, out int index) || index < 1 || index > all.Count)
                    {
                        ShowError($"Opción de algoritmo no válida: {token}");
                        return false;
                    }
                    if (!selected.Contains(all[index - 1])) selected.Add(all[index - 1]);
                }
            }
            if (selected.Count == 0)
            {
                ShowError(BenchmarkText.NoAlgorithms);
                return false;
            }

            options = new BenchmarkOptions(
                sizes.ToList(), selected, repetitions, minValue, maxValue, BenchmarkDefaults.Seed);
            return true;
        }

        // Tabla: una fila por tamaño y una columna por algoritmo (mediana en ms), con la columna "Más rápido".
        private static void PrintResults(BenchmarkOptions options, List<BenchmarkEntry> results)
        {
            var headers = new List<string> { BenchmarkText.ColumnSize };
            headers.AddRange(options.Algorithms.Select(a => a.Name));
            headers.Add(BenchmarkText.ColumnFastest);

            var rows = new List<string[]>();
            foreach (int size in options.Sizes)
            {
                List<BenchmarkEntry> sizeEntries = results.Where(r => r.Size == size).ToList();
                if (sizeEntries.Count == 0) continue;   // cancelado antes de medir este tamaño

                var row = new List<string> { size.ToString("N0") };
                foreach (ISortAlgorithm algorithm in options.Algorithms)
                {
                    BenchmarkEntry? entry = sizeEntries.FirstOrDefault(r => r.Algorithm == algorithm.Name);
                    row.Add(entry is null ? BenchmarkText.NotMeasured : FormatEntry(entry, algorithm));
                }

                BenchmarkEntry? fastest = sizeEntries
                    .Where(r => r.Status == BenchmarkStatus.Completed)
                    .OrderBy(r => r.MedianMs)
                    .FirstOrDefault();
                row.Add(fastest?.Algorithm ?? BenchmarkText.NotMeasured);
                rows.Add(row.ToArray());
            }

            Console.WriteLine();
            Console.WriteLine(BenchmarkText.ChartYAxis);
            int[] widths = headers.Select((h, i) => Math.Max(h.Length, rows.Count == 0 ? 0 : rows.Max(r => r[i].Length))).ToArray();
            Console.WriteLine(string.Join(" | ", headers.Select((h, i) => h.PadRight(widths[i]))));
            Console.WriteLine(string.Join("-+-", widths.Select(w => new string('-', w))));
            foreach (string[] row in rows)
                Console.WriteLine(string.Join(" | ", row.Select((c, i) => c.PadRight(widths[i]))));
        }

        private static string FormatEntry(BenchmarkEntry entry, ISortAlgorithm algorithm) => entry.Status switch
        {
            BenchmarkStatus.Completed => entry.MedianMs.ToString(BenchmarkText.TimeFormat),
            BenchmarkStatus.Skipped => string.Format(BenchmarkText.SkippedAbove, algorithm.MaxRecommendedSize),
            BenchmarkStatus.Failed => BenchmarkText.Failed,
            BenchmarkStatus.Incorrect => BenchmarkText.Incorrect,
            _ => BenchmarkText.NotMeasured
        };

        private static void OfferExport(List<BenchmarkEntry> results)
        {
            if (results.Count == 0)
            {
                Console.WriteLine(BenchmarkText.NothingToExport);
                return;
            }

            Console.Write("Ruta del archivo CSV para exportar (Enter para omitir): ");
            string path = (Console.ReadLine() ?? "").Trim().Trim('"');
            if (path.Length == 0) return;

            try
            {
                BenchmarkCsvExporter.Write(path, results);
                Console.WriteLine($"Archivo guardado: {Path.GetFullPath(path)}");
            }
            catch (Exception ex)
            {
                ShowError(string.Format(BenchmarkText.ExportError, ex.Message));
            }
        }

        private static bool IsDebugBuild()
        {
#if DEBUG
            return true;
#else
            return false;
#endif
        }

        // Progreso síncrono: Progress<T> publica en otro hilo y podría imprimir fuera de orden.
        private sealed class ConsoleProgress : IProgress<BenchmarkProgress>
        {
            public void Report(BenchmarkProgress value) =>
                Console.WriteLine($"[{value.CompletedSteps + 1}/{value.TotalSteps}] " +
                                  string.Format(BenchmarkText.Running, value.Algorithm, value.Size));
        }

        // Lee un entero; Enter vacío devuelve el valor por defecto; texto no numérico devuelve -1 -> inválido.
        private static int AskInt(string prompt, int defaultValue)
        {
            Console.Write(prompt);
            string text = (Console.ReadLine() ?? "").Trim();
            if (text.Length == 0) return defaultValue;
            return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value)
                ? value
                : int.MinValue;
        }

        private static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {message}");
            Console.ResetColor();
        }
    }
}
