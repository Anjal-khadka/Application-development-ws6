namespace Task_2
{
    public delegate int Calculate(int a, int b);
    public delegate double DiscountStrategy(double price);

    public class FinalPriceService
    {
        public double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);
    }

    public class Delegate
    {
        public int Add(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;

        public double FestivalDiscount(double price) => price * 0.80;
        public double SeasonalDiscount(double price) => price * 0.90;
        public double NoDiscount(double price) => price;
    }
}