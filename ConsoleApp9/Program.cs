using System;
using System.Threading;

class Program
{
    static int[] numbers = new int[10000];

    static void Main()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("SP - Threads");
            Console.WriteLine("1 - Завдання 1-3");
            Console.WriteLine("2 - Завдання 4-5");
            Console.WriteLine("0 - Вихід");

            Console.Write("\nВаш вибір: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Tasks1To3();
                    break;

                case "2":
                    Tasks4To5();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Невірний вибір!");
                    Pause();
                    break;
            }
        }
    }

    static void Tasks1To3()
    {
        Console.Clear();

        Console.WriteLine("=== Завдання 1-3 ===");

        Console.Write("Початок діапазону: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Кінець діапазону: ");
        int end = int.Parse(Console.ReadLine());

        Console.Write("Кількість потоків: ");
        int threadCount = int.Parse(Console.ReadLine());

        int total = end - start + 1;
        int part = total / threadCount;

        Thread[] threads = new Thread[threadCount];

        int currentStart = start;

        for (int i = 0; i < threadCount; i++)
        {
            int localStart = currentStart;

            int localEnd;

            if (i == threadCount - 1)
                localEnd = end;
            else
                localEnd = localStart + part - 1;

            threads[i] = new Thread(() =>
            {
                for (int num = localStart; num <= localEnd; num++)
                {
                    Console.WriteLine(
                        $"Потік {Thread.CurrentThread.ManagedThreadId}: {num}"
                    );

                    Thread.Sleep(50);
                }
            });

            currentStart = localEnd + 1;
        }

        foreach (Thread t in threads)
            t.Start();

        foreach (Thread t in threads)
            t.Join();

        Pause();
    }

    static void Tasks4To5()
    {
        Console.Clear();

        Console.WriteLine("=== Завдання 4-5 ===");

        Random random = new Random();

        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = random.Next(1, 100000);

        int min = 0;
        int max = 0;
        double avg = 0;

        Thread printThread = new Thread(() =>
        {
            Console.WriteLine("\nМасив чисел:\n");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");

                if ((i + 1) % 20 == 0)
                    Console.WriteLine();
            }
        });

        Thread minThread = new Thread(() =>
        {
            min = numbers[0];

            foreach (int num in numbers)
            {
                if (num < min)
                    min = num;
            }

            Console.WriteLine($"\nMIN = {min}");
        });

        Thread maxThread = new Thread(() =>
        {
            max = numbers[0];

            foreach (int num in numbers)
            {
                if (num > max)
                    max = num;
            }

            Console.WriteLine($"\nMAX = {max}");
        });

        Thread avgThread = new Thread(() =>
        {
            long sum = 0;

            foreach (int num in numbers)
                sum += num;

            avg = (double)sum / numbers.Length;

            Console.WriteLine($"\nAVG = {avg:F2}");
        });

        printThread.Start();
        minThread.Start();
        maxThread.Start();
        avgThread.Start();

        printThread.Join();
        minThread.Join();
        maxThread.Join();
        avgThread.Join();

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("\n\nНатисніть Enter...");
        Console.ReadLine();
    }
}