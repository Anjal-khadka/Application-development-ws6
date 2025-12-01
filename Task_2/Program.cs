using System;
using Task_2;

class Program
{
    static void Main(string[] args)
    {
        // Using lambda expressions for Calculate delegate
        Calculate addOperation = (a, b) => a + b;
        Calculate subtractOperation = (a, b) => a - b;

        int sum = addOperation(10, 5);
        int diff = subtractOperation(10, 5);

        Console.WriteLine($"Add: 10 + 5 = {sum}");
        Console.WriteLine($"Subtract: 10 - 5 = {diff}");

        // Using lambda expressions for DiscountStrategy delegate
        FinalPriceService priceService = new FinalPriceService();

        double originalPrice = 1000;

        DiscountStrategy festivalDiscount = price => price * 0.80;
        DiscountStrategy seasonalDiscount = price => price * 0.90;
        DiscountStrategy noDiscount = price => price;

        double finalPriceFestival = priceService.CalculateFinalPrice(originalPrice, festivalDiscount);
        double finalPriceSeasonal = priceService.CalculateFinalPrice(originalPrice, seasonalDiscount);
        double finalPriceNone = priceService.CalculateFinalPrice(originalPrice, noDiscount);

        Console.WriteLine($"Original Price: {originalPrice}");
        Console.WriteLine($"Price after Festival Discount: {finalPriceFestival}");
        Console.WriteLine($"Price after Seasonal Discount: {finalPriceSeasonal}");
        Console.WriteLine($"Price with No Discount: {finalPriceNone}");
    }
}