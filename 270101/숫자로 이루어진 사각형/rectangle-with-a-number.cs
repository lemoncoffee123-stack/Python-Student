using System;

public class Codetree
{  
    public static void Main()
    {
        // Please write your code here.
        int n = int.Parse(Console.ReadLine());
        PrintNum(n);
    }

    public static void PrintNum(int n)
    {
        int k = 1;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (k == 10) k = 1;
                Console.Write(k);
                if (j != n - 1) Console.Write(' ');
                k++;
            }
            Console.WriteLine();
        }
    }
}
