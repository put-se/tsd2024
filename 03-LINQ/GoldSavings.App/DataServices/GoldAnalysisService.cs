using System;
using System.Collections.Generic;
using System.Linq;
using GoldSavings.App.Model;

namespace GoldSavings.App.Services
{
    public class GoldAnalysisService
    {
        private readonly List<GoldPrice> _goldPrices;

        public GoldAnalysisService(List<GoldPrice> goldPrices)
        {
            _goldPrices = goldPrices;
        }
        public double GetAveragePrice()
        {
            return _goldPrices.Average(p => p.Price);
        }

        public IEnumerable<GoldPrice> GetTop3Prices()
        {
            return _goldPrices.OrderByDescending(p => p.Price).Take(3);
        }

        public IEnumerable<GoldPrice> GetBottom3Prices()
        {
            return _goldPrices.OrderBy(p => p.Price).Take(3);
        }

        public bool CanProfit(DateTime buyMonth)
        {
            var pricesInMonth = _goldPrices
                .Where(p => p.Date.Year == buyMonth.Year && p.Date.Month == buyMonth.Month)
                .ToList();

            if (!pricesInMonth.Any()) return false;

            var minPrice = pricesInMonth.Min(p => p.Price);
            var targetPrice = minPrice * 1.05;

            // Ważne: Sprawdzamy daty PÓŹNIEJSZE niż data zakupu najtańszego złota
            return _goldPrices.Any(p => p.Date > buyMonth && p.Price > targetPrice);
        }

        public IEnumerable<GoldPrice> GetSecondTenRanking()
        {
            return _goldPrices
                .Where(p => p.Date.Year >= 2019 && p.Date.Year <= 2022)
                .OrderByDescending(p => p.Price).Skip(10).Take(3);
        }

        public void GetYearlyAverages()
        {
            var yearsToAnalyze = new[] { 2020, 2023, 2024 };

            var averages = _goldPrices.Where(p => yearsToAnalyze.Contains(p.Date.Year))
                .GroupBy(p => p.Date.Year).Select(g => new {  Year = g.Key, Avg = g.Average(x => x.Price) });

            foreach (var item in averages)
            {
                Console.WriteLine($"Year: {item.Year}, Average Price: {Math.Round(item.Avg, 2)}");
            }
        }
    }
}
