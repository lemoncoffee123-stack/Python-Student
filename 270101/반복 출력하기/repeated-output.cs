using System;

public class Codetree
{  
    public static void Main()
    {
        // Please write your code here.
        int n = int.Parse(Console.ReadLine());
        PrintStar(n);
    }

    public static void PrintStar(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("12345^&*()_");
        }
    }
}
