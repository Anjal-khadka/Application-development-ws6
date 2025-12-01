using System;

class Program
{
    // 1. Method that processes numbers based on a condition
    static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int n in numbers)
        {
            if (condition(n))
            {
                Console.WriteLine(n);
            }
        }
    }

    static void Main()
    {
        int[] nums = { 1, 2, 3, 4, 5, 11, 12, 20 };

        Console.WriteLine("Even numbers:");
        ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("Numbers > 10:");
        ProcessNumbers(nums, n => n > 10);
    }
}