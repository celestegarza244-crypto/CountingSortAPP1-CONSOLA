# Counting Sort (Consola)

Aplicación didáctica que ordena una lista con el algoritmo **Counting Sort** y muestra, paso a paso,
cómo se cuenta, se acumula y se coloca cada elemento.

## Características
- Ordena **enteros**, **palabras**, **letras** y listas **mezcladas**, en orden ascendente o descendente.
- Muestra el proceso en 6 pasos, la tabla de conteos y el resultado final.
- Generador de elementos aleatorios con valores repetidos (ideal para Counting Sort).
- Ordenamiento **estable** (se coloca de derecha a izquierda con el conteo acumulado).
- Valida la entrada: sin elementos, solo separadores, decimales y más de 1000 elementos.
- **Benchmark** (opción 5 del menú): mide Counting Sort contra otros algoritmos, con tabla,
  gráfica y exportación a CSV (ver abajo).

## Requisitos
- **SDK de .NET 10** (el proyecto usa `net10.0`, aplicación de consola; funciona en cualquier sistema).

## Ejecutar
```
dotnet run --project CountingSortAPP1
```

## Benchmark
Se abre desde el botón **COMPARAR RENDIMIENTO (BENCHMARK)** de la ventana principal.

- **Configurable desde la interfaz:** tamaños (`100, 1000, 10000, ...`), repeticiones, rango de valores
  y algoritmos a comparar. Los valores iniciales y los límites salen de `BenchmarkDefaults`.
- **Mediciones justas:** mismos datos para todos los algoritmos, calentamiento previo (JIT), solo se cronometra
  la llamada a `Sort` y se usa la **mediana** de las repeticiones.
- **Verificación:** cada resultado se compara con un ordenamiento de referencia; un algoritmo rápido pero
  incorrecto se marca como "resultado incorrecto".
- **Resultados:** tabla (con el más rápido resaltado), gráfica de líneas (escala lineal o logarítmica) y
  exportación a CSV. Se puede cancelar y se muestran los resultados parciales.
- **Medir en Release:** `dotnet run -c Release --project CountingSortAPP1` (en Debug la ventana muestra un aviso).
- **Agregar un algoritmo:** crear una clase pública con constructor sin parámetros que implemente
  `ISortAlgorithm`; se descubre sola (por reflexión) y aparece en la lista, la tabla y la gráfica.
- **Diseño no fijo:** la ventana usa `TableLayoutPanel`, `FlowLayoutPanel`, `SplitContainer` y `Dock`
  (sin posiciones ni tamaños en píxeles), y la gráfica calcula sus márgenes según la fuente y el tamaño.

Algoritmos incluidos: Counting Sort, Array.Sort (Introsort), LINQ OrderBy, Merge Sort, Quick Sort e
Insertion Sort (se omite en tamaños muy grandes por ser O(n²)).

## Estructura
| Archivo | Responsabilidad |
|---|---|
| `CountingSortEngine.cs` | Algoritmo y paso a paso (sin dependencia de la interfaz) |
| `Form1.cs` | Interfaz: leer, validar y mostrar |
| `Benchmarking/ISortAlgorithm.cs` | Contrato de un algoritmo medible y descubrimiento automático |
| `Benchmarking/SortAlgorithms.cs` | Algoritmos comparados (sin trazas, solo el algoritmo) |
| `Benchmarking/BenchmarkRunner.cs` | Mide, verifica y calcula estadísticas (sin dependencia de la interfaz) |
| `Benchmarking/BenchmarkModels.cs` | Opciones, resultados y valores por defecto |
| `Benchmarking/BenchmarkCsvExporter.cs` | Exportación a CSV |
| `BenchmarkForm.cs` / `.Designer.cs` | Ventana del benchmark |
| `BenchmarkChart.cs` | Gráfica de líneas dibujada con GDI+ |
| `BenchmarkText.cs` | Textos en español de los mensajes creados desde código |

## Notas de diseño
- Se usa un diccionario "valor -> conteo" en lugar de un arreglo indexado por valor, para soportar
  rangos grandes, texto y datos mezclados con el mismo algoritmo.
- Solo se ordenan los valores **distintos** cuando el rango es grande o hay texto; los elementos
  los ordena siempre el conteo acumulado.
- Los números como `007` o `+7` se normalizan a `7` y el proceso lo indica.
- Solo se aceptan enteros; si caben en un `decimal` (±7.9 × 10²⁸) se tratan como números, y si no, como texto.


## Nota sobre la versión de consola
Se eliminaron únicamente los archivos de ventanas (`Form1`, `BenchmarkForm`, `BenchmarkChart`) y se reescribió `Program.cs` como menú de consola. `CountingSortEngine.cs`, la carpeta `Benchmarking/` y `BenchmarkText.cs` quedan **sin cambios**. En la consola la gráfica se sustituye por la tabla de resultados.
