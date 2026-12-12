using System.Drawing.Drawing2D;

namespace YMH219_Translator
{
    // Uygulamanın tüm renkleri, yazı tipleri ve hazır kontrol oluşturucuları
    public static class Tema
    {
        // ---- Renkler (Turkuaz tema) ----
        public static readonly Color Arkaplan = Color.FromArgb(236, 253, 248); // #ECFDF8
        public static readonly Color Ana = Color.FromArgb(15, 118, 110);       // #0F766E
        public static readonly Color Vurgu = Color.FromArgb(20, 184, 166);     // #14B8A6
        public static readonly Color Koyu = Color.FromArgb(19, 78, 74);        // #134E4A
        public static readonly Color KartRengi = Color.White;
        public static readonly Color Gri = Color.FromArgb(100, 116, 139);
        public static readonly Color Basari = Color.FromArgb(21, 128, 61);
        public static readonly Color Hata = Color.FromArgb(185, 28, 28);

        // ---- Yazı tipleri ----
        public static readonly Font BaslikFont = new Font("Segoe UI", 16f, FontStyle.Bold);
        public static readonly Font YaziFont = new Font("Segoe UI", 10f);
        public static readonly Font KalinFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font KucukFont = new Font("Segoe UI", 9f);
        public static readonly Font MetinFont = new Font("Segoe UI", 11f);

        // Hazır etiket (Label)
        public static Label Etiket(string yazi, int x, int y, Font? font = null, Color? renk = null)
        {
            return new Label
            {
                Text = yazi,
                Location = new Point(x, y),
                AutoSize = true,
                Font = font ?? YaziFont,
                ForeColor = renk ?? Koyu,
                BackColor = Color.Transparent
            };
        }

        // Beyaz, köşeleri yuvarlak kart (Panel)
        public static Panel Kutu(int x, int y, int genislik, int yukseklik)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(genislik, yukseklik),
                BackColor = KartRengi
            };
            Yuvarlat(panel, 14);
            return panel;
        }

        // Hazır yuvarlak buton
        public static YuvarlakButon Buton(string yazi, int x, int y, int genislik, int yukseklik, Color? renk = null)
        {
            return new YuvarlakButon
            {
                Text = yazi,
                Location = new Point(x, y),
                Size = new Size(genislik, yukseklik),
                BackColor = renk ?? Ana,
                ForeColor = Color.White,
                Font = KalinFont
            };
        }

        // Kenarlıksız, çok satırlı yazı kutusu
        public static TextBox YaziKutusu(int x, int y, int genislik, int yukseklik)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(genislik, yukseklik),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.None,
                Font = MetinFont,
                ForeColor = Koyu,
                BackColor = KartRengi
            };
        }

        // Durum etiketine renkli mesaj yazar
        public static void DurumGoster(Label etiket, string mesaj, Color renk)
        {
            etiket.Text = mesaj;
            etiket.ForeColor = renk;
        }

        // Bir kontrolün köşelerini yuvarlatır
        public static void Yuvarlat(Control kontrol, int yaricap)
        {
            GraphicsPath yol = new GraphicsPath();
            int d = yaricap * 2;
            yol.AddArc(0, 0, d, d, 180, 90);
            yol.AddArc(kontrol.Width - d, 0, d, d, 270, 90);
            yol.AddArc(kontrol.Width - d, kontrol.Height - d, d, d, 0, 90);
            yol.AddArc(0, kontrol.Height - d, d, d, 90, 90);
            yol.CloseFigure();
            kontrol.Region = new Region(yol);
        }
    }
}