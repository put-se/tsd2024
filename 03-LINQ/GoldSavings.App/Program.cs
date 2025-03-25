﻿using GoldSavings.App.Model;
using GoldSavings.App.Client;
using GoldSavings.App.Services;
namespace GoldSavings.App;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, Gold Investor!");

        /*/ Step 1: Get gold prices
        GoldDataService dataService = new GoldDataService();
        DateTime startDate = new DateTime(2024,01,01);
        DateTime endDate = new DateTime(2024,12,31);
        List<GoldPrice> goldPrices = dataService.GetGoldPrices(startDate, endDate).GetAwaiter().GetResult();

        // additional historical data (2019-2023)
        List<GoldPrice> historicalPrices = dataService.GetGoldPrices(new DateTime(2019, 01, 01), new DateTime(2023, 12, 31))
                                                      .GetAwaiter().GetResult();
        */
        GoldDataService dataService = new GoldDataService();
        List<GoldPrice> allPrices = new List<GoldPrice>();

        for (int year = 2019; year <= 2024; year++)
        {
            List<GoldPrice> yearlyPrices = dataService.GetGoldPrices(
                new DateTime(year, 01, 01), 
                new DateTime(year, 12, 31)
            ).GetAwaiter().GetResult();

            Console.WriteLine($"Retrieved {yearlyPrices.Count} records for {year}.");
            allPrices.AddRange(yearlyPrices);
        }

        if (!allPrices.Any()) {
            Console.WriteLine("No data found. Exiting.");
            return;
        }

        Console.WriteLine($"Total records retrieved: {allPrices.Count}. Ready for analysis.\n");

        /*/ Combine all data for analysis
        List<GoldPrice> allPrices = goldPrices.Concat(historicalPrices).ToList();

        if (goldPrices.Count == 0){
            Console.WriteLine("No data found. Exiting.");
            return;
        }
        Console.WriteLine($"Retrieved {goldPrices.Count} records for 2024.");
        Console.WriteLine($"Retrieved {historicalPrices.Count} historical records (2019-2023). Ready for analysis.\n");
        
        // variables for analysis results
        Dictionary<int, double> avgPrices;
        List<DateTime> profitableDays;
        List<DateTime> secondTenDates;
        (DateTime BuyDate, double BuyPrice, DateTime SellDate, double SellPrice, double Profit, double ROI) bestTrade = (DateTime.MinValue, 0, DateTime.MinValue, 0, 0, 0); // Default initialization
        */

        // Step 2: Perform analysis
        GoldAnalysisService analysisService = new GoldAnalysisService(allPrices);
        var avgPrice = analysisService.GetAveragePrice();
        var (topThreeHighest, topThreeLowest) = analysisService.GetThreeHigestAndLowestGoldPrices();

        var profitableDays = analysisService.GetProfitabilitySinceJanuary2020();
        var secondTenDates = analysisService.GetSecondTenPriceRankingDates();
        var bestTrade = analysisService.GetBestTimeToBuyAndSellGold(2020, 2024);
        var avgPrices = analysisService.GetAverageGoldPrices(allPrices.Select(g => g.Date.Year).Distinct().ToArray());


        // Step 3: Print results
        GoldResultPrinter.PrintSingleValue(Math.Round(avgPrice, 2), "Average Gold Price Last Half Year");
        Console.WriteLine("\nGold Analyis Queries with LINQ Completed.\n");

        Console.WriteLine($"Top 3 highest gold prices (in 2024): {string.Join(", ", topThreeHighest.Select(p => p.Price))}");
        Console.WriteLine($"Top 3 lowest gold prices (in 2024): {string.Join(", ", topThreeLowest.Select(p => p.Price))}\n");

        bool earnedMoreThan5Percent = profitableDays.Any();
        Console.WriteLine($"If one had bought gold in January 2020, is it possible that they would have earned more than 5%?: {(earnedMoreThan5Percent ? "Yes" : "No")}");
        if (earnedMoreThan5Percent) {
            Console.WriteLine($"If so, on these days: {string.Join(", ", profitableDays.Select(d => d.ToString("yyyy-MM-dd")))}");
        }
        Console.WriteLine();

        Console.WriteLine("The 3 dates of 2019-2022 that open the second ten of the prices ranking are:");
        Console.WriteLine(secondTenDates.Any() ? string.Join(", ", secondTenDates.Select(d => d.ToString("yyyy-MM-dd"))) : "No data available.");
        Console.WriteLine();

        // Fix: Ensure gold price averages are printed for specified years
        foreach (var year in new[] { 2020, 2023, 2024 })
        {
            if (avgPrices.ContainsKey(year))
            {
                Console.WriteLine($"Averages of gold prices in {year}: {Math.Round(avgPrices[year], 2)}");
            }
            else
            {
                Console.WriteLine($"Averages of gold prices in {year}: No data available.");
            }
        }
        Console.WriteLine();

        Console.WriteLine("Best investment opportunity:");
        Console.WriteLine($"  Buy on: {bestTrade.BuyDate:yyyy-MM-dd} at {bestTrade.BuyPrice}");
        Console.WriteLine($"  Sell on: {bestTrade.SellDate:yyyy-MM-dd} at {bestTrade.SellPrice}");
        Console.WriteLine($"  Profit: {Math.Round(bestTrade.Profit, 2)}");
        Console.WriteLine($"  ROI: {Math.Round(bestTrade.ROI, 2)}%\n");


        // gold prices to an XML file
        string xmlFilePath = "GoldPrices.xml";
        List<GoldPrice> loadedPrices = analysisService.LoadPricesFromXml(xmlFilePath);
        Console.WriteLine($"Loaded {loadedPrices.Count} records from XML.");

    }
}
