using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace YMH219_Chatbot
{
    // Mesaj balonlarını, karşılama ekranını ve "Pixi düşünüyor" animasyonunu çizen alan
    public class SohbetAlani : Control
    {
        // Ekrandaki tek bir balonun konumu
        private class Balon
        {
            public Mesaj Mesaj = null!;
            public string Metin = "";
            public RectangleF Alan;
            public Rectangle MetinAlani;
        }

        private const int Kenar = 28;
        private const int IcBosluk = 14;
        private const int DikeyBosluk = 10;
        private const int Aralik = 14;
        private const int ZamanYuksekligi = 18;
        private const int AvatarAlani = 36;
        private const TextFormatFlags Bicim =
            TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;

        private Sohbet? sohbet;
        private readonly List<Balon> balonlar = new List<Balon>();
        private float toplamYukseklik;
        private float kaydirma;
        private bool dusunuyor;
        private float aci;
        private int kopyalananIndex = -1;

        private readonly System.Windows.Forms.Timer animasyon;
        private readonly System.Windows.Forms.Timer kopyaZamanlayici;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string KullaniciAdi { get; set; } = "Meryem";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Dusunuyor
        {
            get => dusunuyor;
            set
            {
                dusunuyor = value;
                Yenile();
            }
        }

        public SohbetAlani()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Tema.Normal;

            // Küre animasyonu (düşünürken hızlı, karşılamada yavaş döner)
            animasyon = new System.Windows.Forms.Timer { Interval = 33 };
            animasyon.Tick += (s, e) =>
            {
                aci = (aci + (dusunuyor ? 4f : 0.6f)) % 360f;
                Invalidate();
            };

            // "Kopyalandı" yazısını bir süre sonra kaldırır
            kopyaZamanlayici = new System.Windows.Forms.Timer { Interval = 1500 };
            kopyaZamanlayici.Tick += (s, e) =>
            {
                kopyaZamanlayici.Stop();
                kopyalananIndex = -1;
                Invalidate();
            };

            AnimasyonuAyarla();
        }

        // ================= DIŞARIDAN KULLANILANLAR =================

        public void SohbetiGoster(Sohbet? yeniSohbet)
        {
            sohbet = yeniSohbet;
            Yenile();
        }

        // Yeni mesaj eklenince çağrılır: düzeni hesaplar ve en alta kaydırır
        public void Yenile()
        {
            DuzeniHesapla();
            kaydirma = MaksKaydirma;
            AnimasyonuAyarla();
            Invalidate();
        }

        // ================= DÜZEN =================

        private bool BosMu => sohbet == null || sohbet.BosMu;

        private float MaksKaydirma => Math.Max(0, toplamYukseklik - Height);

        private void AnimasyonuAyarla()
        {
            animasyon.Enabled = BosMu || dusunuyor;
        }

        private void DuzeniHesapla()
        {
            balonlar.Clear();
            float y = Kenar;

            if (sohbet != null && Width > 120)
            {
                int maksGenislik = (int)(Width * 0.68f);

                foreach (Mesaj m in sohbet.Mesajlar)
                {
                    string metin = MetniDuzenle(m.Metin);
                    if (m.Kimden == Gonderen.Hata)
                        metin = "⚠  " + metin;

                    Size olcu = TextRenderer.MeasureText(metin, Font,
                        new Size(maksGenislik - IcBosluk * 2, int.MaxValue), Bicim);

                    float genislik = olcu.Width + 4 + IcBosluk * 2;
                    float yukseklik = olcu.Height + DikeyBosluk * 2;
                    float x = m.KullaniciMi ? Width - Kenar - genislik : Kenar + AvatarAlani;

                    balonlar.Add(new Balon
                    {
                        Mesaj = m,
                        Metin = metin,
                        Alan = new RectangleF(x, y, genislik, yukseklik),
                        MetinAlani = new Rectangle((int)x + IcBosluk, (int)y + DikeyBosluk, olcu.Width + 4, olcu.Height)
                    });

                    y += yukseklik + ZamanYuksekligi + Aralik;
                }
            }

            if (dusunuyor)
                y += 40;

            toplamYukseklik = y + Kenar;
            kaydirma = Math.Clamp(kaydirma, 0, MaksKaydirma);
        }

        // Gemini'nin markdown işaretlerini sadeleştirir (**kalın**, * madde, # başlık)
        private static string MetniDuzenle(string metin)
        {
            string[] satirlar = metin.Replace("**", "").Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < satirlar.Length; i++)
            {
                string t = satirlar[i].TrimStart();
                if (t.StartsWith("* ") || t.StartsWith("- "))
                    satirlar[i] = "•  " + t.Substring(2);
                else if (t.StartsWith("#"))
                    satirlar[i] = t.TrimStart('#').Trim();
            }
            return string.Join(Environment.NewLine, satirlar);
        }

        // ================= OLAYLAR =================

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            DuzeniHesapla();
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            kaydirma = Math.Clamp(kaydirma - e.Delta * 0.6f, 0, MaksKaydirma);
            Invalidate();
        }

        // Balona çift tıklayınca metni panoya kopyalar
        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            for (int i = 0; i < balonlar.Count; i++)
            {
                RectangleF r = balonlar[i].Alan;
                r.Offset(0, -kaydirma);
                if (r.Contains(e.Location))
                {
                    Clipboard.SetText(balonlar[i].Mesaj.Metin);
                    kopyalananIndex = i;
                    kopyaZamanlayici.Stop();
                    kopyaZamanlayici.Start();
                    Invalidate();
                    return;
                }
            }
        }

        // ================= ÇİZİM =================

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (BosMu && !dusunuyor)
            {
                KarsilamaCiz(g);
                return;
            }

            float dy = -kaydirma;
            for (int i = 0; i < balonlar.Count; i++)
                BalonCiz(g, balonlar[i], i, dy);

            if (dusunuyor)
                DusunuyorCiz(g, dy);

            KaydirmaCubuguCiz(g);
        }

        private void KarsilamaCiz(Graphics g)
        {
            float r = Math.Clamp(Height * 0.13f, 40f, 72f);
            PointF merkez = new PointF(Width / 2f, Height * 0.38f);
            KureCizici.Ciz(g, merkez, r, aci);

            Rectangle yaziAlani = new Rectangle(0, (int)(merkez.Y + r * 1.65f), Width, 90);
            TextRenderer.DrawText(g, $"Merhaba {KullaniciAdi}! Sana nasıl\nyardımcı olabilirim?",
                Tema.Karsilama, yaziAlani, Tema.YaziBeyaz,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);

            Rectangle ipucuAlani = new Rectangle(0, yaziAlani.Y + 84, Width, 24);
            TextRenderer.DrawText(g, "Aşağıdan bir rol seç ve yazmaya başla",
                Tema.Kucuk, ipucuAlani, Tema.YaziSoluk, TextFormatFlags.HorizontalCenter);
        }

        private void BalonCiz(Graphics g, Balon b, int index, float dy)
        {
            RectangleF r = b.Alan;
            r.Offset(0, dy);
            if (r.Bottom < -40 || r.Top > Height + 40) return; // Görünmeyenleri çizme

            Color dolgu, kenar, yazi;
            switch (b.Mesaj.Kimden)
            {
                case Gonderen.Kullanici:
                    dolgu = Tema.KullaniciBalon;
                    kenar = Tema.KullaniciBalon;
                    yazi = Color.FromArgb(236, 253, 245);
                    break;
                case Gonderen.Bot:
                    dolgu = Tema.BotBalon;
                    kenar = Tema.KenarAcik;
                    yazi = Color.FromArgb(229, 231, 235);
                    break;
                default:
                    dolgu = Color.FromArgb(40, 12, 12);
                    kenar = Color.FromArgb(120, Tema.Hata);
                    yazi = Tema.Hata;
                    break;
            }

            using (GraphicsPath yol = Tema.YuvarlakYol(r, 14))
            {
                using (SolidBrush firca = new SolidBrush(dolgu))
                    g.FillPath(firca, yol);
                using (Pen kalem = new Pen(kenar, 1f))
                    g.DrawPath(kalem, yol);
            }

            Rectangle metinAlani = b.MetinAlani;
            metinAlani.Offset(0, (int)dy);
            TextRenderer.DrawText(g, b.Metin, Font, metinAlani, yazi, Bicim);

            // Botun yanında küçük küre
            if (b.Mesaj.Kimden == Gonderen.Bot)
                KureCizici.Ciz(g, new PointF(Kenar + 12, r.Top + 16), 11, aci);

            // Saat veya "Kopyalandı"
            bool kopyalandi = index == kopyalananIndex;
            string alt = kopyalandi ? "Kopyalandı ✓" : b.Mesaj.Zaman.ToString("HH:mm");
            TextFormatFlags hiza = b.Mesaj.KullaniciMi ? TextFormatFlags.Right : TextFormatFlags.Left;
            Rectangle altAlan = new Rectangle((int)r.X + 4, (int)r.Bottom + 2, (int)r.Width - 8, ZamanYuksekligi);
            TextRenderer.DrawText(g, alt, Tema.Kucuk, altAlan,
                kopyalandi ? Tema.Neon : Tema.YaziSoluk, hiza | TextFormatFlags.NoPadding);
        }

        private void DusunuyorCiz(Graphics g, float dy)
        {
            float y = balonlar.Count > 0
                ? balonlar[^1].Alan.Bottom + ZamanYuksekligi + Aralik
                : Kenar;
            y += dy;

            KureCizici.Ciz(g, new PointF(Kenar + 12, y + 14), 11, aci);

            int nokta = (int)(aci / 25f) % 4;
            TextRenderer.DrawText(g, "Pixi düşünüyor" + new string('.', nokta), Font,
                new Point(Kenar + AvatarAlani, (int)y + 4), Tema.YaziGri);
        }

        private void KaydirmaCubuguCiz(Graphics g)
        {
            if (MaksKaydirma <= 0) return;

            float oran = Height / toplamYukseklik;
            float cubukYuksekligi = Math.Max(30, Height * oran);
            float cubukY = kaydirma / MaksKaydirma * (Height - cubukYuksekligi);

            using GraphicsPath yol = Tema.YuvarlakYol(new RectangleF(Width - 9, cubukY + 6, 4, cubukYuksekligi - 12), 2);
            using SolidBrush firca = new SolidBrush(Color.FromArgb(110, Tema.Yesil));
            g.FillPath(firca, yol);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animasyon.Dispose();
                kopyaZamanlayici.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}