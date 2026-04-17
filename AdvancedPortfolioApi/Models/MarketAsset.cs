namespace AdvancedPortfolioApi.Models
{
    public class MarketAsset
    {
        public int Id { get; set; }
        public string Symbol { get; set; }
        public string Name { get; set; }
        public string AssetType { get; set; }
        public decimal CurrentPrice { get; set; }
    }
}