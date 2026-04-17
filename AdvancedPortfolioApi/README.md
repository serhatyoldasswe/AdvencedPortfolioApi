# AdvancedPortfolioApi

.NET 8 ile geliştirilmiş, **SQLite + EF Core** kullanan bir portföy/izleme listesi API’si. Uygulama, örnek piyasa verilerini veritabanına seed eder ve arka planda fiyatları belirli kurallara göre periyodik günceller. Ayrıca `wwwroot/index.html` üzerinden basit bir web arayüzü servis eder.

## Özellikler

- **.NET 8 Web API** (`Microsoft.NET.Sdk.Web`)
- **EF Core (SQLite)** ile kalıcı veri (`advanced_portfolio.db`)
- **Seed data**: `MarketAssets` tablosuna örnek enstrümanlar otomatik eklenir
- **Canlı fiyat motoru**: `LivePriceEngine` arka planda fiyatları günceller
  - Hisse: hafta içi 10:00–18:00 arası değişir
  - Altın/Gümüş/Kripto: 7/24 değişir
- **Swagger**: Development ortamında `/swagger`
- **CORS**: `AllowAll` (her origin/method/header)
- **Statik UI**: kök route `/` → `/index.html`

## Gereksinimler

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

## Kurulum ve Çalıştırma

Çözüm kökünden (`.sln` dosyasının yanından):

```bash
dotnet restore
dotnet run --project AdvancedPortfolioApi
```

Alternatif olarak doğrudan proje klasöründe (`AdvancedPortfolioApi` içinde `AdvancedPortfolioApi.csproj` olan dizin):

```bash
cd AdvancedPortfolioApi
dotnet restore
dotnet run
```

Uygulama ilk çalıştırmada:

- `advanced_portfolio.db` dosyasını oluşturur (yoksa),
- EF Core ile şemayı kurar,
- `MarketAssets` için seed verileri ekler.

### Port / URL

`Properties/launchSettings.json` içindeki **http** profili için varsayılan adresler:

- HTTP: `http://localhost:5075`
- **https** profili seçilirse ayrıca: `https://localhost:7184` (geliştirme sertifikası gerekir)

İsterseniz URL’yi sabitlemek için:

```bash
dotnet run --project AdvancedPortfolioApi --urls http://localhost:5075
```

**Swagger** (Development): tarayıcıda `http://localhost:5075/swagger`

## Web Arayüzü

Tarayıcıdan doğrudan:

- `/` adresine gidince otomatik olarak `wwwroot/index.html` açılır.

UI, API’yi şu base path ile çağırır:

- `/api/Investment`

## API Endpoint’leri

Base route:

- `/api/Investment`

### Market (izleme listesi)

- `GET /api/Investment/market`
  - `MarketAsset[]` döner.

### Portfolio

- `GET /api/Investment/portfolio`
  - `PortfolioItem[]` döner.

- `POST /api/Investment/buy`
  - Body: `PortfolioItem` (UI `symbol`, `quantity`, `buyPrice` gönderir; `transactionDate` sunucuda atanır)
  - Başarılı olursa `200 OK` ve `{ "message": "Satın alma işlemi başarılı!" }` benzeri bir gövde döner.

- `DELETE /api/Investment/sell/{id}`
  - Portföy kalemini siler; bulunamazsa `404 Not Found`.

### (Mock) Yapay zeka analizi

- `GET /api/Investment/ai-analysis/{symbol}`
  - Örnek (rastgele) bir analiz metni döner; gövde: `{ "symbol", "analysis" }`.

## Örnek İstekler

Aşağıdaki örneklerde taban adres olarak `http://localhost:5075` kullanılmıştır.

### Market

```bash
curl http://localhost:5075/api/Investment/market
```

### Portföyü listele

```bash
curl http://localhost:5075/api/Investment/portfolio
```

### Yapay zeka analizi (mock)

```bash
curl http://localhost:5075/api/Investment/ai-analysis/THYAO
```

### Alım yap

**cmd.exe** (satır devamı için `^`):

```bash
curl -X POST http://localhost:5075/api/Investment/buy ^
  -H "Content-Type: application/json" ^
  -d "{\"symbol\":\"THYAO\",\"quantity\":10,\"buyPrice\":299.75}"
```

**PowerShell** (`curl` genelde `Invoke-WebRequest` alias’ıdır; JSON için `Invoke-RestMethod` kullanmak güvenlidir):

```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5075/api/Investment/buy" `
  -ContentType "application/json" `
  -Body '{"symbol":"THYAO","quantity":10,"buyPrice":299.75}'
```

**bash** (Linux/macOS, satır devamı `\`):

```bash
curl -X POST http://localhost:5075/api/Investment/buy \
  -H "Content-Type: application/json" \
  -d '{"symbol":"THYAO","quantity":10,"buyPrice":299.75}'
```

### Satış yap (id ile)

```bash
curl -X DELETE http://localhost:5075/api/Investment/sell/1
```

## Veritabanı notları

- Veritabanı dosyası çalışma dizininde oluşturulur: `advanced_portfolio.db` (genelde proje çıktısıyla aynı klasör).
- Tam sıfırlama gerekirse `Program.cs` içindeki `// db.Database.EnsureDeleted();` satırının yorumunu kaldırıp uygulamayı bir kez çalıştırabilirsiniz; ardından bu satırı tekrar yorumlamanız önerilir.

## Proje yapısı (kısa)

- `Program.cs`: servis kayıtları, CORS, EF Core SQLite, Swagger, statik dosyalar, route yönlendirmesi
- `Data/AppDbContext.cs`: DbContext + seed data
- `Services/LivePriceEngine.cs`: fiyat güncelleme arka plan servisi
- `Controllers/InvestmentController.cs`: API endpoint’leri
- `Models/`: `MarketAsset`, `PortfolioItem` vb.
- `wwwroot/index.html`: basit trading terminal UI
