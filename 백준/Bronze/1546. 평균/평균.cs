using System;
using System.Linq;

public class Program
{
    public static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
        int maxNum = arr.Max();
        double[] newArr = new double[n];
        for (int i = 0; i < n; i++)
        {
            newArr[i] = (double)arr[i] / maxNum * 100;
        }
        Console.WriteLine(newArr.Average());
    }
}