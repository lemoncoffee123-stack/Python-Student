using System;

public class Program
{
    public static void Main()
    {
        int[] parts = Array.ConvertAll(Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
        int n = parts[0];
        int m = parts[1];

        int[] arr = new int[n];

        for (int i = 0; i < m; i++)
        {
            int[] nums = Array.ConvertAll(Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
            int a = nums[0] - 1;
            int b = nums[1] - 1;
            int k = nums[2];

            for (int j = a; j <= b; j++)
            {
                arr[j] = k;
            }
        }
        Console.WriteLine(string.Join(' ', arr));
    }
}