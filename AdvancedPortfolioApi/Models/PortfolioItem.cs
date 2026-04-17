using System;

namespace AdvancedPortfolioApi.Models
{
    public class PortfolioItem
    {
        public int Id { get; set; }
        public string Symbol { get; set; }
        public decimal Quantity { get; set; }
        public decimal BuyPrice { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}