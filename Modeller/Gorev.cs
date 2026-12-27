using GorevVeProjeTakip.Hatalar;

namespace GorevVeProjeTakip.Modeller;

public class Gorev : IsKalemi
{
    private int _oncelik;

    public int Oncelik
    {
        get => _oncelik;
        set
        {
            if (value < 1 || value > 3)
                throw new GecersizIslemException("Öncelik değeri 1 (düşük), 2 (orta) veya 3 (yüksek) olmalıdır.");

            _oncelik = value;
        }
    }

    public Gorev(string baslik, string aciklama, int oncelik, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        Oncelik = oncelik;
    }

    public override int TeslimSuresiGun()
    {
        return _oncelik switch
        {
            3 => 3,
            2 => 7,
            _ => 14
        };
    }

    private string OncelikMetni()
    {
        return _oncelik switch
        {
            3 => "Yüksek",
            2 => "Orta",
            _ => "Düşük"
        };
    }

    public override string ToString()
    {
        return $"[Görev] {base.ToString()} | Öncelik: {OncelikMetni()} ({Oncelik})";
    }
}
