using System;

public class Codetree
{  
    public static void Main()
    {
        // Please write your code here.
        for (int i = 0; i < 5; i++)
        {
            PrintStar();
        }
    }

    public static void PrintStar()
    {
        for (int i = 0; i < 10; i++)
        {
            Console.Write('*');
        }
        Console.WriteLine();
    }
}
