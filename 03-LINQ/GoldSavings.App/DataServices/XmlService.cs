using System;
using System.Collections.Generic;
using System.Linq;
using GoldSavings.App.Model;
using System.Xml.Serialization;
using System.Xml.Linq;

namespace GoldSavings.App.Services
{
    public class XmService
    {
        public void SaveToXml(List<GoldPrice> prices, string filePath)
        {
        var xml = new XDocument(
            new XElement("GoldPrices",
                prices.Select(p => new XElement("PriceEntry",
                    new XAttribute("Date", p.Date.ToString("yyyy-MM-dd")),
                    new XElement("Value", p.Price)
                ))
            )
        );
        xml.Save(filePath);
        }

        public List<GoldPrice> LoadFromXml(string filePath)
        {
            return XDocument.Load(filePath)
                .Descendants("PriceEntry")
                .Select(x => new GoldPrice { 
                    Date = DateTime.Parse(x.Attribute("Date").Value), 
                    Price = double.Parse(x.Element("Value").Value) 
                })
                .ToList();
        }
    }
}