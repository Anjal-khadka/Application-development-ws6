using System;
using Task_1;

namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Option 1: Hard-coded values
            Rectangle rect1 = new Rectangle();
            rect1.Length = 5.0;
            rect1.Breadth = 3.0;

            Console.WriteLine("Rectangle 1:");
            Console.WriteLine(rect1.ShowDetails());
            Console.WriteLine($"Area: {rect1.GetArea()}");
            Console.WriteLine($"Perimeter: {rect1.GetPerimeter()}");
            Console.WriteLine();

            // Option 2: Read from user
            Rectangle rect2 = new Rectangle();

            Console.Write("Enter length: ");
            rect2.Length = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter breadth: ");
            rect2.Breadth = double.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine();
            Console.WriteLine("Rectangle 2:");
            Console.WriteLine(rect2.ShowDetails());
            Console.WriteLine($"Area: {rect2.GetArea()}");
            Console.WriteLine($"Perimeter: {rect2.GetPerimeter()}");

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}