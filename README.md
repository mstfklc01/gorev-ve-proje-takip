# Görev ve Proje Takip Uygulaması

C# Nesne Yönelimli Programlama dönem ödevi kapsamında geliştirilen konsol uygulamasıdır.

## Seçilen Konu
**Ödev 1: Görev ve Proje Takip Uygulaması**

## Geliştirici
- GitHub: `mstfklc01`

## Gereksinimler
- .NET 10 SDK (veya .NET 8+)

## Klasör Yapısı
- `Arayuzler/` - `IAranabilir` arayüzü
- `Hatalar/` - `GecersizIslemException` özel hata sınıfı
- `Modeller/` - `IsDurumu` enum'u, `Calisan`, soyut `IsKalemi` ve alt sınıflar (`Gorev`, `HataKaydi`, `Arastirma`)
- `Servisler/` - `Proje` yönetici sınıfı ve iş kuralları
- `Program.cs` - Konsol menüsü, hata yakalama ve örnek veriler

## Çalıştırma
```bash
dotnet run
```

## Geliştirme Planı
- [x] Gün 1: Proje iskeleti, `.gitignore`, `IAranabilir`, `GecersizIslemException`, `IsDurumu`, ilk `README.md`
- [x] Gün 2: `Calisan` ve soyut `IsKalemi` sınıfları
- [x] Gün 3: `Gorev`, `HataKaydi` ve `Arastirma` alt sınıfları
- [x] Gün 4: `Proje` yönetici sınıfı ve iş kuralları
- [x] Gün 5: Konsol menüsü (`Program.cs`), hata yakalama ve örnek veriler
- [ ] Gün 6: Son testler ve detaylı `README.md` dokümantasyonu
