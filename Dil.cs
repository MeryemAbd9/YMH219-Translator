namespace YMH219_Translator
{
    // Bir dili temsil eder: kod (API için) ve ad (ekranda görünen)
    public class Dil
    {
        public string Kod { get; }
        public string Ad { get; }

        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        // ComboBox içinde dilin adı görünsün diye
        public override string ToString() => Ad;

        // Hazır dil listesi
        public static List<Dil> TumDiller()
        {
            return new List<Dil>
            {
                new Dil("tr", "Türkçe"),
                new Dil("en", "İngilizce"),
                new Dil("ar", "Arapça"),
                new Dil("de", "Almanca"),
                new Dil("fr", "Fransızca"),
                new Dil("es", "İspanyolca"),
                new Dil("it", "İtalyanca"),
                new Dil("ru", "Rusça"),
                new Dil("ja", "Japonca"),
                new Dil("zh-CN", "Çince")
            };
        }
    }
}