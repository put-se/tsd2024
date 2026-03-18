using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GoldSavings.App.Client;
using GoldSavings.App.Model;

namespace GoldSavings.App.Services
{
    public class GoldDataService
    {
        private readonly GoldClient _goldClient;

        public GoldDataService()
        {
            _goldClient = new GoldClient();
        }

        public async Task<List<GoldPrice>> GetGoldPrices(DateTime startDate, DateTime endDate)
        {
            var prices = await _goldClient.GetGoldPrices(startDate, endDate);
            return prices ?? new List<GoldPrice>();  // Prevent null values
        }
        public async Task<List<GoldPrice>> GetAllRequiredData(DateTime startDate)
        {
            var allPrices = new List<GoldPrice>();
            int startYear = startDate.Year;
            int endYear = DateTime.Now.Year;

            for (int year = startYear; year <= endYear; year++)
            {
                DateTime fetchStart = new DateTime(year, 1, 1);
                DateTime fetchEnd = new DateTime(year, 12, 31);

                if (fetchEnd > DateTime.Now) fetchEnd = DateTime.Now;

                var yearlyPrices = await GetGoldPrices(fetchStart, fetchEnd);
                
                allPrices.AddRange(yearlyPrices);
            }

            return allPrices.OrderBy(p => p.Date).ToList();
        }
    }
}
