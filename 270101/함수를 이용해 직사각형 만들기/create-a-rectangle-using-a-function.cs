using System;

public class Codetree
{  
    public static void Main()
    {
        // Please write your code here.
        int[] parts = Array.ConvertAll(Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
        int n = parts[0];
        int m = parts[1];
        PrintSqure(n, m);
    }

    public static void PrintSqure(int n, int m)
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write(1);
            }
            Console.WriteLine();
        }
    }
}
