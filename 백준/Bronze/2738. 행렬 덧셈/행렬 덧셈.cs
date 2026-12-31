using System;

public class Program
{
    public static void Main()
    {
        int[] parts = Array.ConvertAll(Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
        int n = parts[0];
        int m = parts[1];

        int[,] arr = new int[n, m];
        for (int i = 0; i < n; i++)
        {
            int[] nums = Array.ConvertAll(Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
            for (int j = 0; j < m; j++)
            {
                arr[i, j] = nums[j];
            }
        }

        for (int i = 0; i < n; i++)
        {
            int[] nums = Array.ConvertAll(Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
            for (int j = 0; j < m; j++)
            {
                arr[i, j] += nums[j];
            }
        }

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write(arr[i, j]);
                if (j != m - 1)
                {
                    Console.Write(' ');
                }
            }
            Console.WriteLine();
        }
    }
}