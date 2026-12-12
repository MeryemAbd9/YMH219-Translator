namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi servis = new CeviriServisi();
        private bool ceviriYapiliyor = false;

        private ComboBox cmbKaynak = null!;
        private ComboBox cmbHedef = null!;
        private TextBox txtGiris = null!;
        private TextBox txtCikis = null!;
        private Label lblSayac = null!;
        private Label lblDurum = null!;
        private ListBox lstGecmis = null!;
        private YuvarlakButon btnCevir = null!;

        private const string VarsayilanDurum = "Metni yazıp Çevir'e basın (Ctrl+Enter).";

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
        }

        // ================= ARAYÜZ =================
        private void ArayuzuOlustur()
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = "YMH219 Translator";
            ClientSize = new Size(980, 610);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.Arkaplan;
            Font = Tema.YaziFont;

            // Başlık
            Controls.Add(Tema.Etiket("Çeviri Uygulaması", 28, 16, Tema.BaslikFont, Tema.Ana));
            Controls.Add(Tema.Etiket("MyMemory API ile çok dilli çeviri", 30, 52, Tema.KucukFont, Tema.Gri));

            // ---- Dil seçimi ----
            Controls.Add(Tema.Etiket("Kaynak dil", 30, 80, Tema.KucukFont, Tema.Gri));
            Controls.Add(Tema.Etiket("Hedef dil", 380, 80, Tema.KucukFont, Tema.Gri));

            cmbKaynak = DilKutusu(30, 102);
            cmbHedef = DilKutusu(380, 102);
            cmbKaynak.SelectedIndex = 0; // Türkçe
            cmbHedef.SelectedIndex = 1;  // İngilizce
            Controls.Add(cmbKaynak);
            Controls.Add(cmbHedef);

            YuvarlakButon btnDegistir = Tema.Buton("⇄", 312, 100, 56, 36, Tema.Vurgu);
            btnDegistir.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            btnDegistir.Click += (s, e) => DilleriDegistir();
            Controls.Add(btnDegistir);

            // ---- Giriş kartı ----
            Panel girisKarti = Tema.Kutu(30, 150, 620, 150);
            txtGiris = Tema.YaziKutusu(15, 12, 590, 100);
            txtGiris.TextChanged += (s, e) => SayaciGuncelle();
            txtGiris.KeyDown += GirisTusBasildi;
            lblSayac = Tema.Etiket($"0 / {CeviriServisi.MaksimumKarakter}", 15, 120, Tema.KucukFont, Tema.Gri);
            girisKarti.Controls.Add(txtGiris);
            girisKarti.Controls.Add(lblSayac);
            Controls.Add(girisKarti);

            // ---- Butonlar ----
            btnCevir = Tema.Buton("Çevir", 30, 315, 170, 42);
            // Windows öneri çubuğu ilk tıklamayı yutmasın diye MouseDown kullanıyoruz
            btnCevir.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                btnCevir.Focus();
                BeginInvoke(new Action(Cevir));
            };
            Controls.Add(btnCevir);

            YuvarlakButon btnTemizle = Tema.Buton("Temizle", 215, 315, 120, 42, Tema.Gri);
            btnTemizle.Click += (s, e) => Temizle();
            Controls.Add(btnTemizle);

            // ---- Durum etiketi ----
            lblDurum = Tema.Etiket(VarsayilanDurum, 30, 366, Tema.YaziFont, Tema.Gri);
            lblDurum.AutoSize = false;
            lblDurum.Size = new Size(620, 26);
            lblDurum.AutoEllipsis = true;
            Controls.Add(lblDurum);

            // ---- Çıkış kartı ----
            Panel cikisKarti = Tema.Kutu(30, 395, 620, 140);
            txtCikis = Tema.YaziKutusu(15, 12, 590, 116);
            txtCikis.ReadOnly = true;
            txtCikis.BackColor = Color.White;
            txtCikis.ForeColor = Tema.Ana;
            cikisKarti.Controls.Add(txtCikis);
            Controls.Add(cikisKarti);

            YuvarlakButon btnKopyala = Tema.Buton("Kopyala", 30, 550, 150, 40, Tema.Vurgu);
            btnKopyala.Click += (s, e) => Kopyala();
            Controls.Add(btnKopyala);

            // ---- Geçmiş (sağ taraf) ----
            Controls.Add(Tema.Etiket("Çeviri geçmişi", 680, 80, Tema.KalinFont, Tema.Koyu));

            Panel gecmisKarti = Tema.Kutu(680, 105, 270, 430);
            lstGecmis = new ListBox
            {
                Location = new Point(10, 10),
                Size = new Size(250, 410),
                BorderStyle = BorderStyle.None,
                Font = Tema.YaziFont,
                BackColor = Color.White,
                ForeColor = Tema.Koyu,
                IntegralHeight = false,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 28
            };
            lstGecmis.DrawItem += GecmisCiz;
            lstGecmis.DoubleClick += GecmistenYukle;
            gecmisKarti.Controls.Add(lstGecmis);
            Controls.Add(gecmisKarti);

            YuvarlakButon btnKaydet = Tema.Buton("Kaydet", 680, 550, 130, 40);
            btnKaydet.Click += (s, e) => GecmisiKaydet();
            Controls.Add(btnKaydet);

            YuvarlakButon btnSil = Tema.Buton("Sil", 820, 550, 130, 40, Tema.Gri);
            btnSil.Click += (s, e) => GecmisiSil();
            Controls.Add(btnSil);
        }

        // Dil seçme kutusu oluşturur ve dilleri doldurur
        private static ComboBox DilKutusu(int x, int y)
        {
            ComboBox kutu = new ComboBox
            {
                Location = new Point(x, y),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = Tema.MetinFont,
                BackColor = Color.White,
                ForeColor = Tema.Koyu
            };
            kutu.Items.AddRange(Dil.TumDiller().ToArray());
            return kutu;
        }

        // ================= ÇEVİRİ =================
        private async void Cevir()
        {
            if (ceviriYapiliyor) return; // Aynı anda iki istek gönderilmesin

            if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef)
                return;

            ceviriYapiliyor = true;
            btnCevir.Enabled = false;
            btnCevir.Text = "Çevriliyor...";
            Tema.DurumGoster(lblDurum, "Çeviri yapılıyor, lütfen bekleyin...", Tema.Gri);

            try
            {
                string metin = txtGiris.Text.Trim();
                string sonuc = await servis.CevirAsync(metin, kaynak, hedef);

                txtCikis.Text = sonuc;
                Tema.DurumGoster(lblDurum, "Çeviri tamamlandı.", Tema.Basari);

                // Geçmişe en üste ekle
                lstGecmis.Items.Insert(0, new CeviriKaydi(kaynak, hedef, metin, sonuc));
            }
            catch (CeviriHatasi ex)
            {
                // Bizim anlaşılır hata mesajlarımız
                txtCikis.Clear();
                Tema.DurumGoster(lblDurum, ex.Message, Tema.Hata);
            }
            catch (Exception ex)
            {
                // Beklenmeyen bir durum olsa bile uygulama çökmesin
                txtCikis.Clear();
                Tema.DurumGoster(lblDurum, "Beklenmeyen bir hata oluştu: " + ex.Message, Tema.Hata);
            }
            finally
            {
                ceviriYapiliyor = false;
                btnCevir.Enabled = true;
                btnCevir.Text = "Çevir";
            }
        }

        // Ctrl + Enter ile çeviri
        private void GirisTusBasildi(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Cevir();
            }
        }

        // Kaynak ve hedef dili yer değiştirir
        private void DilleriDegistir()
        {
            int eskiKaynak = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = eskiKaynak;

            // Çeviri varsa, onu yeni giriş metni yap
            if (txtCikis.Text.Length > 0)
            {
                txtGiris.Text = txtCikis.Text;
                txtCikis.Clear();
            }
        }

        // Karakter sayacını günceller
        private void SayaciGuncelle()
        {
            int uzunluk = txtGiris.Text.Length;
            lblSayac.Text = $"{uzunluk} / {CeviriServisi.MaksimumKarakter}";
            lblSayac.ForeColor = uzunluk > CeviriServisi.MaksimumKarakter ? Tema.Hata : Tema.Gri;
        }

        private void Temizle()
        {
            txtGiris.Clear();
            txtCikis.Clear();
            Tema.DurumGoster(lblDurum, VarsayilanDurum, Tema.Gri);
            txtGiris.Focus();
        }

        private void Kopyala()
        {
            if (string.IsNullOrEmpty(txtCikis.Text))
            {
                Tema.DurumGoster(lblDurum, "Kopyalanacak bir çeviri yok.", Tema.Hata);
                return;
            }
            Clipboard.SetText(txtCikis.Text);
            Tema.DurumGoster(lblDurum, "Çeviri panoya kopyalandı.", Tema.Basari);
        }

        // ================= GEÇMİŞ =================

        // Geçmiş satırlarını turkuaz seçim rengiyle çizer
        private void GecmisCiz(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using SolidBrush arkaFirca = new SolidBrush(secili ? Tema.Arkaplan : Color.White);
            e.Graphics.FillRectangle(arkaFirca, e.Bounds);

            string yazi = lstGecmis.Items[e.Index].ToString() ?? "";
            Rectangle alan = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, yazi, lstGecmis.Font, alan,
                secili ? Tema.Ana : Tema.Koyu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        // Geçmişteki kayda çift tıklanınca geri yükler
        private void GecmistenYukle(object? sender, EventArgs e)
        {
            if (lstGecmis.SelectedItem is not CeviriKaydi kayit) return;

            DilSec(cmbKaynak, kayit.Kaynak.Kod);
            DilSec(cmbHedef, kayit.Hedef.Kod);
            txtGiris.Text = kayit.Metin;
            txtCikis.Text = kayit.Ceviri;
            Tema.DurumGoster(lblDurum, "Geçmişten yüklendi.", Tema.Gri);
        }

        // ComboBox içinde koduna göre dili seçer
        private static void DilSec(ComboBox kutu, string kod)
        {
            for (int i = 0; i < kutu.Items.Count; i++)
            {
                if (kutu.Items[i] is Dil dil && dil.Kod == kod)
                {
                    kutu.SelectedIndex = i;
                    return;
                }
            }
        }

        // Geçmişi .txt dosyasına kaydeder
        private void GecmisiKaydet()
        {
            if (lstGecmis.Items.Count == 0)
            {
                Tema.DurumGoster(lblDurum, "Kaydedilecek geçmiş yok.", Tema.Hata);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                List<string> satirlar = new List<string>();
                foreach (CeviriKaydi kayit in lstGecmis.Items)
                    satirlar.Add(kayit.DosyaSatiri());

                File.WriteAllLines(dialog.FileName, satirlar);
                Tema.DurumGoster(lblDurum, "Geçmiş kaydedildi: " + Path.GetFileName(dialog.FileName), Tema.Basari);
            }
            catch (Exception ex)
            {
                Tema.DurumGoster(lblDurum, "Dosya kaydedilemedi: " + ex.Message, Tema.Hata);
            }
        }

        private void GecmisiSil()
        {
            if (lstGecmis.Items.Count == 0) return;

            DialogResult cevap = MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Geçmişi sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                lstGecmis.Items.Clear();
                Tema.DurumGoster(lblDurum, "Geçmiş silindi.", Tema.Gri);
            }
        }

        // Form kapanırken HttpClient'ı serbest bırak
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            servis.Dispose();
            base.OnFormClosed(e);
        }
    }
}