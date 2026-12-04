# 🔢 Counting Sort — Consola

> *«Ordenar contando, no comparando»*

Programa de **consola** en **C# (.NET 10)** para aprender cómo funciona el algoritmo **Counting Sort**. Escribes (o generas) una lista, el programa la ordena y te enseña cada paso: cómo se cuenta, cómo se acumula y dónde cae cada elemento. Además trae un **benchmark** para ver qué tan rápido es frente a otros algoritmos.


**Autora:** Celeste Anyelique Garza Mauricio

---

## ✨ Qué puedes hacer con él

- Ordenar **números enteros, palabras, letras o una mezcla de todo**, de menor a mayor o al revés.
- Ver el **proceso en 6 pasos**, la **tabla de conteos** y el **resultado final**.
- Generar listas aleatorias que **siempre incluyen valores repetidos**, que es donde Counting Sort luce.
- Comparar el rendimiento con **Array.Sort, LINQ OrderBy, Merge Sort, Quick Sort e Insertion Sort**, con tabla de resultados y exportación a CSV.

## 📊 Resultados

Tiempo en **milisegundos** (mediana de 5 repeticiones). Datos aleatorios entre 0 y 1000, semilla fija `12345`, mismos datos para todos los algoritmos. Salen de la opción **5** del propio programa, en modo Release. En **negritas**, el más rápido de cada fila.

| n | Counting Sort | Array.Sort | Quick Sort | Merge Sort | LINQ OrderBy | Insertion Sort |
|---:|---:|---:|---:|---:|---:|---:|
| 100 | 0.008 | **0.001** | 0.002 | 0.004 | 0.011 | 0.004 |
| 1 000 | **0.014** | 0.038 | 0.055 | 0.079 | 0.175 | 0.284 |
| 10 000 | **0.099** | 0.628 | 0.729 | 0.978 | 2.043 | 18.825 |
| 100 000 | **1.018** | 6.315 | 5.756 | 9.686 | 28.253 | omitido |

**Conclusiones**

- Con 100 elementos casi no hay diferencia: todos tardan una fracción de milisegundo.
- Desde 1 000 elementos Counting Sort gana, y con 100 000 es unas **6 veces más rápido** que `Array.Sort` y unas **28 veces** más que `LINQ OrderBy`.
- Insertion Sort crece de forma cuadrática, por eso se omite a partir de 50 000 elementos.
- La ventaja existe porque aquí el rango de valores (1 001) es pequeño frente a la cantidad de datos. Con rangos enormes, Counting Sort perdería su ventaja.

> ⚠️ **Sobre estas cifras:** se midieron con **.NET 8 sobre Linux (1 núcleo, Xeon 2.1 GHz)**, porque el entorno donde se prepararon no tenía .NET 10; el código es el mismo. En tu computadora saldrán otros tiempos absolutos, pero el orden entre algoritmos se mantiene. Para cifras propias, ejecuta la opción 5 en Release.

## 🕹️ Cómo se usa

Al iniciar aparece este menú, que vuelve a mostrarse después de cada acción:

```
==================== COUNTING SORT ====================
Total de elementos: 0 | Orden: Sin orden
-------------------------------------------------------
 1. Escribir elementos
 2. Generar elementos aleatorios
 3. Elegir orden (ascendente / descendente)
 4. ORDENAR
 5. Comparar rendimiento (benchmark)
 6. Limpiar
 0. Salir
Opción:
```

| Opción | Qué hace |
|:---:|---|
| **1** | Pide una línea con los elementos, separados por coma, espacio, punto y coma o tabulador (por ejemplo `5, 3, 8 3 1;5`). Reemplaza la lista actual. |
| **2** | Genera elementos aleatorios. Pregunta la cantidad (1 a 1000, por defecto 10), el tipo (1 enteros, 2 palabras, 3 letras, 4 mezclado) y, para enteros y mezclado, el rango `Desde` (1) y `Hasta` (100). **Enter** acepta el valor por defecto. |
| **3** | Elige `1` ascendente o `2` descendente. |
| **4** | Ordena y muestra **PROCESO**, **TABLA DE CONTEOS** y **RESULTADO**. Si no elegiste orden, lo pregunta en ese momento. |
| **5** | Abre el benchmark. |
| **6** | Borra la lista y el orden elegido. |
| **0** | Sale del programa. |

**Ejemplo rápido:** opción `1` → `4 2 2 8 3 3 1` → opción `3` → `1` → opción `4`. Termina así:

```
---------------- TABLA DE CONTEOS ----------------
Elemento | Conteo
---------+-------
1        | 1
2        | 2
3        | 2
4        | 1
8        | 1

---------------- RESULTADO ----------------
1, 2, 2, 3, 3, 4, 8
Total de elementos: 7 | Orden: Ascendente
```

**Ejemplo con datos mezclados** (`pera uva kiwi pera 7 B A 7 uva`):

```
Ascendente:   7, 7, A, B, kiwi, pera, pera, uva, uva
Descendente:  uva, uva, pera, pera, kiwi, B, A, 7, 7
```

> **Diferencias con la versión de ventana:** aquí el orden no se vuelve a aplicar solo al cambiarlo (hay que usar otra vez la opción 4), los errores salen en **rojo** en la terminal y la gráfica se reemplaza por la tabla de resultados.

### Qué hace el generador aleatorio

Toma un grupo pequeño de valores distintos (cerca de `n / 2.5`, siempre menos que `n`) y rellena la lista repitiéndolos. Las palabras salen de `manzana, pera, uva, sandía, naranja, fresa, kiwi, mango, cereza, piña`; las letras, de la A a la Z; y en modo mixto se combinan los tres tipos.

---

## 🧠 Cómo funciona por dentro

Counting Sort **no compara** elementos entre sí. Cuenta cuántas veces aparece cada valor y con eso calcula la posición final de cada uno.

| Propiedad | Valor |
|---|---|
| Complejidad | O(n + k), con *k* = tamaño del rango de valores |
| Estable | Sí: los iguales conservan su orden original |
| Mejor cuando | Hay muchos datos y pocos valores distintos |
| Punto débil | Rangos enormes gastan memoria y tiempo |

Ejemplo real con la lista `4, 2, 2, 8, 3, 3, 1` (ascendente):

| Valor | Conteo | Acumulado | Posiciones finales |
|:---:|:---:|:---:|:---:|
| 1 | 1 | 1 | 1 |
| 2 | 2 | 3 | 2, 3 |
| 3 | 2 | 5 | 4, 5 |
| 4 | 1 | 6 | 6 |
| 5, 6, 7 | 0 | 6 | — |
| 8 | 1 | 7 | 7 |

Resultado: `1, 2, 2, 3, 3, 4, 8`

| Paso | Qué ocurre |
|---|---|
| 1 | Se muestra la lista original (y se avisa si un número se normalizó, como `007` → `7`). |
| 2 | Se calcula el mínimo, el máximo y el tamaño `k` del arreglo de conteo. |
| 3 | Se recorre la lista contando cada valor. |
| 4 | Se suman los conteos para obtener el conteo acumulado. |
| 5 | Se colocan los elementos **de derecha a izquierda** usando el acumulado (así es estable). |
| 6 | Se muestra la lista ordenada. |

<details>
<summary>Ver la salida completa de ejemplo</summary>

```
PASO 1: Lista original (n = 7)
  4, 2, 2, 8, 3, 3, 1

PASO 2: Determinar el rango de valores
  Mínimo = 1, Máximo = 8  ->  tamaño del arreglo de conteo k = 8

PASO 3: Contar cuántas veces aparece cada elemento
  Leo 4  ->  conteo[4] = 1
  Leo 2  ->  conteo[2] = 1
  Leo 2  ->  conteo[2] = 2
  Leo 8  ->  conteo[8] = 1
  Leo 3  ->  conteo[3] = 1
  Leo 3  ->  conteo[3] = 2
  Leo 1  ->  conteo[1] = 1
  Conteo final: 1:1, 2:2, 3:2, 4:1, 5:0, 6:0, 7:0, 8:1

PASO 4: Conteo acumulado (suma de los conteos hasta cada valor)
  acum[1] = 0 + 1 = 1
  acum[2] = 1 + 2 = 3
  acum[3] = 3 + 2 = 5
  acum[4] = 5 + 1 = 6
  acum[5] = 6 + 0 = 6
  acum[6] = 6 + 0 = 6
  acum[7] = 6 + 0 = 6
  acum[8] = 6 + 1 = 7

PASO 5: Colocar cada elemento en su posición (de derecha a izquierda)
  1  ->  posición 1  (acum[1] baja a 0)   Salida: [1, _, _, _, _, _, _]
  3  ->  posición 5  (acum[3] baja a 4)   Salida: [1, _, _, _, 3, _, _]
  3  ->  posición 4  (acum[3] baja a 3)   Salida: [1, _, _, 3, 3, _, _]
  8  ->  posición 7  (acum[8] baja a 6)   Salida: [1, _, _, 3, 3, _, 8]
  2  ->  posición 3  (acum[2] baja a 2)   Salida: [1, _, 2, 3, 3, _, 8]
  2  ->  posición 2  (acum[2] baja a 1)   Salida: [1, 2, 2, 3, 3, _, 8]
  4  ->  posición 6  (acum[4] baja a 5)   Salida: [1, 2, 2, 3, 3, 4, 8]

PASO 6: Resultado ascendente
  1, 2, 2, 3, 3, 4, 8
```

</details>

### Detalles que conviene saber

- **Orden en listas mezcladas:** primero los números (por valor) y después el texto (orden ordinal). Así `10` va después de `9`, sin depender del idioma del sistema.
- **Solo enteros:** los decimales se rechazan. Un entero que cabe en un `decimal` (±7.9 × 10²⁸) se trata como número; si no cabe, como texto.
- **Punto y coma:** el punto siempre es decimal y la coma siempre separa elementos (`3,5` son dos elementos: `3` y `5`).
- **Rangos grandes o texto:** solo se ordenan los valores **distintos**; los elementos los coloca siempre el conteo acumulado, nunca `OrderBy`.
- **Tildes y «ñ»:** la consola se configura en UTF-8 para mostrarlas bien.

---

## ⏱️ El benchmark (opción 5)

El programa pregunta la configuración; **Enter** acepta el valor entre corchetes.

| Ajuste | Valor inicial | Límite |
|---|---|---|
| Tamaños (n) | `100, 1000, 10000, 100000` | 1 a 10 000 000 |
| Repeticiones | 5 | 1 a 100 |
| Valor mínimo / máximo | 0 / 1000 | −1 000 000 a 1 000 000 |
| Algoritmos | todos | se eligen por número, separados por coma (por ejemplo `2, 6`) |

Mientras mide, imprime el avance (`[3/24] Midiendo Insertion Sort con n = 100...`). Con **Ctrl + C** se cancela la medición **sin cerrar el programa** y se muestran los resultados parciales. Al terminar imprime la tabla con la columna **Más rápido** y ofrece **exportar a CSV** (escribes una ruta, o Enter para omitir). El CSV trae `Algorithm, Size, Status, MedianMs, MeanMs, MinMs`.

**Para que la comparación sea justa:**

- Todos los algoritmos reciben **los mismos datos**.
- Hay un **calentamiento** previo, para que la compilación JIT no afecte los tiempos.
- Solo se cronometra la llamada a `Sort`.
- Se reporta la **mediana**, que aguanta mejor los valores atípicos.
- Cada resultado se **verifica** contra un ordenamiento de referencia: si un algoritmo es rápido pero se equivoca, se marca como *resultado incorrecto*.

### ➕ Agregar tu propio algoritmo

Crea una clase pública con constructor sin parámetros que implemente `ISortAlgorithm`. Se descubre sola y aparece en la lista de algoritmos y en la tabla.

```csharp
namespace CountingSortAPP1.Benchmarking
{
    public sealed class MiAlgoritmo : ISortAlgorithm
    {
        public string Name => "Mi Algoritmo";
        public int? MaxRecommendedSize => null;   // null = sin límite
        public void Sort(int[] data)
        {
            // ordena 'data' de forma ascendente, en el mismo arreglo
        }
    }
}
```

---

## 🛡️ Validaciones

| Si ocurre esto… | El programa avisa… |
|---|---|
| La línea de elementos está vacía | «Por favor, ingrese elementos para ordenar.» |
| Solo hay separadores (`,,,`) | «No se encontró ningún elemento…» |
| Hay más de 1000 elementos | «Hay demasiados elementos (N). El máximo es 1000.» |
| Hay decimales (`3.5`) | «Este programa no acepta números decimales…» |
| La cantidad aleatoria no está entre 1 y 1000 | «Por favor, ingrese una cantidad válida de elementos (1 a 1000).» |
| El tipo de dato no está entre 1 y 4 | «Seleccione un tipo de dato.» |
| `Desde` es mayor que `Hasta` | «El rango no es válido…» |
| Opción de menú inexistente | «Opción no válida.» |
| Se ordena sin elementos | «Por favor, ingrese elementos para ordenar.» |

