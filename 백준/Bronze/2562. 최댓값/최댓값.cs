using System;

public class Program
{
    public static void Main()
    {
        int maxNum = 0;
        int maxIdx = -1;
        for (int i = 1; i < 10; i++)
        {
            int n = int.Parse(Console.ReadLine());
            if (n > maxNum)
            {
                maxNum = n;
                maxIdx = i;
            }
        }
        Console.WriteLine(maxNum);
        Console.WriteLine(maxIdx);
    }
}