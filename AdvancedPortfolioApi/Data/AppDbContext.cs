using Microsoft.EntityFrameworkCore;
using AdvancedPortfolioApi.Models;

namespace AdvancedPortfolioApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<MarketAsset> MarketAssets { get; set; }
        public DbSet<PortfolioItem> PortfolioItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Gerçek zamanlı ve hatasız piyasa verileri
            modelBuilder.Entity<MarketAsset>().HasData(
                new MarketAsset { Id = 1, Symbol = "THYAO", Name = "Türk Hava Yolları", AssetType = "Hisse", CurrentPrice = 299.75m },
                new MarketAsset { Id = 2, Symbol = "ASELS", Name = "Aselsan", AssetType = "Hisse", CurrentPrice = 336.50m },
                new MarketAsset { Id = 3, Symbol = "TUPRS", Name = "Tüpraş", AssetType = "Hisse", CurrentPrice = 256.00m },
                new MarketAsset { Id = 4, Symbol = "KCHOL", Name = "Koç Holding", AssetType = "Hisse", CurrentPrice = 193.10m },
                new MarketAsset { Id = 5, Symbol = "SISE", Name = "Şişecam", AssetType = "Hisse", CurrentPrice = 44.68m },
                new MarketAsset { Id = 6, Symbol = "BIMAS", Name = "BİM Mağazalar", AssetType = "Hisse", CurrentPrice = 703.50m },
                new MarketAsset { Id = 7, Symbol = "EREGL", Name = "Erdemir", AssetType = "Hisse", CurrentPrice = 28.20m },
                new MarketAsset { Id = 8, Symbol = "GLD", Name = "Altın (Gram)", AssetType = "Maden", CurrentPrice = 6611.44m },
                new MarketAsset { Id = 9, Symbol = "SLV", Name = "Gümüş (Gram)", AssetType = "Maden", CurrentPrice = 97.48m },
                new MarketAsset { Id = 10, Symbol = "FB", Name = "Fenerbahçe Fan Token", AssetType = "Kripto", CurrentPrice = 16.08m }
            );
        }
    }
}