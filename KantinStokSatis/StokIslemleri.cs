using System;
using System.Globalization;

namespace KantinStokSatis
{
    internal partial class Program
    {
        static void StokYonetimMenuGoster()
        {
            bool menuAcik = true;
            while (menuAcik)
            {
                Console.WriteLine("\n--- STOK / ÜRÜN YÖNETİMİ ---");
                Console.WriteLine("  1. Ürünleri Listele");
                Console.WriteLine("  2. Ürün Ekle");
                Console.WriteLine("  3. Ürün Güncelle");
                Console.WriteLine("  4. Ürün Sil");
                Console.WriteLine("  0. Ana Menüye Dön");

                int secim = GuvenliTamSayiAl("Seçiminiz (0-4): ", 0, 4);
                Console.WriteLine();

                switch (secim)
                {
                    case 1:
                        UrunleriListele();
                        break;
                    case 2:
                        UrunEkle();
                        break;
                    case 3:
                        UrunGuncelle();
                        break;
                    case 4:
                        UrunSil();
                        break;
                    case 0:
                        menuAcik = false;
                        break;
                }
            }
        }

        static void UrunEkle()
        {
            Console.WriteLine("--- YENİ ÜRÜN EKLE ---");
            if (urunSayisi >= MAX_URUN)
            {
                Console.WriteLine($"Ürün kapasitesine ({MAX_URUN}) ulaşıldı. Yeni ürün eklenemiyor.");
                return;
            }

            string kod = BosOlmayanMetinAl("Ürün kodu: ").Trim().ToUpperInvariant();
            if (UrunIndeksBul(kod) != -1)
            {
                Console.WriteLine($"'{kod}' kodu zaten kayıtlı. Ürün eklenmedi.");
                return;
            }

            string ad = BosOlmayanMetinAl("Ürün adı: ").Trim();
            decimal fiyat = PozitifFiyatAl("Birim fiyat (TL): ");
            int stok = GuvenliTamSayiAl("Başlangıç stok adedi: ", 0, int.MaxValue);

            UrunKaydet(kod, ad, fiyat, stok);
            Console.WriteLine($"'{ad}' ürünü {stok} adet stok ile eklendi.");
        }

        static void UrunGuncelle()
        {
            Console.WriteLine("--- ÜRÜN / STOK GÜNCELLE ---");
            int indeks = UrunIndeksiSec();
            if (indeks == -1)
            {
                return;
            }

            Console.WriteLine("Mevcut ürünü korumak için alanı boş bırakıp Enter'a basın.");
            Console.Write($"Ürün kodu ({urunKodlari[indeks]}): ");
            string yeniKod = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (yeniKod.Length > 0)
            {
                int ayniKodIndeksi = UrunIndeksBul(yeniKod);
                if (ayniKodIndeksi != -1 && ayniKodIndeksi != indeks)
                {
                    Console.WriteLine($"'{yeniKod}' kodu başka bir üründe kayıtlı. Güncelleme yapılmadı.");
                    return;
                }
            }
            else
            {
                yeniKod = urunKodlari[indeks];
            }

            Console.Write($"Ürün adı ({urunAdlari[indeks]}): ");
            string yeniAd = (Console.ReadLine() ?? "").Trim();
            if (yeniAd.Length == 0)
            {
                yeniAd = urunAdlari[indeks];
            }

            decimal yeniFiyat = OpsiyonelFiyatAl(urunFiyatlari[indeks]);
            int yeniStok = OpsiyonelStokAl(urunStoklari[indeks]);

            urunKodlari[indeks] = yeniKod;
            urunAdlari[indeks] = yeniAd;
            urunFiyatlari[indeks] = yeniFiyat;
            urunStoklari[indeks] = yeniStok;

            Console.WriteLine($"'{urunAdlari[indeks]}' ürünü güncellendi.");
        }

        static void UrunSil()
        {
            Console.WriteLine("--- ÜRÜN SİL ---");
            int indeks = UrunIndeksiSec();
            if (indeks == -1)
            {
                return;
            }

            Console.Write($"'{urunKodlari[indeks]} - {urunAdlari[indeks]}' silinsin mi? (E/H): ");
            string onay = (Console.ReadLine() ?? "").Trim();
            if (!onay.Equals("E", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Silme işlemi iptal edildi.");
                return;
            }

            for (int i = indeks; i < urunSayisi - 1; i++)
            {
                urunKodlari[i] = urunKodlari[i + 1];
                urunAdlari[i] = urunAdlari[i + 1];
                urunFiyatlari[i] = urunFiyatlari[i + 1];
                urunStoklari[i] = urunStoklari[i + 1];
            }

            urunSayisi--;
            urunKodlari[urunSayisi] = "";
            urunAdlari[urunSayisi] = "";
            urunFiyatlari[urunSayisi] = 0m;
            urunStoklari[urunSayisi] = 0;

            Console.WriteLine("Ürün silindi.");
        }

        static int UrunIndeksiSec()
        {
            if (urunSayisi == 0)
            {
                Console.WriteLine("Sistemde işlem yapılabilecek ürün bulunmamaktadır.");
                return -1;
            }

            UrunleriListele();
            string kod = BosOlmayanMetinAl("İşlem yapılacak ürün kodu: ");
            int indeks = UrunIndeksBul(kod);
            if (indeks == -1)
            {
                Console.WriteLine($"'{kod}' kodlu ürün bulunamadı.");
            }

            return indeks;
        }

        static decimal PozitifFiyatAl(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                string girdi = (Console.ReadLine() ?? "").Trim();
                if (decimal.TryParse(girdi, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal fiyat) && fiyat > 0)
                {
                    return fiyat;
                }

                Console.WriteLine("Geçerli ve sıfırdan büyük bir fiyat girin.");
            }
        }

        static decimal OpsiyonelFiyatAl(decimal mevcutFiyat)
        {
            while (true)
            {
                Console.Write($"Birim fiyat (TL) ({mevcutFiyat:N2}): ");
                string girdi = (Console.ReadLine() ?? "").Trim();
                if (girdi.Length == 0)
                {
                    return mevcutFiyat;
                }

                if (decimal.TryParse(girdi, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal fiyat) && fiyat > 0)
                {
                    return fiyat;
                }

                Console.WriteLine("Geçerli ve sıfırdan büyük bir fiyat girin.");
            }
        }

        static int OpsiyonelStokAl(int mevcutStok)
        {
            while (true)
            {
                Console.Write($"Stok adedi ({mevcutStok}): ");
                string girdi = (Console.ReadLine() ?? "").Trim();
                if (girdi.Length == 0)
                {
                    return mevcutStok;
                }

                if (int.TryParse(girdi, out int stok) && stok >= 0)
                {
                    return stok;
                }

                Console.WriteLine("Stok adedi sıfır veya daha büyük bir tam sayı olmalıdır.");
            }
        }
    }
}
