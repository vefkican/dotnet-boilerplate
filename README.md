# .NET 10 Clean Architecture Boilerplate

ASP.NET Core 10 + PostgreSQL + Docker ile hazır proje şablonu.

## İçerik

- **Clean Architecture** — API / Core / Infrastructure katmanları
- **JWT Auth + Refresh Token** — Hazır kimlik doğrulama
- **Global Error Handling** — Tutarlı hata yönetimi
- **Result Pattern** — Servis katmanı için standart dönüş tipi
- **Serilog + Seq** — Yapılandırılmış loglama
- **Rate Limiting** — Brute force koruması
- **Soft Delete** — DeletedAt ile mantıksal silme
- **EF Core + PostgreSQL** — Hazır migration altyapısı
- **Docker + docker-compose** — API + DB + Seq tek komutla
- **GitHub Actions CI/CD** — Otomatik build + test

## Kullanım

### 1. Template'den repo oluştur

GitHub'da **"Use this template"** butonuna tıkla.

### 2. Proje adını değiştir
```bash
chmod +x init.sh
./init.sh MyNewApp
```

### 3. Ayarları güncelle

`src/MyNewApp.API/appsettings.json` dosyasında:
- `ConnectionStrings` — veritabanı bilgileri
- `Jwt:Secret` — güçlü bir secret key

### 4. Çalıştır
```bash
docker-compose up --build
```

### 5. Migration
```bash
dotnet ef database update \
  --project src/MyNewApp.Infrastructure \
  --startup-project src/MyNewApp.API
```

## Klasör Yapısı
```
src/
├── MyApp.API/              # Controllers, Middlewares, Extensions
├── MyApp.Core/             # Entities, DTOs, Interfaces
└── MyApp.Infrastructure/   # EF Core, Services, Repositories
tests/
└── MyApp.Tests/            # xUnit testler
```

## Endpoint'ler

| Method | URL | Açıklama |
|--------|-----|----------|
| POST | /api/auth/register | Kayıt |
| POST | /api/auth/login | Giriş |
| POST | /api/auth/refresh | Token yenile |
| POST | /api/auth/revoke | Token iptal et |

## Pagination Örneği

Yeni entity için pagination eklemek istersen:
```csharp
public async Task<List<ItemDto>> GetPagedAsync(int page, int pageSize)
{
    return await _context.Items
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(x => new ItemDto(x.Id, x.Name))
        .ToListAsync();
}
```
