using Microsoft.EntityFrameworkCore;
using AdvancedPortfolioApi.Data;
using AdvancedPortfolioApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Temel API ve Test (Swagger) Ayarlarý
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Güvenlik Ýzni (CORS): Arayüzün API'den veri çekebilmesi için kýsýtlamalarý kaldýrýyoruz
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// 3. Veritabaný Baðlantýsý: SQLite kullanýyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=advanced_portfolio.db"));

// 4. Arka Plan Görevi: Canlý borsa fiyatlarýný deðiþtiren motorumuzu sisteme tanýtýyoruz
builder.Services.AddHostedService<LivePriceEngine>();

var app = builder.Build();

// 5. Veritabanýný Otomatik Oluþturma ve Hazýr Verileri (FB Token dahil) Basma
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Eðer veritabanýný tamamen sýfýrlamak istersen aþaðýdaki yorum satýrýný kaldýrabilirsin:
    // db.Database.EnsureDeleted(); 
    db.Database.EnsureCreated();
}

// 6. URL Yönlendirmesi (Kritik Adým): Kullanýcý sadece port adresine girdiðinde otomatik index.html'e gitsin
app.MapGet("/", context => {
    context.Response.Redirect("/index.html");
    return Task.CompletedTask;
});

// 7. Statik Dosya Desteði: "wwwroot" klasörünün içindeki HTML ve CSS dosyalarýný dýþarýya sunmamýzý saðlar
app.UseStaticFiles();

// Swagger'ý geliþtirme ortamýnda aktif býrakýyoruz (Eðer manuel test etmek istersen /swagger yazarak ulaþabilirsin)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Ayarlarý sýrasýyla uyguluyoruz
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Uygulamayý baþlat
app.Run();