using System.Net;
using System.Text.Json;

namespace YMH219_Translator
{
    // Kullanıcıya gösterilecek anlaşılır hata mesajları için özel hata sınıfı
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj) : base(mesaj) { }
    }

    // MyMemory API ile çeviri yapan servis sınıfı (API anahtarı gerekmez)
    public class CeviriServisi : IDisposable
    {
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";
        public const int MaksimumKarakter = 500;

        private readonly HttpClient istemci;

        public CeviriServisi()
        {
            istemci = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        }

        // Metni kaynak dilden hedef dile çevirir (asenkron)
        public async Task<string> CevirAsync(string metin, Dil kaynak, Dil hedef)
        {
            metin = metin.Trim();

            // 1) Girdi kontrolleri
            if (metin.Length == 0)
                throw new CeviriHatasi("Lütfen çevrilecek bir metin yazın.");
            if (metin.Length > MaksimumKarakter)
                throw new CeviriHatasi($"Metin en fazla {MaksimumKarakter} karakter olabilir.");
            if (kaynak.Kod == hedef.Kod)
                throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

            // 2) İstek adresini oluştur
            string adres = $"{ApiAdresi}?q={Uri.EscapeDataString(metin)}" +
                           $"&langpair={Uri.EscapeDataString(kaynak.Kod + "|" + hedef.Kod)}";

            // 3) İsteği gönder
            string json;
            try
            {
                HttpResponseMessage yanit = await istemci.GetAsync(adres);

                if (!yanit.IsSuccessStatusCode)
                    throw new CeviriHatasi($"Çeviri servisi hata verdi (kod: {(int)yanit.StatusCode}). Daha sonra tekrar deneyin.");

                json = await yanit.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException)
            {
                throw new CeviriHatasi("İnternet bağlantısı yok veya çeviri servisine ulaşılamıyor.");
            }
            catch (TaskCanceledException)
            {
                throw new CeviriHatasi("Servis zamanında yanıt vermedi (zaman aşımı).");
            }

            // 4) JSON cevabını çöz
            return JsonCoz(json);
        }

        // Gelen JSON içinden çeviriyi çıkarır
        private static string JsonCoz(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                JsonElement kok = belge.RootElement;

                // responseStatus bazen sayı, bazen yazı olarak gelir
                int durum = 200;
                if (kok.TryGetProperty("responseStatus", out JsonElement d))
                {
                    if (d.ValueKind == JsonValueKind.Number)
                        durum = d.GetInt32();
                    else if (d.ValueKind == JsonValueKind.String)
                        int.TryParse(d.GetString(), out durum);
                }

                if (durum != 200)
                {
                    string detay = kok.TryGetProperty("responseDetails", out JsonElement det) ? det.ToString() : "";
                    throw new CeviriHatasi("Çeviri yapılamadı. " + detay);
                }

                string? ceviri = kok.GetProperty("responseData")
                                    .GetProperty("translatedText")
                                    .GetString();

                if (string.IsNullOrWhiteSpace(ceviri))
                    throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");

                // Günlük ücretsiz limit dolunca servis uyarıyı çeviri gibi gönderir
                if (ceviri.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                    throw new CeviriHatasi("Günlük ücretsiz çeviri limiti doldu. Yarın tekrar deneyin.");

                // &#39; gibi HTML kodlarını normal karaktere çevir
                return WebUtility.HtmlDecode(ceviri);
            }
            catch (JsonException)
            {
                throw new CeviriHatasi("Servisten gelen yanıt okunamadı.");
            }
            catch (KeyNotFoundException)
            {
                throw new CeviriHatasi("Servisten beklenmeyen bir yanıt geldi.");
            }
        }

        public void Dispose()
        {
            istemci.Dispose();
        }
    }
}