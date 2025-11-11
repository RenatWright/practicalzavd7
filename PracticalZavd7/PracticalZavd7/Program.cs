using System;
using System.Threading;

class Program
{
    static int[] numbers = new int[18];
    static Random rand = new Random();

    static void Main()
    {
        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = rand.Next(0, 91);

        Console.WriteLine("Початковий масив:");
        Console.WriteLine(string.Join(", ", numbers));
        Console.WriteLine();

        Thread t0 = new Thread(PrintSquares);
        Thread t1 = new Thread(PrintLessThan50);

        t0.Start();
        t1.Start();

        t0.Join();
        t1.Join();

        Console.WriteLine("\nРоботу завершено.");
    }

    static void PrintSquares()
    {
        Console.WriteLine("Потік T0 — квадрати елементів:");
        foreach (int num in numbers)
        {
            Console.Write($"{num * num} ");
            Thread.Sleep(100);
        }
        Console.WriteLine();
    }

    static void PrintLessThan50()
    {
        Console.WriteLine("Потік T1 — числа, менші за 50:");
        foreach (int num in numbers)
        {
            if (num < 50)
                Console.Write($"{num} ");
            Thread.Sleep(100);
        }
        Console.WriteLine();
    }
}
