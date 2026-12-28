using System;
using System.Text;

namespace KantinStokSatis
{
    internal partial class Program
    {
        // Satış geçmişini tutan paralel diziler
        static string[] satisFisNolari = new string[MAX_SATIS];
        static string[] satisTarihleri = new string[MAX_SATIS];
        static string[] satisOzeti = new string[MAX_SATIS];
        static string[] satisOdemeTipleri = new string[MAX_SATIS];
        static decimal[] satisTutarlari = new decimal[MAX_SATIS];
        static int satisSayisi = 0;

        static void SepetSatisiYap()
        {
            Console.WriteLine("--- SEPET SATIŞI ---");
            if (satisSayisi >= MAX_SATIS)
            {
                Console.WriteLine($"Maksimum satış kaydı kapasitesine ({MAX_SATIS}) ulaşıldı.");
                return;
            }

            // Yerel değişken kapsamı: sepet yalnızca bu metot çalışırken bellekte tutulur
            int[] sepetUrunIndeksleri = new int[MAX_URUN];
            int[] sepetAdetleri = new int[MAX_URUN];
            int sepetKalemSayisi = 0;

            bool alisverisDevam = true;
            while (alisverisDevam)
            {
                Console.WriteLine();
                UrunleriListele();
                Console.WriteLine();

                string kod = BosOlmayanMetinAl("Sepete eklenecek ürün kodu (Bitirmek için 0): ").ToUpper();
                if (kod == "0")
                {
                    break;
                }

                int urunIdx = UrunIndeksBul(kod);
                if (urunIdx == -1)
                {
                    Console.WriteLine($"'{kod}' kodlu ürün bulunamadı.");
                    continue;
                }

                if (urunStoklari[urunIdx] == 0)
                {
                    Console.WriteLine($"'{urunAdlari[urunIdx]}' stokta tükenmiştir!");
                    continue;
                }

                // Aynı ürün sepette zaten varsa kalan alınabilir stoğu hesapla
                int sepettekiKonum = -1;
                for (int i = 0; i < sepetKalemSayisi; i++)
                {
                    if (sepetUrunIndeksleri[i] == urunIdx)
                    {
                        sepettekiKonum = i;
                        break;
                    }
                }

                int sepettekiAdet = (sepettekiKonum != -1) ? sepetAdetleri[sepettekiKonum] : 0;
                int alinabilirMaks = urunStoklari[urunIdx] - sepettekiAdet;

                if (alinabilirMaks <= 0)
                {
                    Console.WriteLine($"'{urunAdlari[urunIdx]}' için mevcut stoğun tamamı zaten sepette.");
                    continue;
                }

                int adet = GuvenliTamSayiAl($"Adet giriniz (Maks {alinabilirMaks}): ", 1, alinabilirMaks);

                if (sepettekiKonum != -1)
                {
                    sepetAdetleri[sepettekiKonum] += adet;
                }
                else
                {
                    sepetUrunIndeksleri[sepetKalemSayisi] = urunIdx;
                    sepetAdetleri[sepetKalemSayisi] = adet;
                    sepetKalemSayisi++;
                }

                Console.WriteLine($"[+] {adet} adet '{urunAdlari[urunIdx]}' sepete eklendi.");

                Console.Write("Başka ürün eklemek ister misiniz? (E/H): ");
                string devamCevap = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (devamCevap != "E")
                {
                    alisverisDevam = false;
                }
            }

            if (sepetKalemSayisi == 0)
            {
                Console.WriteLine("\nSepet boş, satış iptal edildi.");
                return;
            }

            // Sepet ara toplamı, %10 indirim ve %10 KDV hesaplamaları
            decimal sepetAraToplam = 0m;
            Console.WriteLine("\n--- SEPET ÖZETİ ---");
            Console.WriteLine($"{"Ürün Adı",-22} {"Adet",5} {"Birim (TL)",11} {"Tutar (TL)",12}");
            Console.WriteLine(new string('-', 54));

            StringBuilder ozetBuilder = new StringBuilder();
            for (int i = 0; i < sepetKalemSayisi; i++)
            {
                int uIdx = sepetUrunIndeksleri[i];
                int adet = sepetAdetleri[i];
                decimal satirTutari = urunFiyatlari[uIdx] * adet;
                sepetAraToplam += satirTutari;

                Console.WriteLine($"{urunAdlari[uIdx],-22} {adet,5} {urunFiyatlari[uIdx],11:N2} {satirTutari,12:N2}");

                if (i > 0) ozetBuilder.Append(", ");
                ozetBuilder.Append($"{urunAdlari[uIdx]} x{adet}");
            }

            decimal indirimTutari = IndirimHesapla(sepetAraToplam);
            decimal indirimliAraToplam = sepetAraToplam - indirimTutari;
            decimal kdvTutari = KdvHesapla(indirimliAraToplam);
            decimal genelToplam = indirimliAraToplam + kdvTutari;

            string indirimEtiket = $"İndirim (%{INDIRIM_ORANI * 100:0} / {INDIRIM_ALT_LIMIT:0} TL üzeri):";
            string kdvEtiket = $"KDV (%{KDV_ORANI * 100:0}):";

            Console.WriteLine(new string('-', 54));
            Console.WriteLine($"{"Ara Toplam (KDV Hariç):",-38} {sepetAraToplam,12:N2} TL");
            Console.WriteLine($"{indirimEtiket,-38} -{indirimTutari,11:N2} TL");
            Console.WriteLine($"{"İndirimli Ara Toplam:",-38} {indirimliAraToplam,12:N2} TL");
            Console.WriteLine($"{kdvEtiket,-38} {kdvTutari,12:N2} TL");
            Console.WriteLine($"{"GENEL TOPLAM:",-38} {genelToplam,12:N2} TL");

            // Ödeme yöntemi seçimi (switch-case)
            Console.WriteLine("\nÖdeme Yöntemi: 1-Nakit  2-Kredi/Banka Kartı  3-Kantin Kartı  0-İptal");
            int odemeSecim = GuvenliTamSayiAl("Seçim (0-3): ", 0, 3);
            string odemeTipi = "";

            switch (odemeSecim)
            {
                case 1: odemeTipi = "Nakit"; break;
                case 2: odemeTipi = "Kredi/Banka Kartı"; break;
                case 3: odemeTipi = "Kantin Kartı"; break;
                case 0:
                    Console.WriteLine("Satış kullanıcı tarafından iptal edildi.");
                    return;
            }

            Console.Write("Satışı onaylıyor musunuz? (E/H): ");
            string onay = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (onay != "E")
            {
                Console.WriteLine("Satış onaylanmadığı için iptal edildi.");
                return;
            }

            // Stok düşümü
            for (int i = 0; i < sepetKalemSayisi; i++)
            {
                int uIdx = sepetUrunIndeksleri[i];
                urunStoklari[uIdx] -= sepetAdetleri[i];
            }

            string fisNo = $"FIS{(satisSayisi + 1):D4}";
            satisFisNolari[satisSayisi] = fisNo;
            satisTarihleri[satisSayisi] = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            satisOzeti[satisSayisi] = ozetBuilder.ToString();
            satisOdemeTipleri[satisSayisi] = odemeTipi;
            satisTutarlari[satisSayisi] = genelToplam;
            satisSayisi++;

            Console.WriteLine($"\n[OK] Satış tamamlandı! Fiş No: {fisNo} | Ödeme: {odemeTipi} | Tutar: {genelToplam:N2} TL");

            // Satış sonrası kritik stok (< 5) uyarısı
            for (int i = 0; i < sepetKalemSayisi; i++)
            {
                int uIdx = sepetUrunIndeksleri[i];
                if (urunStoklari[uIdx] < KRITIK_STOK_ESIGI)
                {
                    Console.WriteLine($"[KRİTİK STOK UYARISI] {urunAdlari[uIdx]} stoğu {urunStoklari[uIdx]} adede düştü!");
                }
            }
        }

        static void KritikStokRaporu()
        {
            Console.WriteLine($"--- KRİTİK STOK RAPORU (Eşik: < {KRITIK_STOK_ESIGI} adet) ---");

            string[] uyariMesajlari = new string[urunSayisi];
            int uyariSayisi = 0;

            for (int i = 0; i < urunSayisi; i++)
            {
                if (urunStoklari[i] < KRITIK_STOK_ESIGI)
                {
                    string durum = StokDurumMetniGetir(urunStoklari[i]);
                    uyariMesajlari[uyariSayisi] = $"[{durum,-7}] {urunKodlari[i]} - {urunAdlari[i]} (Kalan: {urunStoklari[i]} adet)";
                    uyariSayisi++;
                }
            }

            if (uyariSayisi == 0)
            {
                Console.WriteLine("Kritik stok seviyesinde ürün bulunmamaktadır.");
                return;
            }

            Array.Resize(ref uyariMesajlari, uyariSayisi);

            // foreach döngüsü ile uyarıların listelenmesi
            foreach (string mesaj in uyariMesajlari)
            {
                Console.WriteLine("  * " + mesaj);
            }

            Console.WriteLine($"\nToplam {uyariSayisi} üründe acil stok takviyesi gereklidir.");
        }

        static decimal KdvHesapla(decimal tutar)
        {
            return tutar * KDV_ORANI;
        }

        static decimal IndirimHesapla(decimal araToplam)
        {
            return (araToplam >= INDIRIM_ALT_LIMIT) ? (araToplam * INDIRIM_ORANI) : 0m;
        }

        static void SatisGecmisiListele()
        {
            Console.WriteLine("--- SATIŞ GEÇMİŞİ ---");
            if (satisSayisi == 0)
            {
                Console.WriteLine("Henüz gerçekleştirilmiş satış bulunmamaktadır.");
                return;
            }

            for (int i = 0; i < satisSayisi; i++)
            {
                Console.WriteLine($"{satisFisNolari[i]} | {satisTarihleri[i]} | {satisOdemeTipleri[i],-17} | {satisTutarlari[i],9:N2} TL");
                Console.WriteLine($"   İçerik: {satisOzeti[i]}");
            }

            decimal toplamCiro = ToplamCiroHesaplaRecursive(satisTutarlari, 0, satisSayisi);
            Console.WriteLine(new string('-', 64));
            Console.WriteLine($"Toplam Satış Adedi: {satisSayisi} | Özyinelemeli Toplam Ciro: {toplamCiro:N2} TL");
        }

        static void FinansalRaporGoster()
        {
            Console.WriteLine("--- FİNANSAL VE ENVANTER RAPORU ---");

            int toplamStokAdedi = 0;
            int kritikSayisi = 0;
            int tukenenSayisi = 0;

            for (int i = 0; i < urunSayisi; i++)
            {
                toplamStokAdedi += urunStoklari[i];

                if (urunStoklari[i] == 0)
                {
                    tukenenSayisi++;
                }
                else if (urunStoklari[i] < KRITIK_STOK_ESIGI)
                {
                    kritikSayisi++;
                }
            }

            // Özyinelemeli (Recursive) metot çağrıları
            decimal toplamEnvanterKdvHaric = ToplamEnvanterDegeriRecursive(urunFiyatlari, urunStoklari, 0, urunSayisi);
            decimal envanterKdv = KdvHesapla(toplamEnvanterKdvHaric);
            decimal toplamEnvanterKdvDahil = toplamEnvanterKdvHaric + envanterKdv;
            decimal toplamCiro = ToplamCiroHesaplaRecursive(satisTutarlari, 0, satisSayisi);

            Console.WriteLine($"  Kayıtlı Ürün Çeşidi                : {urunSayisi}");
            Console.WriteLine($"  Depodaki Toplam Ürün Adedi         : {toplamStokAdedi} adet");
            Console.WriteLine($"  Tükenen Ürün Sayısı (0 adet)       : {tukenenSayisi}");
            Console.WriteLine($"  Kritik Stokta Ürün (1-{KRITIK_STOK_ESIGI - 1} adet)      : {kritikSayisi}");
            Console.WriteLine(new string('-', 56));
            Console.WriteLine($"  Envanter Değeri (KDV Hariç - Rec.) : {toplamEnvanterKdvHaric:N2} TL");
            Console.WriteLine($"  Envanter KDV Tutarı (%{KDV_ORANI * 100:0})          : {envanterKdv:N2} TL");
            Console.WriteLine($"  Envanter Değeri (KDV Dahil)        : {toplamEnvanterKdvDahil:N2} TL");
            Console.WriteLine(new string('-', 56));
            Console.WriteLine($"  Gerçekleşen Satış Adedi            : {satisSayisi}");
            Console.WriteLine($"  Toplam Ciro (KDV Dahil - Rec.)     : {toplamCiro:N2} TL");
        }

        // Özyinelemeli toplam ciro hesabı (Taban durum: indeks >= uzunluk)
        static decimal ToplamCiroHesaplaRecursive(decimal[] tutarlar, int indeks, int uzunluk)
        {
            if (indeks >= uzunluk)
            {
                return 0m;
            }

            return tutarlar[indeks] + ToplamCiroHesaplaRecursive(tutarlar, indeks + 1, uzunluk);
        }

        // Özyinelemeli toplam envanter değeri hesabı (fiyat * stok)
        static decimal ToplamEnvanterDegeriRecursive(decimal[] fiyatlar, int[] stoklar, int indeks, int uzunluk)
        {
            if (indeks >= uzunluk)
            {
                return 0m;
            }

            decimal satirDegeri = fiyatlar[indeks] * stoklar[indeks];
            return satirDegeri + ToplamEnvanterDegeriRecursive(fiyatlar, stoklar, indeks + 1, uzunluk);
        }
    }
}
