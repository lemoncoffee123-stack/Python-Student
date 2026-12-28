using System;

public class Program
{
    public static void Main()
    {
        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int a = int.Parse(parts[0]);
        int b = int.Parse(parts[1]);

        double result = (double) a / b;
        Console.WriteLine(result);
    }
}