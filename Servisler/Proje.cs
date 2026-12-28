using GorevVeProjeTakip.Arayuzler;
using GorevVeProjeTakip.Hatalar;
using GorevVeProjeTakip.Modeller;

namespace GorevVeProjeTakip.Servisler;

public class Proje
{
    public const int MaksimumAktifIsSayisi = 5;

    private string _ad = string.Empty;
    private readonly List<Calisan> _calisanlar = new();
    private readonly List<IsKalemi> _isKalemleri = new();

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Proje adı boş olamaz.");

            _ad = value.Trim();
        }
    }

    public IReadOnlyList<Calisan> Calisanlar => _calisanlar.AsReadOnly();

    public IReadOnlyList<IsKalemi> IsKalemleri => _isKalemleri.AsReadOnly();

    public Proje(string ad)
    {
        Ad = ad;
    }

    public void CalisanEkle(Calisan calisan)
    {
        if (calisan is null)
            throw new GecersizIslemException("Eklenecek çalışan boş olamaz.");

        _calisanlar.Add(calisan);
    }

    public void IsKalemiEkle(IsKalemi isKalemi)
    {
        if (isKalemi is null)
            throw new GecersizIslemException("Eklenecek iş kalemi boş olamaz.");

        _isKalemleri.Add(isKalemi);
    }

    public Calisan CalisanBul(int calisanId)
    {
        Calisan? calisan = _calisanlar.FirstOrDefault(c => c.Id == calisanId);
        if (calisan is null)
            throw new GecersizIslemException($"#{calisanId} ID'li çalışan bulunamadı.");

        return calisan;
    }

    public IsKalemi IsKalemiBul(int isId)
    {
        IsKalemi? isKalemi = _isKalemleri.FirstOrDefault(i => i.Id == isId);
        if (isKalemi is null)
            throw new GecersizIslemException($"#{isId} ID'li iş kalemi bulunamadı.");

        return isKalemi;
    }

    public List<IAranabilir> Ara(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new GecersizIslemException("Arama metni boş olamaz.");

        List<IAranabilir> sonuclar = new();

        foreach (Calisan calisan in _calisanlar)
        {
            if (calisan.Eslesir(metin))
                sonuclar.Add(calisan);
        }

        foreach (IsKalemi isKalemi in _isKalemleri)
        {
            if (isKalemi.Eslesir(metin))
                sonuclar.Add(isKalemi);
        }

        return sonuclar;
    }

    public void Ata(int isId, int calisanId)
    {
        IsKalemi isKalemi = IsKalemiBul(isId);
        Calisan yeniCalisan = CalisanBul(calisanId);

        if (isKalemi.Durum == IsDurumu.Tamamlandi)
            throw new GecersizIslemException($"#{isId} ID'li iş tamamlandığı için yeniden atanamaz.");

        if (isKalemi.AtananCalisan is not null && isKalemi.AtananCalisan.Id == yeniCalisan.Id)
            throw new GecersizIslemException($"#{isId} ID'li iş zaten {yeniCalisan.AdSoyad} adlı çalışana atanmış.");

        if (yeniCalisan.TamamlanmamisIsSayisi() >= MaksimumAktifIsSayisi)
            throw new GecersizIslemException($"{yeniCalisan.AdSoyad} adlı çalışanın aynı anda en fazla {MaksimumAktifIsSayisi} tamamlanmamış işi olabilir.");

        if (isKalemi.AtananCalisan is not null)
            isKalemi.AtananCalisan.IsKaldir(isKalemi);

        isKalemi.CalisanAta(yeniCalisan);
        yeniCalisan.IsEkle(isKalemi);
    }

    public void Tamamla(int isId)
    {
        IsKalemi isKalemi = IsKalemiBul(isId);

        if (isKalemi.Durum == IsDurumu.Tamamlandi)
            throw new GecersizIslemException($"#{isId} ID'li iş zaten tamamlanmış.");

        if (isKalemi.AtananCalisan is null)
            throw new GecersizIslemException($"#{isId} ID'li iş henüz bir çalışana atanmadığı için tamamlanamaz.");

        isKalemi.Tamamla();
    }

    public List<IsKalemi> GecikenleriGetir()
    {
        return _isKalemleri
            .Where(isKalemi => isKalemi.GeciktiMi())
            .OrderBy(isKalemi => isKalemi.SonTarih)
            .ToList();
    }
}
