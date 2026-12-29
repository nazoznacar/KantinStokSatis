# Kantin Stok ve Satış Takip Sistemi

## Genel Uygulama Akışı

```mermaid
flowchart TD
    A([Başla]) --> B[Varsayılan ürünleri yükle]
    B --> C[Ana menüyü göster]
    C --> D{Seçim 0-6 arasında mı?}
    D -- Hayır --> C
    D -- Evet --> E{Menü seçimi}

    E -- "0: Çıkış" --> F([Uygulamayı kapat])
    E -- "1: Ürünleri listele" --> G[Ürün listesini göster]
    E -- "2: Ürün ara" --> H[Kod veya ada göre ara]
    E -- "3: Sepet satışı" --> I[Sepet satışı akışı]
    E -- "4: Kritik stok raporu" --> J[Kritik stok raporunu göster]
    E -- "5: Satış geçmişi" --> K[Satış geçmişini ve ciroyu göster]
    E -- "6: Finansal rapor" --> L[Envanter ve ciro raporunu göster]

    G --> M[Ana menüye dönmek için Enter]
    H --> M
    I --> M
    J --> M
    K --> M
    L --> M
    M --> C
```

## Sepet Satışı Akışı

```mermaid
flowchart TD
    A([Satış başlar]) --> B{Satış kayıt kapasitesi dolu mu?}
    B -- Evet --> C[Satış yapılamaz]
    C --> Z([Bitiş])
    B -- Hayır --> D[Ürünleri listele ve ürün kodunu al]

    D --> E{Kod 0 mı?}
    E -- Evet --> F{Sepet boş mu?}
    F -- Evet --> G[Satışı iptal et]
    G --> Z
    F -- Hayır --> H[Ara toplamı hesapla]

    E -- Hayır --> I{Ürün kodu bulundu mu?}
    I -- Hayır --> J[Ürün bulunamadı mesajı]
    J --> D
    I -- Evet --> K{Ürünün stoğu var mı?}
    K -- Hayır --> L[Stokta yok mesajı]
    L --> D
    K -- Evet --> M[Sepetteki miktarı dikkate alarak alınabilir adedi hesapla]
    M --> N[Adedi al ve ürünü sepete ekle]
    N --> O{Başka ürün eklensin mi?}
    O -- Evet --> D
    O -- Hayır --> F

    H --> P{Ara toplam 100 TL veya üzeri mi?}
    P -- Evet --> Q["%10 indirim uygula"]
    P -- Hayır --> R[İndirim uygulama]
    Q --> S["İndirimli tutara %10 KDV ekle"]
    R --> S

    S --> T{Ödeme yöntemi}
    T -- "0: İptal" --> G
    T -- "1: Nakit" --> U{Satış onaylandı mı?}
    T -- "2: Kart" --> U
    T -- "3: Kantin kartı" --> U
    U -- Hayır --> G
    U -- Evet --> V[Sepetteki ürünlerin stoklarını düş]
    V --> W[Fiş ve satış kaydını oluştur]
    W --> X{Satılan ürünlerden birinin stoğu 5'in altında mı?}
    X -- Evet --> Y[Kritik stok uyarısı göster]
    Y --> Z
    X -- Hayır --> Z
```

## Raporlama Akışları

- **Kritik stok raporu:** Stoğu 5 adetten az olan ürünleri listeler.
- **Satış geçmişi:** Satış kayıtlarını gösterir ve toplam ciroyu özyinelemeli olarak hesaplar.
- **Finansal rapor:** Toplam stok, tükenen ve kritik stoktaki ürün sayılarını; envanter değerini ve toplam ciroyu hesaplar.
