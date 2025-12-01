using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqExamples
{
    class Program
    {
        static void Main(string[] args)
        {
            // Aggregation Operator
            List<CashierSales> cashierSales = new List<CashierSales>
            {
                new CashierSales { CashierName = "Alice", Sales = 1500.50 },
                new CashierSales { CashierName = "Bob", Sales = 2200.75 },
                new CashierSales { CashierName = "Charlie", Sales = 1800.00 },
                new CashierSales { CashierName = "Diana", Sales = 1700.25 }
            };

            int totalCashiers = cashierSales.Count();
            double totalSales = cashierSales.Sum(c => c.Sales);
            double highestSale = cashierSales.Max(c => c.Sales);
            double lowestSale = cashierSales.Min(c => c.Sales);
            double averageSale = cashierSales.Average(c => c.Sales);

            Console.WriteLine("=== Aggregation Operator ===");
            Console.WriteLine($"Total cashiers: {totalCashiers}");
            Console.WriteLine($"Total sales: {totalSales}");
            Console.WriteLine($"Highest sale: {highestSale}");
            Console.WriteLine($"Lowest sale: {lowestSale}");
            Console.WriteLine($"Average sale: {averageSale}");
            Console.WriteLine();

            // Quantifier Operators
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "John", Age = 17 },
                new Applicant { Name = "Sara", Age = 20 },
                new Applicant { Name = "Mike", Age = 15 },
                new Applicant { Name = "Linda", Age = 18 }
            };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("=== Quantifier Operators ===");
            Console.WriteLine($"Any applicants under 18? {anyUnder18}");
            Console.WriteLine($"All applicants above 16? {allAbove16}");
            Console.WriteLine();

            // Element Operators
            List<Music> musicList = new List<Music>
            {
                new Music { Title = "Song A", DurationInSeconds = 180 },  // 3 min
                new Music { Title = "Song B", DurationInSeconds = 240 },  // 4 min
                new Music { Title = "Song C", DurationInSeconds = 300 },  // 5 min
                new Music { Title = "Song D", DurationInSeconds = 660 },  // 11 min
                new Music { Title = "Song E", DurationInSeconds = 210 }   // 3.5 min
            };

            Music firstSong = musicList.First();
            Music lastSong = musicList.Last();
            Music firstAbove4Min = musicList.First(m => m.DurationInSeconds > 240);  // > 4 min
            Music firstAbove10Min = musicList.FirstOrDefault(m => m.DurationInSeconds > 600); // > 10 min

            Console.WriteLine("=== Element Operators ===");
            Console.WriteLine($"First song: {firstSong.Title} ({firstSong.DurationInSeconds} sec)");
            Console.WriteLine($"Last song: {lastSong.Title} ({lastSong.DurationInSeconds} sec)");
            Console.WriteLine($"First song above 4 minutes: {firstAbove4Min.Title} ({firstAbove4Min.DurationInSeconds} sec)");
            if (firstAbove10Min != null)
                Console.WriteLine($"First song above 10 minutes: {firstAbove10Min.Title} ({firstAbove10Min.DurationInSeconds} sec)");
            else
                Console.WriteLine("No song found above 10 minutes.");
        }
    }
}
