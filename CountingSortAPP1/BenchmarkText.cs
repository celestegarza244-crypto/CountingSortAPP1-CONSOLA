namespace CountingSortAPP1
{
    /// <summary>
    /// Every user-facing message of the benchmark window that is created from code.
    /// (The captions of the controls themselves live in BenchmarkForm.Designer.cs.)
    /// Identifiers are in English; the displayed text is in Spanish.
    /// </summary>
    internal static class BenchmarkText
    {
        // Dialog titles
        public const string ErrorTitle = "Error";
        public const string InfoTitle = "Información";

        // Status bar
        public const string Ready = "Listo.";
        public const string Running = "Midiendo {0} con n = {1:N0}...";
        public const string Cancelling = "Cancelando...";
        public const string Cancelled = "Cancelado. Se muestran los resultados parciales.";
        public const string Finished = "Benchmark terminado.";
        public const string DebugWarning =
            "Aviso: la aplicación está compilada en Debug. Para medir tiempos reales ejecute en Release (dotnet run -c Release).";

        // Results grid
        public const string ColumnSize = "Tamaño (n)";
        public const string ColumnFastest = "Más rápido";
        public const string NotMeasured = "—";
        public const string Failed = "error";
        public const string Incorrect = "resultado incorrecto";
        public const string SkippedAbove = "omitido (n > {0:N0})";
        public const string TimeFormat = "F3";

        // Chart
        public const string ChartYAxis = "Tiempo (ms, mediana)";
        public const string ChartEmpty = "Ejecute el benchmark para ver la gráfica.";

        // Validation
        public const string NoSizes = "Escriba al menos un tamaño.";
        public const string InvalidSizes =
            "Los tamaños deben ser números enteros entre 1 y {0:N0}, separados por coma, espacio o punto y coma.";
        public const string NoAlgorithms = "Seleccione al menos un algoritmo.";
        public const string InvalidRange =
            "El rango no es válido: \"Valor mínimo\" debe ser menor o igual que \"Valor máximo\".";

        // Export
        public const string NothingToExport = "Primero ejecute el benchmark.";
        public const string CsvFilter = "Archivo CSV (*.csv)|*.csv";
        public const string ExportError = "No se pudo guardar el archivo: {0}";
        public const string RunError = "Ocurrió un error durante el benchmark: {0}";
    }
}
