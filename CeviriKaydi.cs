namespace YMH219_Translator
{
    // Geçmişteki tek bir çeviri kaydı
    public class CeviriKaydi
    {
        public Dil Kaynak { get; }
        public Dil Hedef { get; }
        public string Metin { get; }
        public string Ceviri { get; }
        public DateTime Zaman { get; }

        public CeviriKaydi(Dil kaynak, Dil hedef, string metin, string ceviri)
        {
            Kaynak = kaynak;
            Hedef = hedef;
            Metin = metin;
            Ceviri = ceviri;
            Zaman = DateTime.Now;
        }

        // Satır sonlarını boşluğa çevirir (liste tek satır gösterir)
        private static string TekSatir(string yazi)
        {
            return yazi.Replace("\r\n", " ").Replace("\n", " ");
        }

        // Geçmiş listesinde görünen yazı
        public override string ToString()
        {
            return $"{Kaynak.Kod.ToUpperInvariant()}→{Hedef.Kod.ToUpperInvariant()}  " +
                   $"{TekSatir(Metin)} → {TekSatir(Ceviri)}";
        }

        // Dosyaya kaydedilecek satır
        public string DosyaSatiri()
        {
            return $"[{Zaman:dd.MM.yyyy HH:mm}] {Kaynak.Ad} → {Hedef.Ad}: " +
                   $"{TekSatir(Metin)} => {TekSatir(Ceviri)}";
        }
    }
}