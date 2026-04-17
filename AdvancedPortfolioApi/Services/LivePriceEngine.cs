using AdvancedPortfolioApi.Data;
using Microsoft.EntityFrameworkCore;

namespace AdvancedPortfolioApi.Services
{
    public class LivePriceEngine : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public LivePriceEngine(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        

protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var assets = await db.MarketAssets.ToListAsync(stoppingToken);
                    var random = new Random();

                    // Mevcut zamanı al
                    var now = DateTime.Now;
                    bool isWeekday = now.DayOfWeek != DayOfWeek.Saturday && now.DayOfWeek != DayOfWeek.Sunday;
                    bool isMarketHours = now.Hour >= 10 && now.Hour < 18;

                    foreach (var asset in assets)
                    {
                        bool shouldUpdate = false;

                        // Hisse senetleri sadece borsa saatlerinde değişir
                        if (asset.AssetType == "Hisse")
                        {
                            if (isWeekday && isMarketHours) shouldUpdate = true;
                        }
                        else // Altın, Gümüş ve FB Token 7/24 değişir
                        {
                            shouldUpdate = true;
                        }

                        if (shouldUpdate)
                        {
                            decimal change = (decimal)(random.NextDouble() * 0.01 - 0.005); // %0.5 dalgalanma
                            asset.CurrentPrice += asset.CurrentPrice * change;
                            asset.CurrentPrice = Math.Round(asset.CurrentPrice, 2);
                        }
                    }
                    await db.SaveChangesAsync(stoppingToken);
                }
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}