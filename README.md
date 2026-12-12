# YMH219-Translator

Çok Dilli Sözlük ve Çeviri Uygulaması. Kullanıcı kaynak ve hedef dili seçip metin girer; uygulama metni internet üzerindeki bir çeviri servisine asenkron olarak gönderir ve sonucu arayüzü dondurmadan gösterir.

Bu proje, Nesne Tabanlı Programlama (YMH 219) dersi ek ödevi kapsamında hazırlanmıştır.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- HttpClient (async / await ile asenkron istek)
- System.Text.Json (JSON çözümleme)
- Harici NuGet paketi kullanılmamıştır.

## Kullanılan API

Uygulamada **MyMemory Translation API** kullanılmıştır:

`https://api.mymemory.translated.net/get?q=METIN&langpair=tr|en`

Bu API ücretsizdir ve **API anahtarı gerektirmez**. Bu nedenle kaynak kodda veya repoda herhangi bir gizli anahtar bulunmamaktadır.

## Kurulum ve Çalıştırma

1. Repoyu klonlayın:
   `git clone https://github.com/MeryemAbd9/YMH219-Translator.git`
2. `YMH219-Translator.slnx` dosyasını Visual Studio ile açın.
3. `F5` tuşuna basarak uygulamayı çalıştırın.
4. Çeviri için internet bağlantısı gereklidir.

## Özellikler

- Kaynak ve hedef dil seçimi (10 hazır dil: Türkçe, İngilizce, Arapça, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Japonca, Çince)
- Asenkron çeviri: istek sırasında arayüz donmaz
- Dilleri tek tuşla yer değiştirme (⇄)
- Karakter sayacı (en fazla 500 karakter)
- `Ctrl + Enter` ile hızlı çeviri
- Çeviriyi panoya kopyalama
- Çeviri geçmişi listesi (çift tıklayınca eski çeviri geri yüklenir)
- Geçmişi `.txt` dosyasına kaydetme
- Hata yönetimi: internet yokken, servis hata verdiğinde veya günlük limit dolduğunda anlaşılır mesaj gösterilir, uygulama çökmez

## Proje Yapısı

| Dosya | Açıklama |
|-------|----------|
| `CeviriServisi.cs` | API isteğini gönderen ve JSON cevabını çözen servis sınıfı |
| `Dil.cs` | Dil bilgisi (kod ve ad) ve hazır dil listesi |
| `CeviriKaydi.cs` | Geçmişteki tek bir çeviri kaydı |
| `Tema.cs` | Renkler, yazı tipleri ve hazır kontrol oluşturucuları |
| `YuvarlakButon.cs` | Köşeleri yuvarlak özel buton |
| `Form1.cs` | Ana pencere ve kullanıcı etkileşimleri |

## Ekran Görüntüleri

Başarılı çeviri ve çeviri geçmişi:

![Başarılı çeviri](screenshots/ekran1.png)

İnternet bağlantısı yokken gösterilen hata mesajı:

![Bağlantı hatası](screenshots/ekran2.png)

## Bilinen Sınırlamalar

- MyMemory servisi tek istekte en fazla 500 karakter kabul eder.
- Ücretsiz kullanımda günlük çeviri limiti vardır; limit dolunca uygulama uyarı mesajı gösterir.
- Çeviri kalitesi servise bağlıdır; uzun ve karmaşık cümlelerde hatalı çeviri olabilir.
- Otomatik dil algılama yoktur, kaynak dil kullanıcı tarafından seçilmelidir.
- Çeviri geçmişi uygulama kapanınca silinir (kalıcı olması için "Kaydet" ile dosyaya kaydedilmelidir).

## Geliştirici

- **Ad Soyad:** Meryem Abdurrahman
- **Öğrenci No:** 250541605