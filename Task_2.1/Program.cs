
using System;

// 1. Delegate type
public delegate double DiscountStrategy(double price);

class Program
{
    // 2. Method that uses the delegate
    public static double CalculateFinalPrice(double originalPrice,
        DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }

    // 3. Discount methods
    public static double FestivalDiscount(double price)   // 20% off
        => price * 0.80;

    public static double SeasonalDiscount(double price)   // 10% off
        => price * 0.90;

    public static double NoDiscount(double price)         // 0% off
        => price;

    static void Main()
    {
        double original = 1000.0;

        // 2.2 Call CalculateFinalPrice with all methods
        Console.WriteLine("Festival: " +
                          CalculateFinalPrice(original, FestivalDiscount));
        Console.WriteLine("Seasonal: " +
                          CalculateFinalPrice(original, SeasonalDiscount));
        Console.WriteLine("No discount: " +
                          CalculateFinalPrice(original, NoDiscount));

        // 2.3 Call with a lambda (30% discount)
        Console.WriteLine("30% lambda: " +
                          CalculateFinalPrice(original, p => p * 0.70));
    }
}