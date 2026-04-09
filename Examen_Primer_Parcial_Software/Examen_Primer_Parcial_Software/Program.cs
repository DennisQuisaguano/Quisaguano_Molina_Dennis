namespace Examen_Primer_Parcial_Software;


class Program
{
    public class OrdenadorPorIndices
    {
    //    // Genera un vector de índices ordenado (NO modifica ni copia el original)
    //    // ascending = true  → orden ascendente
    //    // ascending = false → orden descendente
     public static int[] GenerarIndicesOrdenados(int[] vector, bool ascending)
      {
            int n = vector.Length;

            // Vector auxiliar de índices: empieza como [0, 1, 2, ..., n-1]
            int[] indices = new int[n];
            int i = 0;
            do
            {
                indices[i] = i;
                i++;
            } while (i < n);
            
            // Ordenar el vector de índices con Bubble Sort (do-while interior)
            // Se comparan los VALORES del vector original usando los índices
            int j;
            i = 0;
            do
            {
                j = 0;
                do
                {
                    bool debeIntercambiar = ascending
                        ? vector[indices[j]] > vector[indices[j + 1]]
                        : vector[indices[j]] < vector[indices[j + 1]];
                    
                     if (debeIntercambiar)
                    {
                        // Solo intercambiamos índices, NUNCA tocamos el vector original
                        int temp = indices[j];
                        indices[j] = indices[j + 1];
                        indices[j + 1] = temp;
                    }
                    j++;
                } while (j < n - 1 - i);
                     i++;
            } while (i < n - 1);

            return indices;
       }

    public static void ImprimirIndices(int[] indices)
        {
            int i = 0;
            do
            {
                Console.Write(indices[i]);
                if (i < indices.Length - 1) Console.Write("\t");
                i++;
            } while (i < indices.Length);
            Console.WriteLine();
        }
    }

    // ──────────────────────────────────────────────────────────────
    //  SOLUCIÓN ALTERNATIVA: Insertion Sort por índices
    //  distinta al Bubble Sort usado arriba
    // ──────────────────────────────────────────────────────────────
    public class OrdenadorAlternativo
    {
        // Usa Insertion Sort para ordenar el vector de índices
        public static int[] GenerarIndicesInsertionSort(int[] vector, bool ascending)
        {
            int n = vector.Length;

            int[] indices = new int[n];
            int k = 0;
            do
            {
                indices[k] = k;
                k++;
            } while (k < n);

            // Insertion Sort sobre el vector de índices
            int i = 1;
            do
            {
                int indiceActual = indices[i];
                int valorActual = vector[indiceActual];
                int j = i - 1;

                bool condicion = ascending
                    ? j >= 0 && vector[indices[j]] > valorActual
                    : j >= 0 && vector[indices[j]] < valorActual;

                do
                {
                    indices[j + 1] = indices[j];
                    j--;

                    condicion = ascending
                        ? j >= 0 && vector[indices[j]] > valorActual
                        : j >= 0 && vector[indices[j]] < valorActual;
                } while (condicion);

                indices[j + 1] = indiceActual;
                i++;
            } while (i < n);

            return indices;
        }
    }
    public static void ImprimirConIndices(int[] vectorOriginal, int[] indices)
    {
        int i = 0;
        do
        {
            Console.Write(vectorOriginal[indices[i]]);
            if (i < indices.Length - 1) Console.Write("\t");
            i++;
        } while (i < indices.Length);
        Console.WriteLine();
    }

    static void Main(string[] args)
        {

            Console.Write("Ingrese la cantidad de elementos (n): ");
            int n = int.Parse(Console.ReadLine());

            int[] vectorOriginal = new int[n];
            int i = 0;
            do
            {
                Console.Write($"  Elemento [{i}]: ");
                vectorOriginal[i] = int.Parse(Console.ReadLine());
                i++;
            } while (i < n);

            Console.WriteLine();

            Console.WriteLine("Vector original:");
            Console.Write("  Índice : ");
            i = 0;
            do { Console.Write($"{i}\t"); i++; } while (i < n);
            Console.WriteLine();
            Console.Write("  Valor  : ");
            i = 0;
            do { Console.Write($"{vectorOriginal[i]}\t"); i++; } while (i < n);
            Console.WriteLine("\n");

            int[] indicesAsc = OrdenadorPorIndices.GenerarIndicesOrdenados(vectorOriginal, ascending: true);
            int[] indicesDesc = OrdenadorPorIndices.GenerarIndicesOrdenados(vectorOriginal, ascending: false);

            Console.WriteLine("Vector de índices ordenados (Bubble Sort):");
            Console.Write("  Ascendente  : ");
            OrdenadorPorIndices.ImprimirIndices(indicesAsc);
            Console.Write("  Descendente : ");
            OrdenadorPorIndices.ImprimirIndices(indicesDesc);
            Console.WriteLine();

            Console.WriteLine("Impresión de valores usando el vector de índices:");
            Console.Write("  Ascendente  : ");
            OrdenadorPorIndices.ImprimirConIndices(vectorOriginal, indicesAsc);
            Console.Write("  Descendente : ");
            OrdenadorPorIndices.ImprimirConIndices(vectorOriginal, indicesDesc);
            Console.WriteLine();

            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("SOLUCIÓN ALTERNATIVA (Insertion Sort):");
            int[] indicesAscAlt = OrdenadorAlternativo.GenerarIndicesInsertionSort(vectorOriginal, ascending: true);
            int[] indicesDescAlt = OrdenadorAlternativo.GenerarIndicesInsertionSort(vectorOriginal, ascending: false);

            Console.Write("  Índices Asc  : ");
            OrdenadorPorIndices.ImprimirIndices(indicesAscAlt);
            Console.Write("  Índices Desc : ");
            OrdenadorPorIndices.ImprimirIndices(indicesDescAlt);
            Console.WriteLine();

            Console.Write("  Valores Asc  : ");
            OrdenadorPorIndices.ImprimirConIndices(vectorOriginal, indicesAscAlt);
            Console.Write("  Valores Desc : ");
            OrdenadorPorIndices.ImprimirConIndices(vectorOriginal, indicesDescAlt);

            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine("Verificación: vector original intacto:");
            Console.Write("  Valores : ");
            i = 0;
            do { Console.Write($"{vectorOriginal[i]}\t"); i++; } while (i < n);
            Console.WriteLine("\n===========================================");

            Console.ReadKey();
        }



    }
