# Kantin Stok ve Satış Takip Sistemi - Algoritma ve Akış Diyagramı

## Genel Uygulama Akışı

```mermaid
flowchart TD
    A([Başla]) --> B[Varsayılan ürünleri yükle]
    B --> C[Ana menüyü göster]
    C --> D{Seçim 0-6 arasında mı?}
    D -- Hayır --> C
    D -- Evet --> E{Menü seçimi}

    E -- "1: Ürünleri listele" --> F[Ürün listesini göster]
    E -- "2: Ürün ara" --> G[Kod veya ada göre ara]
    E -- "3: Sepet satışı" --> H[Satış akışını çalıştır]
    E -- "4: Kritik stok raporu" --> I[Stoku 5'in altında olan ürünleri göster]
    E -- "5: Satış geçmişi" --> J[Satışları ve toplam ciroyu göster]
    E -- "6: Finansal rapor" --> K[Envanter ve ciro raporunu göster]
    E -- "0: Çıkış" --> L([Uygulamayı kapat])

    F --> M[Ana menüye dönmek için Enter]
    G --> M
    H --> M
    I --> M
    J --> M
    K --> M
    M --> C
```

## Sepet Satışı Akışı

```mermaid
flowchart TD
    A([Sepet satışı başlar]) --> B{Satış kayıt kapasitesi dolu mu?}
    B -- Evet --> X[Satış yapılamaz]
    B -- Hayır --> C[Ürünleri listele ve ürün kodunu al]

    C --> D{Kod 0 mı?}
    D -- Evet --> E{Sepet boş mu?}
    D -- Hayır --> F{Ürün kodu bulundu mu?}

    F -- Hayır --> C
    F -- Evet --> G{Ürünün stoğu var mı?}
    G -- Hayır --> C
    G -- Evet --> H[Sepetteki adetleri dikkate alarak alınabilir adedi hesapla]
    H --> I[Geçerli adedi al ve ürünü sepete ekle]
    I --> J{Başka ürün eklensin mi?}
    J -- Evet --> C
    J -- Hayır --> E

    E -- Evet --> Y[Satışı iptal et]
    E -- Hayır --> K[Ara toplamı hesapla]
    K --> L{Ara toplam 100 TL veya üzeri mi?}
    L -- Evet --> M[%10 indirim uygula]
    L -- Hayır --> N[İndirim uygulama]
    M --> O[İndirimli tutara %10 KDV ekle]
    N --> O

    O --> P{Ödeme yöntemi seçimi}
    P -- "0: İptal" --> Y
    P -- "1: Nakit, 2: Kart, 3: Kantin kartı" --> Q{Satış onaylandı mı?}
    Q -- Hayır --> Y
    Q -- Evet --> R[Sepetteki ürünlerin stoklarını düşür]
    R --> S[Fiş ve satış kaydını oluştur]
    S --> T{Satış sonrası stok 5'in altında olan ürün var mı?}
    T -- Evet --> U[Kritik stok uyarısı göster]
    T -- Hayır --> V([Satış tamamlandı])
    U --> V
```

## Raporlama Akışları

- **Kritik stok raporu:** Ürünler taranır; stoğu 5 adetten az olanlar listelenir.
- **Satış geçmişi:** Satış kayıtları gösterilir ve toplam ciro özyinelemeli olarak hesaplanır.
- **Finansal rapor:** Toplam stok, tükenen ve kritik stoktaki ürün sayıları hesaplanır. Envanter değeri ve toplam ciro özyinelemeli olarak hesaplanır.
