using System;
using System.Threading;

class Program
{
    static bool[] stopFlags;

    static void Main()
    {
        Console.Write("Введіть кількість потоків: ");
        int threadCount = int.Parse(Console.ReadLine());

        stopFlags = new bool[threadCount];
        Thread[] threads = new Thread[threadCount];

        Console.WriteLine("\n=== Запуск програми ===\n");

        // створення потоків
        for (int i = 0; i < threadCount; i++)
        {
            int index = i;
            threads[i] = new Thread(() => SumSequence(index));
            threads[i].Start();
        }

        // керуючий потік
        for (int i = 0; i < threadCount; i++)
        {
            Thread.Sleep(2000);
            stopFlags[i] = true;
            Console.WriteLine($"[КЕРУВАННЯ] Потік {i} отримав сигнал завершення");
        }

        // завершення
        foreach (var t in threads)
        {
            t.Join();
        }

        Console.WriteLine("\n=== Усі потоки завершили роботу ===");
    }

    static void SumSequence(int threadNumber)
    {
        int step = threadNumber + 1;
        int sum = 0;
        int count = 0;
        int i = 0;

        while (!stopFlags[threadNumber])
        {
            sum += i * step;
            count++;
            i++;

            Thread.Sleep(100);
        }

        Console.WriteLine(
            $"[Tread {threadNumber}] Sum = {sum}, Elements = {count}"
        );
    }
}