using System.Globalization;
using System.Text;

namespace CountingSortAPP1
{
    /// <summary>Resultado de un ordenamiento: la lista ordenada, el conteo por valor y el paso a paso.</summary>
    public class SortResult
    {
        public List<string> Sorted { get; init; } = new();
        public List<KeyValuePair<string, int>> Counts { get; init; } = new();
        public string Process { get; init; } = "";
    }

    /// <summary>
    /// Counting Sort didáctico. No depende de ningún control del formulario, por lo que la
    /// lógica está separada de la interfaz y se puede probar por separado.
    ///
    /// Notas de diseño:
    ///  - Los elementos se ordenan SOLO con el conteo acumulado (pasos 3 a 5); nunca con OrderBy.
    ///  - En lugar de un arreglo indexado por valor se usa un diccionario "valor -> conteo".
    ///    Así el mismo algoritmo sirve para rangos enormes, texto y datos mezclados.
    ///  - Para asignar el orden de las llaves solo se ordenan los valores DISTINTOS
    ///    (cuando el rango es grande o hay texto), nunca la lista completa de elementos.
    ///  - Solo se aceptan enteros; los decimales se rechazan. Los enteros deben caber en un
    ///    decimal (hasta ±79 228 162 514 264 337 593 543 950 335); si no, se tratan como texto.
    /// </summary>
    public static class CountingSortEngine
    {
        private const int MaxRangeToShow = 40;   // rango máximo que se dibuja celda por celda
        private const int MaxOutputTrace = 20;   // tamaño máximo de lista para mostrar la salida parcial

        private const NumberStyles IntegerStyle = NumberStyles.AllowLeadingSign;
        private const NumberStyles DecimalStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

        // Un entero válido (con signo opcional). El punto decimal NO se acepta aquí.
        public static bool TryParseNumber(string token, out decimal value)
            => decimal.TryParse(token, IntegerStyle, CultureInfo.InvariantCulture, out value);

        // Detecta números escritos con punto decimal (3.5, 2.0, .5, 3.). El punto es SIEMPRE
        // el separador decimal, sin importar la configuración regional.
        public static bool HasDecimals(IEnumerable<string> tokens)
            => tokens.Any(x => x.Contains('.')
                               && decimal.TryParse(x, DecimalStyle, CultureInfo.InvariantCulture, out _));

        public static SortResult Sort(IEnumerable<string> tokens, bool ascending)
        {
            List<string> tokenList = tokens.ToList();
            if (tokenList.Count == 0)
                throw new ArgumentException("No hay elementos para ordenar.", nameof(tokens));
            if (HasDecimals(tokenList))
                throw new ArgumentException("No se aceptan números decimales. Use solo números enteros.", nameof(tokens));

            List<string> items = tokenList.Select(Normalize).ToList();
            bool allInteger = items.All(x => TryParseNumber(x, out _));
            var trace = new StringBuilder();

            AppendOriginalList(trace, tokenList, items);                                          // Paso 1
            List<string> keys = BuildKeys(items, allInteger, ascending, trace);                   // Paso 2
            Dictionary<string, int> counts = CountOccurrences(items, keys, trace);                // Paso 3
            Dictionary<string, int> cumulative = BuildCumulativeCounts(keys, counts, trace);      // Paso 4
            string?[] output = PlaceItems(items, cumulative, trace);                              // Paso 5

            List<string> sorted = output.Select(x => x!).ToList();
            AppendResult(trace, sorted, ascending);                                               // Paso 6

            return new SortResult
            {
                Sorted = sorted,
                Counts = keys.Where(x => counts[x] > 0)
                             .Select(x => new KeyValuePair<string, int>(x, counts[x])).ToList(),
                Process = trace.ToString()
            };
        }

        private static decimal ParseNumber(string token)
            => decimal.Parse(token, IntegerStyle, CultureInfo.InvariantCulture);

        // Evita que el cero negativo se escriba como "-0".
        private static string FormatNumber(decimal value)
            => value == 0 ? "0" : value.ToString(CultureInfo.InvariantCulture);

        // "007", "+7" y "7" son el mismo valor: se escriben igual para contarse juntos.
        private static string Normalize(string token)
            => TryParseNumber(token, out decimal value) ? FormatNumber(value) : token;

        // Orden de los valores: primero los números (por valor) y después el texto (orden ordinal).
        // Así "10" va después de "9" y el resultado no depende del idioma del sistema.
        private static int CompareKeys(string a, string b)
        {
            bool aIsNumber = TryParseNumber(a, out decimal numberA);
            bool bIsNumber = TryParseNumber(b, out decimal numberB);

            if (aIsNumber && bIsNumber) return numberA.CompareTo(numberB);
            if (aIsNumber) return -1;
            if (bIsNumber) return 1;
            return string.CompareOrdinal(a, b);
        }

        // PASO 1: lista original (y aviso si algún número se escribió distinto)
        private static void AppendOriginalList(StringBuilder trace, List<string> original, List<string> items)
        {
            trace.AppendLine($"PASO 1: Lista original (n = {items.Count})");
            trace.AppendLine("  " + string.Join(", ", items));

            var changes = original.Zip(items, (before, after) => (before, after))
                                  .Where(x => x.before != x.after)
                                  .Select(x => $"{x.before} -> {x.after}")
                                  .Distinct()
                                  .ToList();
            if (changes.Count > 0)
                trace.AppendLine("  Nota: se normalizaron estos números: " + string.Join(", ", changes));

            trace.AppendLine();
        }

        // PASO 2: valores posibles (llaves) del arreglo de conteo
        private static List<string> BuildKeys(
            List<string> items, bool allInteger, bool ascending, StringBuilder trace)
        {
            trace.AppendLine("PASO 2: Determinar el rango de valores");

            List<string> keys = allInteger
                ? BuildKeysForIntegers(items, trace)
                : BuildKeysForOtherValues(items, trace);

            if (!ascending)
            {
                keys.Reverse();
                trace.AppendLine("  Orden descendente: se recorren los valores de mayor a menor.");
            }
            trace.AppendLine();
            return keys;
        }

        // Enteros: todos los valores de mínimo a máximo, salvo que el rango sea muy grande.
        private static List<string> BuildKeysForIntegers(List<string> items, StringBuilder trace)
        {
            decimal min = items.Min(x => ParseNumber(x));
            decimal max = items.Max(x => ParseNumber(x));

            decimal range;
            try { range = max - min + 1; }
            catch (OverflowException) { range = decimal.MaxValue; }   // rango absurdamente grande

            trace.AppendLine($"  Mínimo = {FormatNumber(min)}, Máximo = {FormatNumber(max)}  ->  tamaño del arreglo de conteo k = {FormatNumber(range)}");

            if (range <= MaxRangeToShow)
            {
                var keys = new List<string>();
                for (decimal value = min; value <= max; value++) keys.Add(FormatNumber(value));
                return keys;
            }

            trace.AppendLine("  (Rango grande: solo se usan los valores que aparecen, ordenando únicamente los distintos)");
            return GetDistinctSortedKeys(items);
        }

        // Texto o datos mezclados: solo los valores distintos que aparecen.
        private static List<string> BuildKeysForOtherValues(List<string> items, StringBuilder trace)
        {
            List<string> keys = GetDistinctSortedKeys(items);
            trace.AppendLine($"  Los elementos no son solo números: se usan los {keys.Count} valores distintos, ordenados:");
            trace.AppendLine("  " + string.Join(", ", keys));
            trace.AppendLine("  (Solo se ordenan los valores distintos; los elementos los ordena el conteo.)");
            return keys;
        }

        private static List<string> GetDistinctSortedKeys(List<string> items)
        {
            List<string> keys = items.Distinct().ToList();
            keys.Sort(CompareKeys);
            return keys;
        }

        // PASO 3: contar cuántas veces aparece cada valor
        private static Dictionary<string, int> CountOccurrences(List<string> items, List<string> keys, StringBuilder trace)
        {
            trace.AppendLine("PASO 3: Contar cuántas veces aparece cada elemento");
            var counts = keys.ToDictionary(x => x, _ => 0, StringComparer.Ordinal);
            foreach (string item in items)
            {
                counts[item]++;
                trace.AppendLine($"  Leo {item}  ->  conteo[{item}] = {counts[item]}");
            }
            trace.AppendLine("  Conteo final: " + string.Join(", ", keys.Select(x => $"{x}:{counts[x]}")));
            trace.AppendLine();
            return counts;
        }

        // PASO 4: conteo acumulado (suma de los conteos hasta cada valor)
        private static Dictionary<string, int> BuildCumulativeCounts(
            List<string> keys, Dictionary<string, int> counts, StringBuilder trace)
        {
            trace.AppendLine("PASO 4: Conteo acumulado (suma de los conteos hasta cada valor)");
            var cumulative = new Dictionary<string, int>(StringComparer.Ordinal);
            int runningTotal = 0;
            foreach (string key in keys)
            {
                int previousTotal = runningTotal;
                runningTotal += counts[key];
                cumulative[key] = runningTotal;
                trace.AppendLine($"  acum[{key}] = {previousTotal} + {counts[key]} = {runningTotal}");
            }
            trace.AppendLine();
            return cumulative;
        }

        // PASO 5: colocar cada elemento de derecha a izquierda (así el ordenamiento es estable).
        // Los conteos acumulados se van consumiendo al colocar.
        private static string?[] PlaceItems(List<string> items, Dictionary<string, int> cumulative, StringBuilder trace)
        {
            trace.AppendLine("PASO 5: Colocar cada elemento en su posición (de derecha a izquierda)");
            string?[] output = new string?[items.Count];
            for (int i = items.Count - 1; i >= 0; i--)
            {
                string item = items[i];
                int position = cumulative[item];
                output[position - 1] = item;
                cumulative[item]--;

                trace.Append($"  {item}  ->  posición {position}  (acum[{item}] baja a {cumulative[item]})");
                if (items.Count <= MaxOutputTrace)
                    trace.Append("   Salida: [" + string.Join(", ", output.Select(x => x ?? "_")) + "]");
                trace.AppendLine();
            }
            trace.AppendLine();
            return output;
        }

        // PASO 6: resultado
        private static void AppendResult(StringBuilder trace, List<string> sorted, bool ascending)
        {
            trace.AppendLine($"PASO 6: Resultado {(ascending ? "ascendente" : "descendente")}");
            trace.AppendLine("  " + string.Join(", ", sorted));
        }
    }
}
