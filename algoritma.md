# Kantin Stok ve Satış Takip Sistemi - Algoritma ve Akış Diyagramı

> Metin tabanlı akış gösterimi. Mermaid veya özel bir görüntüleyici gerektirmez.

## Genel Uygulama Akışı

```text
[1 BASLA] -> [2 Varsayilan urunleri yukle] -> [3 Ana menuyu goster]
                                                       |
                                                       v
                                            [4 Secimi kontrol et]
                                               |             |
                                    Gecersiz  |             | Gecerli
                                    +----------+             v
                                    |              [5 Menu secimini yonlendir]
                                    |                |   |   |   |   |   |   |
                                    |                |   |   |   |   |   |   +-- 0
                                    |                |   |   |   |   |   |       v
                                    |                |   |   |   |   |   |  [12 Uygulamayi kapat]
                                    |                |   |   |   |   |   |
                                    |                |   |   |   |   |   +-- 6 --> [11 Finansal rapor]
                                    |                |   |   |   |   +------ 5 --> [10 Satis gecmisi]
                                    |                |   |   |   +---------- 4 --> [9 Kritik stok raporu]
                                    |                |   |   +-------------- 3 --> [8 Sepet satisi]
                                    |                |   +------------------ 2 --> [7 Urun ara]
                                    |                +---------------------- 1 --> [6 Urunleri listele]
                                    |                                             |
                                    +----> [3 Ana menuyu goster] <----------------+
                                                                                 |
                                                        [Secilen islemi yap] <---+
                                                               |
                                                               v
                                                     [Enter tusuna bas]
                                                               |
                                                               +----> [3 Ana menuyu goster]
```

## Sepet Satışı Akışı

```text
[1 Basla] -> [2 Satis kapasitesi dolu mu?]
[2] -- Evet --> [3 Satis yapilamaz] -> [BITIR]
[2] -- Hayir --> [4 Urunleri listele ve kod al]
[4] -> [5 Girilen kod 0 mi?]
[5] -- Hayir --> [6 Urun kodu bulundu mu?]
[6] -- Hayir --> [9 Hatayi goster] -> [4]
[6] -- Evet --> [7 Urunun stogu var mi?]
[7] -- Hayir --> [9 Hatayi goster] -> [4]
[7] -- Evet --> [10 Alinabilir adedi hesapla]
[10] -> [11 Adedi sepete ekle] -> [12 Baska urun eklensin mi?]
[12] -- Evet --> [4]
[12] -- Hayir --> [5]
[5] -- Evet --> [8 Sepet bos mu?]
[8] -- Evet --> [13 Satisi iptal et] -> [BITIR]
[8] -- Hayir --> [14 Ara toplami hesapla] -> [15 Ara toplam >= 100 TL mi?]
[15] -- Evet --> [16 %10 indirim uygula] -> [17 Indirimli tutara %10 KDV ekle]
[15] -- Hayir --> [17]
[17] -> [18 Odeme yontemini sec]
[18] -- 0: Iptal --> [13]
[18] -- 1-3: Odeme yontemi --> [19 Satis onaylandi mi?]
[19] -- Hayir --> [13]
[19] -- Evet --> [20 Stoklari dus] -> [21 Fis ve satis kaydini olustur]
[21] -> [22 Satilan urunun stogu 5'in altinda mi?]
[22] -- Evet --> [23 Kritik stok uyarisi] -> [BITIR]
[22] -- Hayir --> [BITIR]
```

## Raporlama Akışları

- **Ürün arama:** Kod veya ürün adından aranan metinle eşleşen ürünler listelenir.
- **Kritik stok raporu:** Ürünler taranır; stoğu 5 adetten az olanlar listelenir.
- **Satış geçmişi:** Satış kayıtları gösterilir ve toplam ciro özyinelemeli olarak hesaplanır.
- **Finansal rapor:** Toplam stok, tükenen ve kritik stoktaki ürün sayıları hesaplanır. Envanter değeri ve toplam ciro özyinelemeli olarak hesaplanır.
