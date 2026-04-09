namespace Examen_Primer_Parcial_Software;


class Program
{
  static void Main(string[] args)
  {
    int n, i = 0, k = 0;

    Console.Write("Ingrese tamaño del vector: ");
    n = int.Parse(Console.ReadLine());

    int[] v = new int[n];
    int[] v2 = new int[n];
    bool[] b = new bool[n];

    // ingreso de datos
    while (i < n)
    {
      Console.Write("Ingrese valor [" + i + "]: ");
      v[i] = int.Parse(Console.ReadLine());
      i++;
    }

    // ORDENAMIENTO ASCENDENTE
    k = 0;
    while (k < n)
    {
      int m = 999999;
      int pos = -1;

      for (i = 0; i < n; i++)
      {
        if (b[i] == false)
        {
          if (v[i] < m)
          {
            m = v[i];
            pos = i;
          }
        }
      }

      v2[k] = pos;
      b[pos] = true;
      k++;
    }

    Console.WriteLine("\nVector ordenado ascendente:");
    for (i = 0; i < n; i++)
    {
      Console.WriteLine(v[v2[i]]);
    }

    // reiniciar marcas
    for (i = 0; i < n; i++)
    {
      b[i] = false;
    }

    // ORDENAMIENTO DESCENDENTE
    k = 0;
    while (k < n)
    {
      int m = -999999;
      int pos = -1;

      for (i = 0; i < n; i++)
      {
        if (b[i] == false)
        {
          if (v[i] > m)
          {
            m = v[i];
            pos = i;
          }
        }
      }

      v2[k] = pos;
      b[pos] = true;
      k++;
    }

    Console.WriteLine("\nVector ordenado descendente:");
    for (i = 0; i < n; i++)
    {
      Console.WriteLine(v[v2[i]]);
    }
  }
}

public class OrdenadorPorIndices
{
    // Genera un vector de índices ordenado (NO modifica ni copia el original)
    // ascending = true  → orden ascendente
    // ascending = false → orden descendente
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

    

    public static int[] GenerarIndicesOrdenados2(int[] vector, bool ascending)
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

    }


