using System;
using System.Globalization;
using System.Text;

namespace KantinStokSatis
{
    internal partial class Program
    {
        // Sabitler (global kapsam)
        const decimal KDV_ORANI = 0.10m;           // %10 KDV
        const decimal INDIRIM_ALT_LIMIT = 100.00m; // 100 TL ve üzeri sepete indirim
        const decimal INDIRIM_ORANI = 0.10m;       // %10 sepet indirimi
        const int KRITIK_STOK_ESIGI = 5;           // 5'in altı (< 5) kritik stok
        const int MAX_URUN = 50;
        const int MAX_SATIS = 100;

        // Ürün bilgilerini tutan paralel diziler (KDV hariç birim fiyat)
        static string[] urunKodlari = new string[MAX_URUN];
        static string[] urunAdlari = new string[MAX_URUN];
        static decimal[] urunFiyatlari = new decimal[MAX_URUN];
        static int[] urunStoklari = new int[MAX_URUN];
        static int urunSayisi = 0;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            VarsayilanUrunleriYukle();

            bool devam = true;
            // do-while döngüsü ile ana menü akışı
            do
            {
                MenuGoster();
                int secim = GuvenliTamSayiAl("Seçiminiz (0-7): ", 0, 7);
                Console.WriteLine();

                // switch-case ile modül yönlendirmesi
                switch (secim)
                {
                    case 1:
                        UrunleriListele();
                        break;
                    case 2:
                        UrunAra();
                        break;
                    case 3:
                        SepetSatisiYap();
                        break;
                    case 4:
                        KritikStokRaporu();
                        break;
                    case 5:
                        SatisGecmisiListele();
                        break;
                    case 6:
                        FinansalRaporGoster();
                        break;
                    case 7:
                        StokYonetimMenuGoster();
                        break;
                    case 0:
                        devam = false;
                        Console.WriteLine("Kantin Stok ve Satış Takip Sistemi kapatılıyor. İyi günler!");
                        break;
                }

                if (devam)
                {
                    Console.WriteLine("\nAna menüye dönmek için Enter tuşuna basın...");
                    Console.ReadLine();
                }

            } while (devam);
        }

        // Başlangıç ürünlerini dizilere yükleyen metot
        static void VarsayilanUrunleriYukle()
        {
            UrunKaydet("Kaşarlı Tost", 45.00m, 20);
            UrunKaydet("Karışık Tost", 55.00m, 4);      // Kritik (< 5)
            UrunKaydet("Ayran (200ml)", 15.00m, 30);
            UrunKaydet("Su (500ml)", 10.00m, 50);
            UrunKaydet("Çay", 12.50m, 3);                // Kritik (< 5)
            UrunKaydet("Türk Kahvesi", 35.00m, 0);       // Tükendi
            UrunKaydet("Sade Poğaça", 20.00m, 18);
            UrunKaydet("Çikolatalı Gofret", 18.00m, 12);
        }

        static void UrunKaydet(string ad, decimal fiyat, int stok)
        {
            urunKodlari[urunSayisi] = YeniUrunKoduOlustur();
            urunAdlari[urunSayisi] = ad;
            urunFiyatlari[urunSayisi] = fiyat;
            urunStoklari[urunSayisi] = stok;
            urunSayisi++;
        }

        static string YeniUrunKoduOlustur()
        {
            for (int aday = 100001; aday <= 999999; aday++)
            {
                string kod = aday.ToString("D6", CultureInfo.InvariantCulture);
                if (UrunIndeksBul(kod) == -1)
                {
                    return kod;
                }
            }

            throw new InvalidOperationException("Kullanılabilir 6 haneli ürün kodu kalmadı.");
        }

        static void MenuGoster()
        {
            Console.Clear();
            Console.WriteLine("============================================================");
            Console.WriteLine("     KANTİN STOK VE SATIŞ TAKİP SİSTEMİ (BLI 1117)");
            Console.WriteLine("============================================================");
            Console.WriteLine("  1. Ürünleri Listele");
            Console.WriteLine("  2. Ürün Ara (Kod veya Ada Göre)");
            Console.WriteLine("  3. Sepet Satışı Yap (KDV %10 ve İndirim %10)");
            Console.WriteLine("  4. Kritik Stok Uyarısı Raporu (< 5)");
            Console.WriteLine("  5. Satış Geçmişi Listele");
            Console.WriteLine("  6. Finansal Rapor (Özyinelemeli Ciro ve Envanter)");
            Console.WriteLine("  7. Stok / Ürün Yönetimi (CRUD)");
            Console.WriteLine("  0. Çıkış");
            Console.WriteLine("============================================================");
            Console.WriteLine($"  Kayıtlı Ürün: {urunSayisi} | Yapılan Satış: {satisSayisi} | KDV: %{KDV_ORANI * 100:0}");
            Console.WriteLine($"  Kampanya: {INDIRIM_ALT_LIMIT:0} TL ve üzeri sepette %{INDIRIM_ORANI * 100:0} indirim!");
            Console.WriteLine("============================================================");
        }

        static void UrunleriListele()
        {
            Console.WriteLine("--- ÜRÜN LİSTESİ (Birim Fiyatlar KDV Hariçtir) ---");
            if (urunSayisi == 0)
            {
                Console.WriteLine("Sistemde kayıtlı ürün bulunmamaktadır.");
                return;
            }

            Console.WriteLine($"{"Kod",-8} {"Ürün Adı",-22} {"Fiyat (TL)",11} {"Stok",6}  {"Durum",-10}");
            Console.WriteLine(new string('-', 64));

            for (int i = 0; i < urunSayisi; i++)
            {
                // Blok kapsamı: durum yalnızca döngü içinde geçerlidir
                string durum = StokDurumMetniGetir(urunStoklari[i]);
                Console.WriteLine($"{urunKodlari[i],-8} {urunAdlari[i],-22} {urunFiyatlari[i],11:N2} {urunStoklari[i],6}  {durum,-10}");
            }
        }

        static void UrunAra()
        {
            Console.WriteLine("--- ÜRÜN ARAMA (String İşlemleri) ---");
            string aranan = BosOlmayanMetinAl("Aranacak kelime veya ürün kodu: ").ToLower();
            int bulunanSayisi = 0;

            Console.WriteLine($"\n{"Kod",-8} {"Ürün Adı",-22} {"Fiyat (TL)",11} {"Stok",6}  {"Durum",-10}");
            Console.WriteLine(new string('-', 64));

            for (int i = 0; i < urunSayisi; i++)
            {
                bool eslesti = urunKodlari[i].ToLower().Contains(aranan) ||
                               urunAdlari[i].ToLower().Contains(aranan);

                if (eslesti)
                {
                    Console.WriteLine($"{urunKodlari[i],-8} {urunAdlari[i],-22} {urunFiyatlari[i],11:N2} {urunStoklari[i],6}  {StokDurumMetniGetir(urunStoklari[i]),-10}");
                    bulunanSayisi++;
                }
            }

            if (bulunanSayisi == 0)
            {
                Console.WriteLine($"'{aranan}' ifadesiyle eşleşen ürün bulunamadı.");
            }
            else
            {
                Console.WriteLine($"\nToplam {bulunanSayisi} ürün bulundu.");
            }
        }

        static int UrunIndeksBul(string kod)
        {
            string aranan = kod.Trim().ToUpper();
            for (int i = 0; i < urunSayisi; i++)
            {
                if (urunKodlari[i] == aranan)
                {
                    return i;
                }
            }
            return -1;
        }

        static string StokDurumMetniGetir(int stok)
        {
            if (stok == 0)
                return "TÜKENDİ";
            else if (stok < KRITIK_STOK_ESIGI)
                return "KRİTİK";
            else if (stok <= 15)
                return "ORTA";
            else
                return "YETERLİ";
        }

        static int GuvenliTamSayiAl(string mesaj, int minDeger, int maxDeger)
        {
            while (true)
            {
                Console.Write(mesaj);
                string girdi = (Console.ReadLine() ?? "").Trim();
                if (int.TryParse(girdi, out int deger) && deger >= minDeger && deger <= maxDeger)
                {
                    return deger;
                }
                Console.WriteLine($"Hatalı giriş! Lütfen {minDeger} ile {maxDeger} arasında bir tam sayı girin.");
            }
        }

        static string BosOlmayanMetinAl(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                string girdi = (Console.ReadLine() ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(girdi))
                {
                    return girdi;
                }
                Console.WriteLine("Bu alan boş bırakılamaz!");
            }
        }
    }
}