using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.IO;
using GoldSavings.App.Model;

namespace GoldSavings.App.Services
{
    public class GoldAnalysisService
    {
        private readonly List<GoldPrice> _goldPrices;

        public GoldAnalysisService(List<GoldPrice> goldPrices)
        {
            _goldPrices = goldPrices;
            Console.WriteLine($"GoldAnalysisService initialized with {_goldPrices.Count} records.");
        }

        public double GetAveragePrice()
        {
            if (!_goldPrices.Any()) {
                Console.WriteLine("Warning: No gold prices available to calculate average.");
                return 0;
            }
            return _goldPrices.Average(p => p.Price);
        }

        public (List<GoldPrice> topThreeHighest, List<GoldPrice> topThreeLowest) GetThreeHigestAndLowestGoldPrices()
        {
            var prices2024 = _goldPrices.Where(p => p.Date.Year == 2024).ToList();

            var topThreeHighest = prices2024
                .OrderByDescending(p => p.Price)
                .Take(3)
                .ToList();

            var topThreeLowest = prices2024
                .OrderBy(p => p.Price)
                .Take(3)
                .ToList();

            return (topThreeHighest, topThreeLowest);
        }

        public List<DateTime> GetProfitabilitySinceJanuary2020()
        {
            var january2020Prices = _goldPrices
                .Where(g => g.Date.Year == 2020 && g.Date.Month == 1)
                .Select(g => g.Price)
                .ToList();

            if (!january2020Prices.Any())
            {
                Console.WriteLine("Warning: No data for January 2020. Skipping profitability analysis.");
                return new List<DateTime>();
            }

            var minPriceJan2020 = january2020Prices.Min();
            var threshold = minPriceJan2020 * 1.05;

            return _goldPrices
                .Where(g => g.Price >= threshold && g.Date.Year >= 2020)
                .Select(g => g.Date)
                .ToList();
        }

        public List<DateTime> GetSecondTenPriceRankingDates()
        {
            var filteredPrices = _goldPrices
                .Where(g => g.Date.Year >= 2019 && g.Date.Year <= 2022)
                .OrderByDescending(g => g.Price)
                .ToList();

            Console.WriteLine($"Gold prices found in range 2019-2022: {filteredPrices.Count}");

            if (filteredPrices.Count < 13)
            {
                Console.WriteLine("Not enough records to extract the second ten of the ranking.");
                return new List<DateTime>();
            }

            return filteredPrices.Skip(10).Take(3).Select(g => g.Date).ToList();
        }

        public Dictionary<int, double> GetAverageGoldPrices(params int[] years)
        {
            var filteredPrices = _goldPrices.Where(g => years.Contains(g.Date.Year)).ToList();

            if (!filteredPrices.Any())
            {
                Console.WriteLine("Warning: No gold price data available for the requested years.");
                return new Dictionary<int, double>();
            }

            return filteredPrices
                .GroupBy(g => g.Date.Year)
                .ToDictionary(g => g.Key, g => g.Average(p => p.Price));
        }

        public (DateTime BuyDate, double BuyPrice, DateTime SellDate, double SellPrice, double Profit, double ROI) GetBestTimeToBuyAndSellGold(int? startYear = null, int? endYear = null)
        {
            var pricesToAnalyze = _goldPrices;
            if (startYear.HasValue || endYear.HasValue)
            {
                pricesToAnalyze = _goldPrices
                    .Where(p => (!startYear.HasValue || p.Date.Year >= startYear.Value) &&
                            (!endYear.HasValue || p.Date.Year <= endYear.Value))
                    .ToList();
            }

            if (!pricesToAnalyze.Any())
            {
                Console.WriteLine("Error: No gold prices available for investment analysis.");
                return (DateTime.MinValue, 0, DateTime.MinValue, 0, 0, 0);
            }

            var bestBuy = pricesToAnalyze.OrderBy(p => p.Price).FirstOrDefault();
            var bestSell = pricesToAnalyze.Where(p => p.Date > bestBuy.Date)
                                        .OrderByDescending(p => p.Price)
                                        .FirstOrDefault();

            if (bestBuy == null || bestSell == null || bestBuy.Date >= bestSell.Date)
            {
                Console.WriteLine("Error: Could not determine valid buy/sell dates.");
                return (DateTime.MinValue, 0, DateTime.MinValue, 0, 0, 0);
            }

            double profit = bestSell.Price - bestBuy.Price;
            double returnOnInvestment = (profit / bestBuy.Price) * 100;

            return (bestBuy.Date, bestBuy.Price, bestSell.Date, bestSell.Price, profit, returnOnInvestment);
        }

        // list of prices to a file in XML format
        public void SavePricesToXml(string filePath)
        {
            try
            {
                var xml = new XDocument(
                    new XElement("GoldPrices",
                        _goldPrices.Select(p =>
                            new XElement("GoldPrice",
                                new XElement("Date", p.Date.ToString("yyyy-MM-dd")),
                                new XElement("Price", p.Price)
                            )
                        )
                    )
                );

                xml.Save(filePath);
                Console.WriteLine($"Gold prices successfully saved to {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving gold prices to XML: {ex.Message}");
            }
        }

        // read the contents of the XML file from the previous set using one instruction
        public List<GoldPrice> LoadPricesFromXml(string filePath) => 
            File.Exists(filePath) ? 
                XDocument.Load(filePath)
                    .Descendants("GoldPrice")
                    .Select(p => new GoldPrice { 
                        Date = DateTime.Parse(p.Element("Date")?.Value ?? "0001-01-01"), 
                        Price = double.TryParse(p.Element("Price")?.Value, out double price) ? price : 0 
                    })
                    .ToList() 
                : new List<GoldPrice>();


        }
}
