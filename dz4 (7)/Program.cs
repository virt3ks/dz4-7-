using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, 5, 8, 20, 3, 7, 15 };

        Task[] tasks = new Task[4];

        int min = 0, max = 0;
        double average = 0;
        int sum = 0;
        tasks[0] = Task.Run(() =>
        {
            min = FindMin(numbers);
        });
        tasks[1] = Task.Run(() =>
        {
            max = FindMax(numbers);
        });
        tasks[2] = Task.Run(() =>
        {
            sum = CalculateSum(numbers);
        });
        tasks[3] = Task.Run(() =>
        {
            average = CalculateAverage(numbers);
        });
        Task.WaitAll(tasks);

        Console.WriteLine($"Мінімум: {min}");
        Console.WriteLine($"Максимум: {max}");
        Console.WriteLine($"Сума: {sum}");
        Console.WriteLine($"Середнє арифметичне: {average:F2}");
    }

    static int FindMin(int[] arr)
    {
        int min = arr[0];
        foreach (var num in arr)
        {
            if (num < min) min = num;
        }
        return min;
    }

    static int FindMax(int[] arr)
    {
        int max = arr[0];
        foreach (var num in arr)
        {
            if (num > max) max = num;
        }
        return max;
    }

    static int CalculateSum(int[] arr)
    {
        int sum = 0;
        foreach (var num in arr)
        {
            sum += num;
        }
        return sum;
    }

    static double CalculateAverage(int[] arr)
    {
        if (arr.Length == 0) return 0;
        double sum = 0;
        foreach (var num in arr)
        {
            sum += num;
        }
        return sum / arr.Length;
    }
}
