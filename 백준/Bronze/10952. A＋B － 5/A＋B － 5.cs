using System;

public class Program
{
    public static void Main()
    {
        while (true)
        {
            string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int a = int.Parse(parts[0]);
            int b = int.Parse(parts[1]);

            if (a == 0 && b == 0)
            {
                break;
            }

            Console.WriteLine(a + b);
        }
    }
}