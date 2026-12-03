using System.Text;

namespace SiparisTakip;

// Event için delege tanımı
public delegate void SiparisOlayi(string mesaj);

public class Siparis
{
    public int Id { get; }
    public string Musteri { get; }
    public string Urun { get; }
    public string Durum { get; set; } = "Bekliyor";

    public Siparis(int id, string musteri, string urun)
    {
        Id = id;
        Musteri = musteri;
        Urun = urun;
    }

    public override string ToString() => $"#{Id} | {Musteri} - {Urun} [{Durum}]";
}

public class SiparisYoneticisi
{
    // Dictionary: Sipariş No -> Sipariş nesnesi (hızlı arama ve saklama)
    private readonly Dictionary<int, Siparis> _siparisler = new();

    // Queue: Bekleyen sipariş numaralarını FIFO (ilk giren ilk çıkar) sırasıyla tutar
    private readonly Queue<int> _kuyruk = new();

    private int _sayac = 1;

    // Event: Sipariş eklendiğinde veya işlendiğinde dinleyicilere bildirim gönderir
    public event SiparisOlayi? SiparisBildirildi;

    public void SiparisEkle(string musteri, string urun)
    {
        var siparis = new Siparis(_sayac++, musteri, urun);
        _siparisler.Add(siparis.Id, siparis);
        _kuyruk.Enqueue(siparis.Id);

        SiparisBildirildi?.Invoke($"Yeni sipariş alındı -> {siparis}");
    }

    public void SiradakiSiparisiIsle()
    {
        if (_kuyruk.Count == 0)
        {
            Console.WriteLine("Kuyrukta bekleyen sipariş yok.");
            return;
        }

        int id = _kuyruk.Dequeue();
        Siparis siparis = _siparisler[id];
        siparis.Durum = "Teslim Edildi";

        SiparisBildirildi?.Invoke($"Sipariş işlendi -> {siparis}");
    }

    public void SiparisSorgula(int id)
    {
        if (_siparisler.TryGetValue(id, out Siparis? siparis))
            Console.WriteLine("Bulunan Sipariş: " + siparis);
        else
            Console.WriteLine($"#{id} numaralı sipariş bulunamadı.");
    }

    public void TumunuListele()
    {
        if (_siparisler.Count == 0)
        {
            Console.WriteLine("Henüz kayıtlı sipariş yok.");
            return;
        }

        foreach (var siparis in _siparisler.Values)
            Console.WriteLine(" - " + siparis);

        if (_kuyruk.TryPeek(out int siradakiId))
            Console.WriteLine($"Sıradaki (Queue Peek): #{siradakiId} (Bekleyen: {_kuyruk.Count})");
    }
}

internal class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var yonetici = new SiparisYoneticisi();
        yonetici.SiparisBildirildi += BildirimYaz;

        // Örnek başlangıç siparişleri
        yonetici.SiparisEkle("Ayşe", "Kahve");
        yonetici.SiparisEkle("Mehmet", "Tost");

        while (true)
        {
            Console.WriteLine("\n=== MÜŞTERİ SİPARİŞ TAKİP SİSTEMİ ===");
            Console.WriteLine("1. Yeni Sipariş Ekle");
            Console.WriteLine("2. Sıradaki Siparişi İşle");
            Console.WriteLine("3. Sipariş No ile Sorgula");
            Console.WriteLine("4. Tüm Siparişleri Listele");
            Console.WriteLine("0. Çıkış");
            Console.Write("Seçim: ");

            string? secim = Console.ReadLine();

            if (secim == "1")
            {
                Console.Write("Müşteri Adı: ");
                string musteri = Console.ReadLine() ?? "Misafir";
                Console.Write("Ürün: ");
                string urun = Console.ReadLine() ?? "Ürün";
                yonetici.SiparisEkle(musteri, urun);
            }
            else if (secim == "2")
            {
                yonetici.SiradakiSiparisiIsle();
            }
            else if (secim == "3")
            {
                Console.Write("Sipariş No: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                    yonetici.SiparisSorgula(id);
                else
                    Console.WriteLine("Geçerli bir sayı giriniz.");
            }
            else if (secim == "4")
            {
                yonetici.TumunuListele();
            }
            else if (secim == "0")
            {
                break;
            }
        }
    }

    static void BildirimYaz(string mesaj)
    {
        Console.WriteLine($"[BİLDİRİM] {mesaj}");
    }
}
