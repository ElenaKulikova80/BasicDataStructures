using System.Diagnostics;

namespace BasicDataStructures;

internal class Program
{
    private static void addValues(Array<int> array, int n)
    {
        for (int i = 0; i < n; i++)
            array.Add(i);
    }

    static void Main(string[] args)
    {
        Stopwatch sw = new Stopwatch();
        Array<int>[] arrays = new Array<int>[3];
        for (int N = 100; N <= 1000000; N *= 10)
        {
            Console.WriteLine("N = " + N.ToString());
            arrays[0] = new SinglayArray<int>();
            arrays[1] = new VectorArray<int>();
            arrays[2] = new FactorArray<int>();

            for (int i = 0; i < 3; i++)
            {
                sw.Restart();
                addValues(arrays[i], N);
                sw.Stop();
                Console.WriteLine(arrays[i].Name + ": " +
                    arrays[i].realloc.ToString() + " " +
                    sw.ElapsedMilliseconds + " мс");
            }
        }

        Stopwatch sw1 = new Stopwatch();
        for (int N = 100; N <= 1000000; N *= 10)
        {
            MatrixArray<int> freeArray = new MatrixArray<int>();
            Console.WriteLine("N = " + N.ToString());
            sw.Restart();
            for(int i = 0; i<N; i++)
            {
                freeArray.Add(i);
            }
            sw.Stop();
            Console.WriteLine(freeArray.Name + ": " + 
                freeArray.realloc.ToString() + " " +
                sw.ElapsedMilliseconds + " мс");
        }

    }
}
