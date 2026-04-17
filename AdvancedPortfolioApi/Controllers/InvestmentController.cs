using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdvancedPortfolioApi.Data;
using AdvancedPortfolioApi.Models;

namespace AdvancedPortfolioApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvestmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvestmentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("market")]
        public async Task<ActionResult<IEnumerable<MarketAsset>>> GetMarket()
            => await _context.MarketAssets.ToListAsync();

        [HttpGet("portfolio")]
        public async Task<ActionResult<IEnumerable<PortfolioItem>>> GetPortfolio()
            => await _context.PortfolioItems.ToListAsync();

        [HttpPost("buy")]
        public async Task<ActionResult> BuyAsset([FromBody] PortfolioItem item)
        {
            item.TransactionDate = DateTime.UtcNow;
            _context.PortfolioItems.Add(item);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Satın alma işlemi başarılı!" });
        }

        [HttpDelete("sell/{id}")]
        public async Task<ActionResult> SellAsset(int id)
        {
            var item = await _context.PortfolioItems.FindAsync(id);
            if (item == null) return NotFound();

            _context.PortfolioItems.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Varlık satıldı." });
        }

        [HttpGet("ai-analysis/{symbol}")]
        public IActionResult GetAiAnalysis(string symbol)
        {
            var random = new Random();
            string[] trends = { "Yükseliş trendinde, alım fırsatı olabilir.", "Destek seviyesine yakın, dikkatli izlenmeli.", "Aşırı alım bölgesinde, düzeltme gelebilir." };
            string selectedTrend = trends[random.Next(trends.Length)];

            string mockAnalysis = $"Yapay Zeka Analizi ({symbol}): Mevcut piyasa hacmi ve hareketli ortalamalar dikkate alındığında; {selectedTrend}";
            return Ok(new { symbol = symbol, analysis = mockAnalysis });
        }
    }
}