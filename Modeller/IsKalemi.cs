using GorevVeProjeTakip.Arayuzler;
using GorevVeProjeTakip.Hatalar;

namespace GorevVeProjeTakip.Modeller;

public abstract class IsKalemi : IAranabilir
{
    private static int _sayac = 1;

    private readonly int _id;
    private string _baslik = string.Empty;
    private string _aciklama = string.Empty;
    private readonly DateTime _olusturmaTarihi;
    private IsDurumu _durum;
    private Calisan? _atananCalisan;

    public int Id => _id;

    public string Baslik
    {
        get => _baslik;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("İş kalemi başlığı boş olamaz.");

            _baslik = value.Trim();
        }
    }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = value?.Trim() ?? string.Empty;
    }

    public DateTime OlusturmaTarihi => _olusturmaTarihi;

    public IsDurumu Durum
    {
        get => _durum;
        private set => _durum = value;
    }

    public Calisan? AtananCalisan
    {
        get => _atananCalisan;
        private set => _atananCalisan = value;
    }

    public DateTime SonTarih => OlusturmaTarihi.AddDays(TeslimSuresiGun());

    protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
    {
        _id = _sayac++;
        Baslik = baslik;
        Aciklama = aciklama;
        _olusturmaTarihi = (olusturmaTarihi ?? DateTime.Today).Date;
        _durum = IsDurumu.Yapilacak;
    }

    public abstract int TeslimSuresiGun();

    public bool GeciktiMi()
    {
        return Durum != IsDurumu.Tamamlandi && DateTime.Today > SonTarih.Date;
    }

    internal void CalisanAta(Calisan calisan)
    {
        ArgumentNullException.ThrowIfNull(calisan);
        AtananCalisan = calisan;
        Durum = IsDurumu.DevamEdiyor;
    }

    internal void Tamamla()
    {
        Durum = IsDurumu.Tamamlandi;
    }

    public virtual bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return false;

        string aranan = metin.Trim();
        return _baslik.Contains(aranan, StringComparison.OrdinalIgnoreCase)
               || _aciklama.Contains(aranan, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        string calisanBilgisi = AtananCalisan is null ? "Atanmadı" : AtananCalisan.AdSoyad;
        string gecikmeBilgisi = GeciktiMi() ? " [GECİKTİ]" : string.Empty;
        return $"[#{Id}] {Baslik} | Durum: {Durum} | Son Tarih: {SonTarih:dd.MM.yyyy} | Atanan: {calisanBilgisi}{gecikmeBilgisi}";
    }
}
