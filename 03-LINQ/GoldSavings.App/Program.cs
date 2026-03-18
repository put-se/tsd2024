using GoldSavings.App.Model;
using GoldSavings.App.Client;
using GoldSavings.App.Services;
using System.Runtime.Serialization;
namespace GoldSavings.App;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, Gold Investor!");

        // Step 1: Get gold prices
        GoldDataService dataService = new GoldDataService();
        DateTime startDate = new DateTime(2019,01,01);
        List<GoldPrice> goldPrices = dataService.GetAllRequiredData(startDate).GetAwaiter().GetResult();

        if (goldPrices.Count == 0)
        {
            Console.WriteLine("No data found. Exiting.");
            return;
        }

        Console.WriteLine($"Retrieved {goldPrices.Count} records. Ready for analysis.");

        // Step 2: Perform analysis
        GoldAnalysisService analysisService = new GoldAnalysisService(goldPrices);

        var avgPrice = analysisService.GetAveragePrice();
        var top3 = analysisService.GetTop3Prices();
        var bottom3 = analysisService.GetBottom3Prices();

        DateTime jan2020 = new DateTime(2020, 01, 01);
        bool profit = analysisService.CanProfit(jan2020);
        var secondTen = analysisService.GetSecondTenRanking();


        //Step 3: Print results
        GoldResultPrinter.PrintSingleValue(Math.Round(avgPrice, 2), "Average Gold Price Last Half Year");
        GoldResultPrinter.PrintPrices(top3.ToList(), "Top 3 Prices");
        GoldResultPrinter.PrintPrices(bottom3.ToList(), "Bottom 3 Prices");
        Console.WriteLine($"\nZakupienie w {jan2020.Year} {jan2020.Month} { (profit ? "zwróci zysk" : "nie zwróci zysku")}");
        Console.WriteLine("\nYearly Averages");
        analysisService.GetYearlyAverages();

        Console.WriteLine("\nSecond Ten (2019-2022)");
        GoldResultPrinter.PrintPrices(secondTen.ToList(), "Ranking positions 11-13");

        Console.WriteLine("\nGold Analyis Queries with LINQ Completed.");

        //Step 4: Save results
        XmService xmlService = new XmService();
        string filePath = "Data/top3_prices.xml";
        xmlService.SaveToXml(top3.ToList(), filePath);
        var readData = xmlService.LoadFromXml(filePath);
        GoldResultPrinter.PrintPrices(readData, "Read from file");
    }
}
