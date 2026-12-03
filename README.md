# Müşteri Sipariş Takip Sistemi (`musteri`)

`Queue`, `Event` ve `Dictionary` konularını kapsayan **tek kod dosyalık** sade bir .NET 9 C# konsol uygulamasıdır.

## Proje Dosyaları

- [Program.cs](Program.cs) — Sipariş modeli, `Dictionary` ve `Queue` tabanlı yönetim sınıfı, `event` bildirimi ve konsol menüsü
- [musteri.csproj](musteri.csproj) — .NET 9 konsol proje yapılandırması
- [musteri.sln](musteri.sln) — Visual Studio çözüm (solution) dosyası

---

## Uygulamada Ne Yaptık?

1. Müşterilerden gelen siparişleri benzersiz bir sipariş numarası (`Id`) ile kaydettik ve tüm siparişleri hızlı erişim için **`Dictionary<int, Siparis>`** içinde tuttuk.
2. Hazırlanmayı bekleyen siparişlerin sırasını bozmamak için (ilk gelen ilk hazırlanır — FIFO) sipariş numaralarını **`Queue<int>`** kuyruğuna ekledik.
3. Yeni sipariş alındığında veya sıradaki sipariş işlendiğinde konsola otomatik bilgi yazdırabilmek için **`event`** (`SiparisOlayi` delegesi üzerinden) tanımladık ve `Main` içinde bu olaya `BildirimYaz` metodunu abone ettik (`+=`).
4. Kullanıcının sipariş ekleyebileceği, sıradaki siparişi işleyebileceği, sipariş numarasıyla arama yapabileceği ve tüm siparişleri listeleyebileceği etkileşimli bir konsol menüsü oluşturduk.

---

## Kullanılan C# Yapıları ve Açıklamaları

### 1. `Dictionary<int, Siparis>` (`_siparisler`)
- **Amaç:** Her siparişi benzersiz `Id` anahtarıyla saklar; sipariş numarasına göre $O(1)$ hızında arama yapılmasını sağlar.
- **Kullanılan Metotlar:**
  - `Add(siparis.Id, siparis)`: Yeni siparişi sözlüğe ekler.
  - `TryGetValue(id, out siparis)`: Verilen numaraya sahip sipariş varsa `siparis` değişkenine atayıp `true` döner, yoksa hata fırlatmadan `false` döner.
  - `_siparisler[id]`: Kuyruktan çıkan `id` ile ilgili `Siparis` nesnesine doğrudan erişir.
  - `_siparisler.Values`: Kayıtlı tüm sipariş nesneleri üzerinde döngü kurar.

### 2. `Queue<int>` (`_kuyruk`)
- **Amaç:** Bekleyen sipariş numaralarını **FIFO (First In, First Out — İlk Giren İlk Çıkar)** mantığıyla sıraya koyar.
- **Kullanılan Metot / Özellikler:**
  - `Enqueue(siparis.Id)`: Yeni gelen siparişin numarasını kuyruğun sonuna ekler.
  - `Dequeue()`: Kuyruğun en başındaki (en eski) sipariş numarasını çıkarır ve döndürür.
  - `TryPeek(out siradakiId)`: Kuyruğun başındaki sipariş numarasını kuyruktan çıkarmadan okur.
  - `Count`: Kuyrukta bekleyen sipariş sayısını verir.

### 3. `delegate` ve `event` (`SiparisOlayi` & `SiparisBildirildi`)
- **Tanım:**
  ```csharp
  public delegate void SiparisOlayi(string mesaj);
  public event SiparisOlayi? SiparisBildirildi;
  ```
- **Amaç:** Olay tabanlı bildirim sağlar. `SiparisYoneticisi` sınıfı ekrana nasıl yazılacağını bilmez; yalnızca `SiparisBildirildi?.Invoke(...)` ile olayı tetikler. `Program` sınıfı ise `yonetici.SiparisBildirildi += BildirimYaz;` satırıyla bu olayı dinler.

---

## Sınıflar, Fonksiyonlar ve Metotlar

### `Siparis` Sınıfı
Tek bir müşteri siparişini temsil eden veri modelidir.

| Üye | Tür | Açıklama |
| :--- | :--- | :--- |
| `Id` | `int` (salt okunur) | Siparişin benzersiz numarası. |
| `Musteri` | `string` (salt okunur) | Müşterinin adı. |
| `Urun` | `string` (salt okunur) | Sipariş edilen ürün adı. |
| `Durum` | `string` | Sipariş durumu (varsayılan `"Bekliyor"`, işlenince `"Teslim Edildi"`). |
| `Siparis(int id, string musteri, string urun)` | Yapıcı Metot | Yeni bir `Siparis` nesnesi oluştururken `Id`, `Musteri` ve `Urun` değerlerini atar. |
| `ToString()` | `override string` | Siparişi `#1 | Ayşe - Kahve [Bekliyor]` biçiminde okunabilir metne çevirir. |

---

### `SiparisYoneticisi` Sınıfı
Siparişlerin saklanması, kuyruğa alınması, işlenmesi ve olayların tetiklenmesinden sorumludur.

| Metot / Olay | Açıklama |
| :--- | :--- |
| `SiparisBildirildi` (`event`) | Sipariş eklendiğinde veya işlendiğinde tetiklenen olaydır. |
| `SiparisEkle(string musteri, string urun)` | `_sayac` ile yeni `Id` üretir, `Siparis` nesnesini `_siparisler` sözlüğüne (`Add`) ve `Id` değerini `_kuyruk` kuyruğuna (`Enqueue`) ekler; ardından `SiparisBildirildi` olayını tetikler. |
| `SiradakiSiparisiIsle()` | Kuyruk boş değilse `_kuyruk.Dequeue()` ile sıradaki sipariş numarasını alır, `_siparisler[id]` üzerinden durumunu `"Teslim Edildi"` yapar ve `SiparisBildirildi` olayını tetikler. |
| `SiparisSorgula(int id)` | `_siparisler.TryGetValue` kullanarak girilen sipariş numarasını arar; bulursa bilgileri yazdırır, bulamazsa uyarı verir. |
| `TumunuListele()` | `_siparisler.Values` üzerinden tüm siparişleri listeler; ayrıca `_kuyruk.TryPeek` ile sırada bekleyen ilk siparişi ve bekleyen toplam adedi gösterir. |

---

### `Program` Sınıfı
Uygulamanın başlangıç noktasıdır ve kullanıcı ile konsol üzerinden iletişim kurar.

| Metot | Açıklama |
| :--- | :--- |
| `Main()` | Konsol UTF-8 kodlamasını ayarlar, `SiparisYoneticisi` örneği oluşturup `BildirimYaz` metodunu `SiparisBildirildi` olayına bağlar, 2 örnek sipariş ekler ve `while (true)` döngüsüyle menü seçimlerini yönetir. |
| `BildirimYaz(string mesaj)` | `SiparisBildirildi` olayı tetiklendiğinde çalışan metottur; gelen mesajı `[BİLDİRİM]` etiketiyle ekrana yazdırır. |

---

## Çalıştırma

Visual Studio 2022 ile [musteri.sln](musteri.sln) dosyasını açıp **F5** (veya üstteki yeşil **musteri ▶** tuşu) ile çalıştırabilir, ya da terminalden proje klasörüne girip başlatabilirsiniz:

```powershell
cd musteri
dotnet run
```
