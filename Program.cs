using System.Text;
using GorevVeProjeTakip.Arayuzler;
using GorevVeProjeTakip.Hatalar;
using GorevVeProjeTakip.Modeller;
using GorevVeProjeTakip.Servisler;

namespace GorevVeProjeTakip;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Proje proje = new("E-Ticaret Platformu");
        OrnekVerileriYukle(proje);

        bool devam = true;
        while (devam)
        {
            MenuyuYazdir(proje.Ad);
            string secim = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine();

            try
            {
                switch (secim)
                {
                    case "1":
                        CalisanEkleEkrani(proje);
                        break;
                    case "2":
                        IsKalemiEkleEkrani(proje);
                        break;
                    case "3":
                        TumunuListeleEkrani(proje);
                        break;
                    case "4":
                        AramaEkrani(proje);
                        break;
                    case "5":
                        IsAtaEkrani(proje);
                        break;
                    case "6":
                        IsTamamlaEkrani(proje);
                        break;
                    case "7":
                        GecikenlerRaporuEkrani(proje);
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Çıkış yapılıyor. İyi günler!");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim. Lütfen 0 ile 7 arasında bir sayı girin.");
                        break;
                }
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine($"[HATA] {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BEKLENMEYEN HATA] {ex.Message}");
            }
        }
    }

    private static void MenuyuYazdir(string projeAdi)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {projeAdi} - Görev ve Proje Takip ===");
        Console.WriteLine("1. Çalışan ekle");
        Console.WriteLine("2. İş kalemi ekle (Görev / Hata Kaydı / Araştırma)");
        Console.WriteLine("3. Tümünü listele");
        Console.WriteLine("4. Ara (ada veya başlığa göre)");
        Console.WriteLine("5. İş ata");
        Console.WriteLine("6. İş tamamla");
        Console.WriteLine("7. Rapor (Geciken işler)");
        Console.WriteLine("0. Çıkış");
        Console.Write("Seçiminiz: ");
    }

    private static void CalisanEkleEkrani(Proje proje)
    {
        Console.Write("Ad Soyad: ");
        string adSoyad = Console.ReadLine() ?? string.Empty;

        Console.Write("Unvan: ");
        string unvan = Console.ReadLine() ?? string.Empty;

        Calisan calisan = new(adSoyad, unvan);
        proje.CalisanEkle(calisan);

        Console.WriteLine($"Çalışan eklendi: {calisan}");
    }

    private static void IsKalemiEkleEkrani(Proje proje)
    {
        Console.WriteLine("İş kalemi türü seçin:");
        Console.WriteLine("1. Görev");
        Console.WriteLine("2. Hata Kaydı");
        Console.WriteLine("3. Araştırma");
        Console.Write("Tür seçimi: ");
        string tur = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Başlık: ");
        string baslik = Console.ReadLine() ?? string.Empty;

        Console.Write("Açıklama: ");
        string aciklama = Console.ReadLine() ?? string.Empty;

        IsKalemi yeniIs = tur switch
        {
            "1" => GorevOlustur(baslik, aciklama),
            "2" => HataKaydiOlustur(baslik, aciklama),
            "3" => ArastirmaOlustur(baslik, aciklama),
            _ => throw new GecersizIslemException("Geçersiz iş kalemi türü seçildi.")
        };

        proje.IsKalemiEkle(yeniIs);
        Console.WriteLine($"İş kalemi eklendi: {yeniIs}");
    }

    private static Gorev GorevOlustur(string baslik, string aciklama)
    {
        int oncelik = TamsayiOku("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ");
        return new Gorev(baslik, aciklama, oncelik);
    }

    private static HataKaydi HataKaydiOlustur(string baslik, string aciklama)
    {
        Console.Write("Kritik mi? (E/H): ");
        string yanit = (Console.ReadLine() ?? string.Empty).Trim();
        bool kritikMi = yanit.Equals("E", StringComparison.OrdinalIgnoreCase)
                        || yanit.Equals("EVET", StringComparison.OrdinalIgnoreCase);
        return new HataKaydi(baslik, aciklama, kritikMi);
    }

    private static Arastirma ArastirmaOlustur(string baslik, string aciklama)
    {
        Console.Write("Araştırma konusu: ");
        string konu = Console.ReadLine() ?? string.Empty;
        return new Arastirma(baslik, aciklama, konu);
    }

    private static void TumunuListeleEkrani(Proje proje)
    {
        Console.WriteLine($"--- Çalışanlar ({proje.Calisanlar.Count}) ---");
        if (proje.Calisanlar.Count == 0)
        {
            Console.WriteLine("Kayıtlı çalışan yok.");
        }
        else
        {
            foreach (Calisan calisan in proje.Calisanlar)
            {
                Console.WriteLine(calisan);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"--- İş Kalemleri ({proje.IsKalemleri.Count}) ---");
        if (proje.IsKalemleri.Count == 0)
        {
            Console.WriteLine("Kayıtlı iş kalemi yok.");
        }
        else
        {
            foreach (IsKalemi isKalemi in proje.IsKalemleri)
            {
                Console.WriteLine(isKalemi);
            }
        }
    }

    private static void AramaEkrani(Proje proje)
    {
        Console.Write("Aranacak metin: ");
        string metin = Console.ReadLine() ?? string.Empty;

        List<IAranabilir> sonuclar = proje.Ara(metin);
        Console.WriteLine($"--- Arama Sonuçları ({sonuclar.Count}) ---");

        if (sonuclar.Count == 0)
        {
            Console.WriteLine("Eşleşen kayıt bulunamadı.");
            return;
        }

        foreach (IAranabilir sonuc in sonuclar)
        {
            Console.WriteLine(sonuc);
        }
    }

    private static void IsAtaEkrani(Proje proje)
    {
        int isId = TamsayiOku("Atanacak iş kaleminin ID'si: ");
        int calisanId = TamsayiOku("Atanacağı çalışanın ID'si: ");

        proje.Ata(isId, calisanId);
        Console.WriteLine($"#{isId} ID'li iş kalemi #{calisanId} ID'li çalışana başarıyla atandı.");
    }

    private static void IsTamamlaEkrani(Proje proje)
    {
        int isId = TamsayiOku("Tamamlanacak iş kaleminin ID'si: ");

        proje.Tamamla(isId);
        Console.WriteLine($"#{isId} ID'li iş kalemi tamamlandı olarak işaretlendi.");
    }

    private static void GecikenlerRaporuEkrani(Proje proje)
    {
        List<IsKalemi> gecikenler = proje.GecikenleriGetir();
        Console.WriteLine($"--- Geciken İş Kalemleri Raporu ({gecikenler.Count}) ---");

        if (gecikenler.Count == 0)
        {
            Console.WriteLine("Geciken iş kalemi bulunmuyor.");
            return;
        }

        foreach (IsKalemi isKalemi in gecikenler)
        {
            string tur = TurAdiGetir(isKalemi);
            string atanan = isKalemi.AtananCalisan?.AdSoyad ?? "Atanmadı";
            int gecikenGun = (DateTime.Today - isKalemi.SonTarih.Date).Days;

            Console.WriteLine(
                $"[#{isKalemi.Id}] Tür: {tur} | Başlık: {isKalemi.Baslik} | " +
                $"Son Tarih: {isKalemi.SonTarih:dd.MM.yyyy} ({gecikenGun} gün gecikti) | " +
                $"Atanan: {atanan}");
        }
    }

    private static string TurAdiGetir(IsKalemi isKalemi)
    {
        return isKalemi switch
        {
            Gorev => "Görev",
            HataKaydi => "Hata Kaydı",
            Arastirma => "Araştırma",
            _ => isKalemi.GetType().Name
        };
    }

    private static int TamsayiOku(string prompt)
    {
        Console.Write(prompt);
        string giris = (Console.ReadLine() ?? string.Empty).Trim();

        if (!int.TryParse(giris, out int deger))
            throw new GecersizIslemException("Lütfen geçerli bir tam sayı girin.");

        return deger;
    }

    private static void OrnekVerileriYukle(Proje proje)
    {
        Calisan calisan1 = new("Ayşe Yılmaz", "Yazılım Geliştirici");
        Calisan calisan2 = new("Mehmet Demir", "Kıdemli Backend Geliştirici");
        Calisan calisan3 = new("Zeynep Kaya", "Test Mühendisi");

        proje.CalisanEkle(calisan1);
        proje.CalisanEkle(calisan2);
        proje.CalisanEkle(calisan3);

        DateTime bugun = DateTime.Today;

        Gorev gorev1 = new(
            "Kullanıcı giriş ekranını yenile",
            "Yeni tasarım sistemine göre giriş formu güncellenecek.",
            3,
            bugun.AddDays(-6));

        Gorev gorev2 = new(
            "Ürün filtreleme API'si",
            "Kategori ve fiyat aralığına göre filtreleme endpoint'i yazılacak.",
            2,
            bugun.AddDays(-2));

        HataKaydi hata1 = new(
            "Ödeme sayfasında oturum düşmesi",
            "Sepetten ödemeye geçerken kullanıcı oturumu sonlanıyor.",
            true,
            bugun.AddDays(-4));

        HataKaydi hata2 = new(
            "Mobil görünümde buton taşması",
            "Küçük ekranlarda sipariş butonu ekran dışına taşıyor.",
            false,
            bugun.AddDays(-1));

        Arastirma arastirma1 = new(
            "Önbellekleme stratejisi araştırması",
            "Redis ve In-Memory Cache karşılaştırması yapılacak.",
            "Distributed Caching",
            bugun.AddDays(-18));

        Arastirma arastirma2 = new(
            "Bildirim servisi seçimi",
            "E-posta ve SMS sağlayıcıları fiyat/performans açısından incelenecek.",
            "Messaging Services",
            bugun);

        proje.IsKalemiEkle(gorev1);
        proje.IsKalemiEkle(gorev2);
        proje.IsKalemiEkle(hata1);
        proje.IsKalemiEkle(hata2);
        proje.IsKalemiEkle(arastirma1);
        proje.IsKalemiEkle(arastirma2);

        proje.Ata(gorev1.Id, calisan1.Id);
        proje.Ata(gorev2.Id, calisan2.Id);
        proje.Ata(hata1.Id, calisan2.Id);
        proje.Ata(hata2.Id, calisan3.Id);
        proje.Ata(arastirma1.Id, calisan1.Id);

        proje.Tamamla(hata2.Id);
    }
}
