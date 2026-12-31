using System;

public class Program
{
    public static void Main()
    {
        int result = 0;
        bool[] check = new bool[42];
        for (int i = 0; i < 10; i++)
        {
            int n = int.Parse(Console.ReadLine());
            if (!check[n%42])
            {
                result++;
                check[n%42] = true;
            }
        }
        Console.WriteLine(result);
    }
}