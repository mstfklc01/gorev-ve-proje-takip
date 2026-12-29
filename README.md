# Görev ve Proje Takip Uygulaması

C# Nesne Yönelimli Programlama dönem ödevi kapsamında geliştirilmiş konsol uygulamasıdır.

## Seçilen Konu
**Ödev 1: Görev ve Proje Takip Uygulaması**

Bir yazılım ekibinin tek bir projedeki işlerini takip etmesini sağlar. Çalışanlar eklenir, farklı türlerde iş kalemleri (`Gorev`, `HataKaydi`, `Arastirma`) oluşturulur, işler çalışanlara atanır, tamamlanır ve geciken işler raporlanır.

## Proje Sahibi
- **GitHub Kullanıcı Adı:** `mstfklc01`
- **Ad Soyad / Numara:** *(Teslim öncesinde doldurulabilir)*
- **Katkı Dağılımı:** Bireysel geliştirme — tüm sınıflar, iş kuralları, konsol menüsü ve dokümantasyon `mstfklc01` tarafından geliştirilmiştir.

## Gereksinimler
- .NET 10 SDK (veya .NET 8+)

## Çalıştırma Adımları
1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/mstfklc01/gorev-ve-proje-takip.git
   cd gorev-ve-proje-takip
   ```
2. Projeyi derleyin:
   ```bash
   dotnet build
   ```
3. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## Klasör Yapısı
```text
GorevVeProjeTakip/
├── Arayuzler/
│   └── IAranabilir.cs
├── Hatalar/
│   └── GecersizIslemException.cs
├── Modeller/
│   ├── Arastirma.cs
│   ├── Calisan.cs
│   ├── Gorev.cs
│   ├── HataKaydi.cs
│   ├── IsDurumu.cs
│   └── IsKalemi.cs
├── Servisler/
│   └── Proje.cs
├── Program.cs
├── GorevVeProjeTakip.csproj
├── README.md
└── .gitignore
```

## Sınıfların Kısa Açıklaması
- **`IAranabilir`** (`Arayuzler/IAranabilir.cs`): Arama yapılabilen nesneler için `bool Eslesir(string metin)` metodunu tanımlayan arayüz. Hem `IsKalemi` hem `Calisan` tarafından uygulanır.
- **`GecersizIslemException`** (`Hatalar/GecersizIslemException.cs`): İş kurallarına aykırı işlemlerde fırlatılan özel exception sınıfı.
- **`IsDurumu`** (`Modeller/IsDurumu.cs`): İş kaleminin durumunu belirten enum (`Yapilacak`, `DevamEdiyor`, `Tamamlandi`).
- **`IsKalemi`** (`Modeller/IsKalemi.cs`): Tüm iş türlerinin türediği soyut (`abstract`) temel sınıf. `static` sayaçla otomatik `Id`, boş başlık kontrolü, isteğe bağlı `OlusturmaTarihi`, `abstract TeslimSuresiGun()`, `SonTarih`, `GeciktiMi()`, `Eslesir()` ve `ToString()` içerir.
- **`Gorev`** (`Modeller/Gorev.cs`): `IsKalemi` alt sınıfı. `Oncelik` (1: düşük, 2: orta, 3: yüksek) alanı içerir. Teslim süresi: yüksek 3, orta 7, düşük 14 gün.
- **`HataKaydi`** (`Modeller/HataKaydi.cs`): `IsKalemi` alt sınıfı. `KritikMi` alanı içerir. Teslim süresi: kritikse 1, değilse 3 gün.
- **`Arastirma`** (`Modeller/Arastirma.cs`): `IsKalemi` alt sınıfı. `Konu` alanı içerir ve aramayı konu alanı üzerinde de yapar. Teslim süresi: 14 gün.
- **`Calisan`** (`Modeller/Calisan.cs`): `IAranabilir` uygulayan çalışan sınıfı. `static` sayaçla otomatik `Id`, boş `AdSoyad`/`Unvan` kontrolü, dışarıya salt okunur `AtananIsler` (`IReadOnlyList<IsKalemi>`) ve `TamamlanmamisIsSayisi()` içerir.
- **`Proje`** (`Servisler/Proje.cs`): Yönetici sınıf. Çalışan ve iş kalemi ekleme, arama (`Ara`), atama (`Ata`), tamamlama (`Tamamla`) ve geciken işleri listeleme (`GecikenleriGetir`) metotlarını ve tüm iş kurallarını barındırır.
- **`Program`** (`Program.cs`): Yalnızca konsol menüsünü, kullanıcı girişlerini, hata yakalamayı (`try-catch`) ve açılışta yüklenen örnek verileri içerir.

## Uygulanan İş Kuralları
- Tüm alanlar `private` tanımlanmış, dışarıya yalnızca property ile açılmıştır.
- `Id` değerleri `static` sayaç ile otomatik ve benzersiz verilir.
- Başlık, çalışan adı, unvan, proje adı ve araştırma konusu boş bırakılamaz.
- Atama yapıldığında iş durumu `DevamEdiyor`, tamamlandığında `Tamamlandi` olur.
- Tamamlanmış bir iş yeniden atanamaz; atanmamış bir iş tamamlanamaz.
- Bir çalışanın aynı anda en fazla **5** tamamlanmamış işi olabilir.
- Olmayan bir `Id` veya geçersiz sayısal giriş yapıldığında program çökmez, `GecersizIslemException` yakalanarak anlamlı hata mesajı gösterilir.

## Konsol Menüsü
1. Çalışan ekle
2. İş kalemi ekle (Görev / Hata Kaydı / Araştırma)
3. Tümünü listele
4. Ara (ada veya başlığa göre)
5. İş ata
6. İş tamamla
7. Rapor (Geciken işler)
0. Çıkış

## Geliştirme Planı
- [x] Gün 1: Proje iskeleti, `.gitignore`, `IAranabilir`, `GecersizIslemException`, `IsDurumu`, ilk `README.md`
- [x] Gün 2: `Calisan` ve soyut `IsKalemi` sınıfları
- [x] Gün 3: `Gorev`, `HataKaydi` ve `Arastirma` alt sınıfları
- [x] Gün 4: `Proje` yönetici sınıfı ve iş kuralları
- [x] Gün 5: Konsol menüsü (`Program.cs`), hata yakalama ve örnek veriler
- [x] Gün 6: Son testler ve detaylı `README.md` dokümantasyonu
