using System;
using System.Globalization;

/// <summary>
/// Gestión de calificaciones con una matriz double de 5 x 3.
/// Filas: estudiantes. Columnas: cortes académicos.
/// Los tres cortes tienen el mismo peso; se aprueba con promedio >= 3,0.
/// </summary>
class Program
{
    // Constantes del problema
    const int ESTUDIANTES = 5;
    const int CORTES = 3;
    const double NOTA_MINIMA = 0.0;
    const double NOTA_MAXIMA = 5.0;
    const double NOTA_APROBACION = 3.0;

    static void Main()
    {
        double[,] notas = new double[ESTUDIANTES, CORTES];

        // 1 y 2. Solicitar las calificaciones por teclado (con validación)
        LeerNotas(notas);

        // 3. Mostrar la matriz completa
        MostrarMatriz(notas);

        // 4. Promedio de cada estudiante
        double[] promedios = CalcularPromediosEstudiantes(notas);
        MostrarPromediosEstudiantes(promedios);

        // 5. Estudiante con el promedio más alto
        MostrarMejorEstudiante(promedios);

        // 6. Promedio general del grupo
        double promedioGeneral = CalcularPromedioGeneral(notas);
        Console.WriteLine($"\nPromedio general del grupo: {promedioGeneral:F2}");

        // 7. Aprobados y reprobados
        MostrarAprobadosReprobados(promedios);

        // 8. Promedio de cada corte académico
        MostrarPromediosCortes(notas);
    }

    /// <summary>
    /// Pide una nota y repite la solicitud hasta recibir un número entre 0 y 5.
    /// Acepta punto o coma como separador decimal.
    /// </summary>
    static double LeerNota(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();

            if (entrada == null)
            {
                Console.WriteLine("Entrada finalizada. Programa terminado.");
                Environment.Exit(1);
            }

            entrada = entrada.Trim().Replace(',', '.');

            if (double.TryParse(entrada, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double nota)
                && nota >= NOTA_MINIMA && nota <= NOTA_MAXIMA)
            {
                return nota;
            }

            Console.WriteLine("  Entrada inválida. Ingrese un número entre 0 y 5.");
        }
    }

    /// <summary>
    /// Llena la matriz recorriéndola con dos ciclos for anidados.
    /// </summary>
    static void LeerNotas(double[,] notas)
    {
        Console.WriteLine("=== REGISTRO DE CALIFICACIONES ===");
        Console.WriteLine("Ingrese notas entre 0 y 5.\n");

        for (int i = 0; i < notas.GetLength(0); i++)
        {
            for (int j = 0; j < notas.GetLength(1); j++)
            {
                notas[i, j] = LeerNota($"Estudiante {i + 1}, Corte {j + 1}: ");
            }
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Muestra la matriz completa de calificaciones en forma de tabla.
    /// </summary>
    static void MostrarMatriz(double[,] notas)
    {
        Console.WriteLine("=== MATRIZ DE CALIFICACIONES ===");
        Console.Write("Estudiante".PadRight(12));
        for (int j = 0; j < notas.GetLength(1); j++)
        {
            Console.Write(("Corte " + (j + 1)).PadRight(10));
        }
        Console.WriteLine();

        for (int i = 0; i < notas.GetLength(0); i++)
        {
            Console.Write($"{i + 1,-12}");
            for (int j = 0; j < notas.GetLength(1); j++)
            {
                Console.Write($"{notas[i, j],-10:F1}");
            }
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Calcula el promedio de cada fila (estudiante).
    /// El acumulador se reinicia al comenzar cada fila.
    /// </summary>
    static double[] CalcularPromediosEstudiantes(double[,] notas)
    {
        double[] promedios = new double[notas.GetLength(0)];

        for (int i = 0; i < notas.GetLength(0); i++)
        {
            double suma = 0;
            for (int j = 0; j < notas.GetLength(1); j++)
            {
                suma += notas[i, j];
            }
            promedios[i] = suma / notas.GetLength(1);
        }

        return promedios;
    }

    static void MostrarPromediosEstudiantes(double[] promedios)
    {
        Console.WriteLine("\n=== PROMEDIO POR ESTUDIANTE ===");
        for (int i = 0; i < promedios.Length; i++)
        {
            string estado = promedios[i] >= NOTA_APROBACION ? "Aprobado" : "Reprobado";
            Console.WriteLine($"Estudiante {i + 1}: {promedios[i]:F2} - {estado}");
        }
    }

    /// <summary>
    /// Busca el promedio más alto. Si hay empate, se muestra el primero encontrado.
    /// </summary>
    static void MostrarMejorEstudiante(double[] promedios)
    {
        int mejor = 0;
        for (int i = 1; i < promedios.Length; i++)
        {
            if (promedios[i] > promedios[mejor])
            {
                mejor = i;
            }
        }

        Console.WriteLine($"\nMejor promedio: estudiante {mejor + 1} ({promedios[mejor]:F2})");
    }

    /// <summary>
    /// Promedio de todas las notas de la matriz (suma total / total de elementos).
    /// </summary>
    static double CalcularPromedioGeneral(double[,] notas)
    {
        double suma = 0;
        for (int i = 0; i < notas.GetLength(0); i++)
        {
            for (int j = 0; j < notas.GetLength(1); j++)
            {
                suma += notas[i, j];
            }
        }
        return suma / notas.Length;
    }

    static void MostrarAprobadosReprobados(double[] promedios)
    {
        int aprobados = 0;
        int reprobados = 0;

        for (int i = 0; i < promedios.Length; i++)
        {
            if (promedios[i] >= NOTA_APROBACION)
                aprobados++;
            else
                reprobados++;
        }

        Console.WriteLine($"Aprobados: {aprobados}");
        Console.WriteLine($"Reprobados: {reprobados}");
    }

    /// <summary>
    /// Promedio de cada columna (corte). Aquí el ciclo externo recorre las columnas.
    /// </summary>
    static void MostrarPromediosCortes(double[,] notas)
    {
        Console.WriteLine("\n=== PROMEDIO POR CORTE ===");
        for (int j = 0; j < notas.GetLength(1); j++)
        {
            double suma = 0;
            for (int i = 0; i < notas.GetLength(0); i++)
            {
                suma += notas[i, j];
            }
            double promedioCorte = suma / notas.GetLength(0);
            Console.WriteLine($"Corte {j + 1}: {promedioCorte:F2}");
        }
    }
}
