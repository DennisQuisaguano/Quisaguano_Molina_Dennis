using System;

namespace ExamenOrdenamiento
{
    // ===================================
    // PARTE 1: SOLUCIÓN REFACTORIZADA
    // ===================================
    public static class OrdenadorIndices
    {
        // Genera índices ordenados usando Bubble Sort
        public static int[] GenerarIndices(int[] vector, bool ascendente)
        {
            int n = vector.Length;
            int[] indices = InicializarIndices(n);

            int i = 0;
            do
            {
                int j = 0;
                do
                {
                    bool intercambiar = ascendente
                        ? vector[indices[j]] > vector[indices[j + 1]]
                        : vector[indices[j]] < vector[indices[j + 1]];

                    if (intercambiar)
                        Intercambiar(indices, j, j + 1);

                    j++;
                } while (j < n - 1 - i);

                i++;
            } while (i < n - 1);

            return indices;
        }

        private static int[] InicializarIndices(int n)
        {
            int[] indices = new int[n];
            int i = 0;

            do
            {
                indices[i] = i;
                i++;
            } while (i < n);

            return indices;
        }

        private static void Intercambiar(int[] vector, int a, int b)
        {
            int temp = vector[a];
            vector[a] = vector[b];
            vector[b] = temp;
        }
    }

    // ========================================
    // PARTE 2: NUEVA SOLUCIÓN (ALGORITMO)
    // ========================================
    public static class OrdenadorSeleccion
    {
        // ALGORITMO DIFERENTE: SELECTION SORT POR ÍNDICES
        public static int[] GenerarIndicesSeleccion(int[] vector, bool ascendente)
        {
            int n = vector.Length;
            int[] indices = InicializarIndices(n);

            int i = 0;
            do
            {
                int posicion = i;
                int j = i + 1;

                do
                {
                    bool condicion = ascendente
                        ? vector[indices[j]] < vector[indices[posicion]]
                        : vector[indices[j]] > vector[indices[posicion]];

                    if (condicion)
                        posicion = j;

                    j++;
                } while (j < n);

                if (posicion != i)
                    Intercambiar(indices, i, posicion);

                i++;
            } while (i < n - 1);

            return indices;
        }

        private static int[] InicializarIndices(int n)
        {
            int[] indices = new int[n];
            int i = 0;

            do
            {
                indices[i] = i;
                i++;
            } while (i < n);

            return indices;
        }

        private static void Intercambiar(int[] vector, int a, int b)
        {
            int temp = vector[a];
            vector[a] = vector[b];
            vector[b] = temp;
        }
    }

    // ===================================
    // UTILIDADES (REUTILIZABLES)
    // ===================================
    public static class Impresor
    {
        public static void ImprimirVector(int[] vector)
        {
            int i = 0;
            do
            {
                Console.Write(vector[i] + "\t");
                i++;
            } while (i < vector.Length);

            Console.WriteLine();
        }

        public static void ImprimirConIndices(int[] vector, int[] indices)
        {
            int i = 0;
            do
            {
                Console.Write(vector[indices[i]] + "\t");
                i++;
            } while (i < indices.Length);

            Console.WriteLine();
        }
    }

    // ===================================
    // PROGRAMA PRINCIPAL (UI)
    // ===================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de elementos: ");
            int n = int.Parse(Console.ReadLine());

            int[] vector = new int[n];

            int i = 0;
            do
            {
                Console.Write($"Elemento [{i}]: ");
                vector[i] = int.Parse(Console.ReadLine());
                i++;
            } while (i < n);

            Console.WriteLine("\nVector original:");
            Impresor.ImprimirVector(vector);

            // --------- SOLUCIÓN 1 ----------
            var asc = OrdenadorIndices.GenerarIndices(vector, true);
            var desc = OrdenadorIndices.GenerarIndices(vector, false);

            Console.WriteLine("\nBubble Sort (por índices):");
            Console.Write("Ascendente: ");
            Impresor.ImprimirConIndices(vector, asc);

            Console.Write("Descendente: ");
            Impresor.ImprimirConIndices(vector, desc);

            // --------- SOLUCIÓN 2 ----------
            var ascSel = OrdenadorSeleccion.GenerarIndicesSeleccion(vector, true);
            var descSel = OrdenadorSeleccion.GenerarIndicesSeleccion(vector, false);

            Console.WriteLine("\nSelection Sort (solución alternativa):");
            Console.Write("Ascendente: ");
            Impresor.ImprimirConIndices(vector, ascSel);

            Console.Write("Descendente: ");
            Impresor.ImprimirConIndices(vector, descSel);

            Console.WriteLine("\nVector original intacto:");
            Impresor.ImprimirVector(vector);

            Console.ReadKey();
        }
    }

        
}