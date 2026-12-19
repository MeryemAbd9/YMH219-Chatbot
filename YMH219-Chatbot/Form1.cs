using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        // ---- Servisler ve veriler ----
        private ChatServisi? servis;
        private string anahtarHatasi = "";
        private readonly SohbetDeposu depo = new SohbetDeposu();
        private readonly List<BotRolu> roller = BotRolu.Hepsi();
        private BotRolu seciliRol;
        private Sohbet aktifSohbet = new Sohbet();
        private bool gonderiliyor = false;
        private bool listeGuncelleniyor = false;

        // ---- Kontroller ----
        private KartPanel sohbetKarti = null!;
        private KartPanel gecmisKarti = null!;
        private SohbetAlani alan = null!;
        private TextBox txtMesaj = null!;
        private KapsulButon btnGonder = null!;
        private KapsulButon btnModel = null!;
        private KapsulButon lblDurum = null!;
        private ListBox lstGecmis = null!;
        private readonly List<KapsulButon> rolButonlari = new List<KapsulButon>();
        private readonly ContextMenuStrip modelMenusu = new ContextMenuStrip();
        private readonly ContextMenuStrip gecmisMenusu = new ContextMenuStrip();
        private readonly ToolTip ipucu = new ToolTip();
        private List<string> modeller = new List<string> { ChatServisi.VarsayilanModel };
        private Color durumRengi = Tema.Neon;

        public Form1()
        {
            InitializeComponent();
            seciliRol = roller[0];
            ArayuzuOlustur();
            ServisiBaslat();
            GecmisiYenile();
            alan.SohbetiGoster(aktifSohbet);
        }

        // ================= BAŞLANGIÇ =================

        private void ServisiBaslat()
        {
            try
            {
                servis = new ChatServisi(ChatServisi.AnahtariOku()) { Rol = seciliRol };
                DurumGoster("Hazır", Tema.Neon);
            }
            catch (ChatHatasi ex)
            {
                anahtarHatasi = ex.Message;
                DurumGoster("API anahtarı yok", Tema.Hata);
            }
        }

        // Pencere açılınca kullanılabilir modelleri arka planda getir
        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtMesaj.Focus();
            if (servis == null) return;

            modeller = await servis.ModelleriGetirAsync();
            ModelMenusunuDoldur();
        }

        // Windows başlık çubuğunu koyu yap
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int nitelik, ref int deger, int boyut);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int koyu = 1;
            DwmSetWindowAttribute(Handle, 20, ref koyu, sizeof(int));
            int baslikRengi = (3 << 16) | (5 << 8) | 3; // Tema.Zemin (BGR)
            DwmSetWindowAttribute(Handle, 35, ref baslikRengi, sizeof(int));
        }

        // ================= ARAYÜZ =================

        private void ArayuzuOlustur()
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = "Pixi · YMH219 Chatbot";
            ClientSize = new Size(1200, 760);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.Zemin;
            Font = Tema.Normal;
            DoubleBuffered = true;

            UstCubuguOlustur();
            SolMenuyuOlustur();
            SohbetKartiniOlustur();
            GecmisKartiniOlustur();
            MenuleriHazirla();
        }

        // Logo ve üst menü kapsülü burada çizilir
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF logo = new RectangleF(24, 18, 44, 44);
            using (GraphicsPath yol = Tema.YuvarlakYol(logo, 12))
            {
                using (SolidBrush firca = new SolidBrush(Tema.KartKoyu))
                    g.FillPath(firca, yol);
                using (Pen kalem = new Pen(Tema.Neon, 1.8f))
                    g.DrawPath(kalem, yol);
            }
            using (Font yildiz = new Font("Segoe UI Symbol", 16f))
                TextRenderer.DrawText(g, "✦", yildiz, Rectangle.Round(logo), Tema.Neon,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            using (GraphicsPath yol = Tema.YuvarlakYol(new RectangleF(84, 18, 366, 44), 22))
            {
                using (SolidBrush firca = new SolidBrush(Tema.KartKoyu))
                    g.FillPath(firca, yol);
                using (Pen kalem = new Pen(Tema.Kenar, 1f))
                    g.DrawPath(kalem, yol);
            }
        }

        private void UstCubuguOlustur()
        {
            Controls.Add(new KapsulButon
            {
                Text = "Sohbet",
                Location = new Point(90, 23),
                Size = new Size(110, 34),
                Secili = true
            });
            Controls.Add(MenuEtiketi("Geçmiş", 205, GecmisPaneliniAcKapat));
            Controls.Add(MenuEtiketi("Yardım", 320, YardimGoster));

            // Durum göstergesi (renkli nokta + yazı)
            lblDurum = new KapsulButon
            {
                Location = new Point(914, 23),
                Size = new Size(200, 34),
                Font = Tema.Kucuk,
                Cursor = Cursors.Default
            };
            lblDurum.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using SolidBrush nokta = new SolidBrush(durumRengi);
                e.Graphics.FillEllipse(nokta, 18, lblDurum.Height / 2f - 4, 8, 8);
            };
            Controls.Add(lblDurum);

            // Kullanıcı avatarı
            Controls.Add(new KapsulButon
            {
                Stil = ButonStili.Daire,
                Text = "M",
                Location = new Point(1124, 18),
                Size = new Size(44, 44),
                Secili = true,
                Font = Tema.Kalin,
                Cursor = Cursors.Default
            });
        }

        private Label MenuEtiketi(string yazi, int x, Action tiklaninca)
        {
            Label etiket = new Label
            {
                Text = yazi,
                Location = new Point(x, 23),
                Size = new Size(110, 34),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Tema.YaziGri,
                BackColor = Color.Transparent,
                Font = Tema.Normal,
                Cursor = Cursors.Hand
            };
            etiket.MouseEnter += (s, e) => etiket.ForeColor = Tema.YaziBeyaz;
            etiket.MouseLeave += (s, e) => etiket.ForeColor = Tema.YaziGri;
            etiket.Click += (s, e) => tiklaninca();
            return etiket;
        }

        private void SolMenuyuOlustur()
        {
            Controls.Add(IkonButonu(Ikon.Yeni, 150, "Yeni sohbet", YeniSohbet));
            Controls.Add(IkonButonu(Ikon.Kaydet, 204, "Sohbeti dosyaya kaydet", SohbetiDisaAktar));
            Controls.Add(IkonButonu(Ikon.Ac, 258, "Dosyadan sohbet aç", SohbetiIceAktar));
            Controls.Add(IkonButonu(Ikon.Sil, 312, "Bu sohbeti temizle", SohbetiTemizle));
            Controls.Add(IkonButonu(Ikon.Ayarlar, 696, "Kayıt klasörünü aç", KlasoruAc));
        }

        private KapsulButon IkonButonu(string ikon, int y, string aciklama, Action islem)
        {
            KapsulButon buton = new KapsulButon
            {
                Stil = ButonStili.Daire,
                IkonMu = true,
                IkonBoyutu = 12f,
                Text = ikon,
                Location = new Point(24, y),
                Size = new Size(44, 44),
                ForeColor = Tema.YesilAcik
            };
            buton.Click += (s, e) => islem();
            ipucu.SetToolTip(buton, aciklama);
            return buton;
        }

        private void SohbetKartiniOlustur()
        {
            sohbetKarti = new KartPanel
            {
                Location = new Point(84, 80),
                Size = new Size(760, 660),
                IsikVar = true,
                KoseYaricapi = 20
            };
            Controls.Add(sohbetKarti);
            sohbetKarti.BackColor = Tema.Kart; // İçteki kartların köşe rengi

            // "Pixi AI" rozeti
            KapsulButon rozet = new KapsulButon
            {
                Text = "      Pixi AI",
                Location = new Point(20, 18),
                Size = new Size(130, 38),
                ForeColor = Color.FromArgb(229, 231, 235),
                Cursor = Cursors.Default
            };
            rozet.Paint += (s, e) => KureCizici.Ciz(e.Graphics, new PointF(24, rozet.Height / 2f), 8, 0);
            sohbetKarti.Controls.Add(rozet);

            // Model seçimi
            btnModel = new KapsulButon
            {
                Text = ChatServisi.VarsayilanModel + "  ▾",
                Location = new Point(760 - 20 - 220, 18),
                Size = new Size(220, 38),
                Font = Tema.Kucuk,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnModel.Click += (s, e) => modelMenusu.Show(btnModel, new Point(0, btnModel.Height + 4));
            sohbetKarti.Controls.Add(btnModel);

            // Mesajlar
            alan = new SohbetAlani
            {
                Location = new Point(10, 66),
                Size = new Size(740, 420),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            sohbetKarti.Controls.Add(alan);

            // Giriş kutusu
            KartPanel girisKutusu = new KartPanel
            {
                Location = new Point(20, 500),
                Size = new Size(720, 140),
                Dolgu = Tema.KartKoyu,
                KenarRengi = Tema.KenarAcik,
                KoseYaricapi = 18,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            sohbetKarti.Controls.Add(girisKutusu);

            txtMesaj = new TextBox
            {
                Location = new Point(20, 16),
                Size = new Size(680, 62),
                Multiline = true,
                BorderStyle = BorderStyle.None,
                BackColor = Tema.KartKoyu,
                ForeColor = Tema.YaziBeyaz,
                Font = Tema.Normal,
                PlaceholderText = "✦  Bir şey sor, Pixi halletsin...",
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            txtMesaj.KeyDown += MesajTusBasildi;
            girisKutusu.Controls.Add(txtMesaj);

            // Rol butonları
            int x = 18;
            foreach (BotRolu rol in roller)
            {
                int genislik = TextRenderer.MeasureText(rol.Ad, Tema.Normal).Width + 36;
                KapsulButon buton = new KapsulButon
                {
                    Text = rol.Ad,
                    Location = new Point(x, 90),
                    Size = new Size(genislik, 34),
                    Secili = rol == seciliRol,
                    Tag = rol
                };
                buton.Click += (s, e) => RolSec((BotRolu)buton.Tag!);
                rolButonlari.Add(buton);
                girisKutusu.Controls.Add(buton);
                x += genislik + 8;
            }

            girisKutusu.Controls.Add(new Label
            {
                Text = "Enter: gönder  ·  Shift+Enter: yeni satır",
                AutoSize = true,
                Font = Tema.Kucuk,
                ForeColor = Tema.YaziSoluk,
                BackColor = Color.Transparent,
                Location = new Point(x + 10, 98)
            });

            btnGonder = new KapsulButon
            {
                Stil = ButonStili.Gonder,
                IkonMu = true,
                IkonBoyutu = 13f,
                Text = Ikon.Gonder,
                Location = new Point(720 - 66, 82),
                Size = new Size(48, 48),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            // Windows öneri çubuğu ilk tıklamayı yutmasın diye MouseDown kullanılıyor
            btnGonder.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                btnGonder.Focus();
                BeginInvoke(new Action(Gonder));
            };
            girisKutusu.Controls.Add(btnGonder);
        }

        private void GecmisKartiniOlustur()
        {
            gecmisKarti = new KartPanel
            {
                Location = new Point(860, 80),
                Size = new Size(316, 660),
                KoseYaricapi = 20
            };
            Controls.Add(gecmisKarti);
            gecmisKarti.BackColor = Tema.Kart;

            gecmisKarti.Controls.Add(new Label
            {
                Text = "Geçmiş",
                Font = Tema.PanelBaslik,
                ForeColor = Tema.YaziBeyaz,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 22)
            });

            KapsulButon btnYeni = new KapsulButon
            {
                Text = "+  Yeni",
                Location = new Point(316 - 20 - 100, 18),
                Size = new Size(100, 36),
                Dolgu = Tema.Zemin,
                ForeColor = Color.FromArgb(229, 231, 235),
                Font = Tema.Kucuk
            };
            btnYeni.Click += (s, e) => YeniSohbet();
            gecmisKarti.Controls.Add(btnYeni);

            lstGecmis = new ListBox
            {
                Location = new Point(12, 70),
                Size = new Size(292, 576),
                BorderStyle = BorderStyle.None,
                BackColor = Tema.Kart,
                ForeColor = Tema.YaziGri,
                DrawMode = DrawMode.OwnerDrawVariable,
                IntegralHeight = false
            };
            lstGecmis.MeasureItem += (s, e) => e.ItemHeight = lstGecmis.Items[e.Index] is string ? 32 : 48;
            lstGecmis.DrawItem += GecmisCiz;
            lstGecmis.SelectedIndexChanged += GecmisSecildi;
            lstGecmis.MouseDown += GecmisFareBasildi;
            gecmisKarti.Controls.Add(lstGecmis);
        }

        // Açılır menüleri koyu temaya uyarlar
        private class KoyuMenuRenkleri : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => Tema.Kart;
            public override Color MenuBorder => Tema.KenarAcik;
            public override Color MenuItemBorder => Tema.Yesil;
            public override Color MenuItemSelected => Tema.SeciliZemin;
            public override Color MenuItemSelectedGradientBegin => Tema.SeciliZemin;
            public override Color MenuItemSelectedGradientEnd => Tema.SeciliZemin;
            public override Color ImageMarginGradientBegin => Tema.Kart;
            public override Color ImageMarginGradientMiddle => Tema.Kart;
            public override Color ImageMarginGradientEnd => Tema.Kart;
        }

        private void MenuleriHazirla()
        {
            foreach (ContextMenuStrip menu in new[] { modelMenusu, gecmisMenusu })
            {
                menu.Renderer = new ToolStripProfessionalRenderer(new KoyuMenuRenkleri());
                menu.BackColor = Tema.Kart;
                menu.Font = Tema.Normal;
                menu.ShowImageMargin = false;
            }

            ModelMenusunuDoldur();

            ToolStripMenuItem sil = new ToolStripMenuItem("Bu sohbeti sil") { ForeColor = Tema.Hata };
            sil.Click += (s, e) =>
            {
                if (gecmisMenusu.Tag is Sohbet hedef)
                    SohbetiSil(hedef);
            };
            gecmisMenusu.Items.Add(sil);
        }

        // ================= MESAJ GÖNDERME =================

        private void MesajTusBasildi(object? sender, KeyEventArgs e)
        {
            // Enter gönderir, Shift+Enter yeni satır açar
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                Gonder();
            }
        }

        private async void Gonder()
        {
            if (gonderiliyor) return; // Aynı anda iki istek gönderilmesin

            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0)
            {
                txtMesaj.Focus();
                return;
            }

            // Komut: geçmişi temizle
            if (metin.Equals("/temizle", StringComparison.OrdinalIgnoreCase))
            {
                txtMesaj.Clear();
                Temizle();
                return;
            }

            txtMesaj.Clear();
            aktifSohbet.MesajEkle(new Mesaj(Gonderen.Kullanici, metin));

            if (servis == null)
            {
                aktifSohbet.MesajEkle(new Mesaj(Gonderen.Hata, anahtarHatasi));
                alan.Yenile();
                return;
            }

            GonderiliyorAyarla(true);
            try
            {
                // Tüm konuşma geçmişi gönderilir, böylece bağlam korunur
                string cevap = await servis.CevapAlAsync(aktifSohbet.Mesajlar);
                aktifSohbet.MesajEkle(new Mesaj(Gonderen.Bot, cevap));
                DurumGoster("Hazır", Tema.Neon);
            }
            catch (ChatHatasi ex)
            {
                aktifSohbet.MesajEkle(new Mesaj(Gonderen.Hata, ex.Message));
                DurumGoster("Hata oluştu", Tema.Hata);
            }
            catch (Exception ex)
            {
                // Beklenmeyen durumda bile uygulama çökmez
                aktifSohbet.MesajEkle(new Mesaj(Gonderen.Hata, "Beklenmeyen bir hata oluştu: " + ex.Message));
                DurumGoster("Hata oluştu", Tema.Hata);
            }
            finally
            {
                GonderiliyorAyarla(false);
                AktifiKaydet();
                GecmisiYenile();
                txtMesaj.Focus();
            }
        }

        private void GonderiliyorAyarla(bool durum)
        {
            gonderiliyor = durum;
            btnGonder.Enabled = !durum;
            alan.Dusunuyor = durum;
            if (durum)
                DurumGoster("Pixi düşünüyor...", Tema.YesilAcik);
        }

        // ================= ROL VE MODEL =================

        private void RolSec(BotRolu rol)
        {
            seciliRol = rol;
            if (servis != null) servis.Rol = rol;
            aktifSohbet.RolAdi = rol.Ad;

            foreach (KapsulButon buton in rolButonlari)
                buton.Secili = buton.Tag == rol;

            DurumGoster("Rol: " + rol.Ad, Tema.Neon);
        }

        private void ModelMenusunuDoldur()
        {
            modelMenusu.Items.Clear();
            string secili = servis?.Model ?? ChatServisi.VarsayilanModel;

            foreach (string ad in modeller)
            {
                bool seciliMi = ad == secili;
                ToolStripMenuItem oge = new ToolStripMenuItem((seciliMi ? "✓  " : "     ") + ad)
                {
                    ForeColor = seciliMi ? Tema.YesilAcik : Tema.YaziBeyaz,
                    Tag = ad
                };
                oge.Click += (s, e) => BeginInvoke(new Action(() => ModelSec((string)oge.Tag!)));
                modelMenusu.Items.Add(oge);
            }
        }

        private void ModelSec(string ad)
        {
            if (servis != null) servis.Model = ad;
            btnModel.Text = ad + "  ▾";
            ModelMenusunuDoldur();
            DurumGoster("Model değişti", Tema.Neon);
        }

        // ================= SOHBET İŞLEMLERİ =================

        private void YeniSohbet()
        {
            if (gonderiliyor) return;
            if (aktifSohbet.BosMu)
            {
                txtMesaj.Focus();
                return;
            }

            AktifiKaydet();
            aktifSohbet = new Sohbet { RolAdi = seciliRol.Ad };
            alan.SohbetiGoster(aktifSohbet);
            GecmisiYenile();
            DurumGoster("Yeni sohbet", Tema.Neon);
            txtMesaj.Focus();
        }

        private void SohbetAc(Sohbet sohbet)
        {
            aktifSohbet = sohbet;
            RolSec(roller.FirstOrDefault(r => r.Ad == sohbet.RolAdi) ?? roller[0]);
            alan.SohbetiGoster(sohbet);
            lstGecmis.Invalidate();
            DurumGoster("Sohbet açıldı", Tema.Neon);
        }

        private void SohbetiTemizle()
        {
            if (gonderiliyor || aktifSohbet.BosMu) return;

            DialogResult cevap = MessageBox.Show("Bu sohbet ve geçmişi silinsin mi?", "Sohbeti temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
                Temizle();
        }

        private void Temizle()
        {
            if (gonderiliyor) return;
            try
            {
                depo.Sil(aktifSohbet);
            }
            catch (Exception) { }

            aktifSohbet = new Sohbet { RolAdi = seciliRol.Ad };
            alan.SohbetiGoster(aktifSohbet);
            GecmisiYenile();
            DurumGoster("Sohbet temizlendi", Tema.Neon);
        }

        private void SohbetiSil(Sohbet sohbet)
        {
            if (gonderiliyor) return;
            try
            {
                depo.Sil(sohbet);
            }
            catch (Exception) { }

            if (sohbet.Id == aktifSohbet.Id)
            {
                aktifSohbet = new Sohbet { RolAdi = seciliRol.Ad };
                alan.SohbetiGoster(aktifSohbet);
            }
            GecmisiYenile();
            DurumGoster("Sohbet silindi", Tema.Neon);
        }

        private void AktifiKaydet()
        {
            try
            {
                depo.Kaydet(aktifSohbet);
            }
            catch (Exception)
            {
                DurumGoster("Sohbet kaydedilemedi", Tema.Hata);
            }
        }

        private void SohbetiDisaAktar()
        {
            if (aktifSohbet.BosMu)
            {
                DurumGoster("Kaydedilecek mesaj yok", Tema.Hata);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Sohbet dosyası (*.json)|*.json|Metin dosyası (*.txt)|*.txt",
                FileName = "pixi_sohbet_" + DateTime.Now.ToString("yyyyMMdd_HHmm")
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                if (dialog.FilterIndex == 2)
                    SohbetDeposu.MetinOlarakKaydet(aktifSohbet, dialog.FileName);
                else
                    SohbetDeposu.DosyayaKaydet(aktifSohbet, dialog.FileName);

                DurumGoster("Dosyaya kaydedildi", Tema.Neon);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SohbetiIceAktar()
        {
            if (gonderiliyor) return;

            using OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Sohbet dosyası (*.json)|*.json"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                Sohbet sohbet = SohbetDeposu.DosyadanYukle(dialog.FileName);
                AktifiKaydet();
                depo.Kaydet(sohbet);
                SohbetAc(sohbet);
                GecmisiYenile();
            }
            catch (Exception)
            {
                MessageBox.Show("Bu dosya açılamadı. Geçerli bir Pixi sohbet dosyası seçin.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KlasoruAc()
        {
            try
            {
                Process.Start("explorer.exe", depo.Klasor);
            }
            catch (Exception)
            {
                DurumGoster("Klasör açılamadı", Tema.Hata);
            }
        }

        // ================= GEÇMİŞ PANELİ =================

        private void GecmisiYenile()
        {
            listeGuncelleniyor = true;
            lstGecmis.BeginUpdate();
            lstGecmis.Items.Clear();

            List<Sohbet> hepsi;
            try
            {
                hepsi = depo.HepsiniYukle();
            }
            catch (Exception)
            {
                hepsi = new List<Sohbet>();
            }

            DateTime bugun = DateTime.Today;
            GrupEkle("Bugün", hepsi.Where(s => s.Olusturma.Date == bugun));
            GrupEkle("Dün", hepsi.Where(s => s.Olusturma.Date == bugun.AddDays(-1)));
            GrupEkle("Daha önce", hepsi.Where(s => s.Olusturma.Date < bugun.AddDays(-1)));

            if (lstGecmis.Items.Count == 0)
                lstGecmis.Items.Add("Henüz kayıtlı sohbet yok");

            lstGecmis.EndUpdate();
            listeGuncelleniyor = false;
        }

        private void GrupEkle(string baslik, IEnumerable<Sohbet> sohbetler)
        {
            List<Sohbet> liste = sohbetler.ToList();
            if (liste.Count == 0) return;

            lstGecmis.Items.Add(baslik);
            foreach (Sohbet s in liste)
                lstGecmis.Items.Add(s);
        }

        private void GecmisCiz(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush zemin = new SolidBrush(Tema.Kart))
                g.FillRectangle(zemin, e.Bounds);

            object oge = lstGecmis.Items[e.Index];

            // Grup başlığı (Bugün, Dün...)
            if (oge is string baslik)
            {
                TextRenderer.DrawText(g, baslik, Tema.Kucuk,
                    new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 8, e.Bounds.Width - 8, 20),
                    Tema.YaziSoluk, TextFormatFlags.Left | TextFormatFlags.NoPadding);
                return;
            }

            if (oge is not Sohbet sohbet) return;

            bool aktif = sohbet.Id == aktifSohbet.Id;
            RectangleF r = new RectangleF(e.Bounds.X + 2, e.Bounds.Y + 3, e.Bounds.Width - 6, e.Bounds.Height - 6);

            using (GraphicsPath yol = Tema.YuvarlakYol(r, 12))
            {
                using (SolidBrush firca = new SolidBrush(aktif ? Color.FromArgb(13, 21, 13) : Tema.Kart))
                    g.FillPath(firca, yol);
                using (Pen kalem = new Pen(aktif ? Color.FromArgb(150, Tema.Yesil) : Tema.Kenar, 1f))
                    g.DrawPath(kalem, yol);
            }

            using (Pen daire = new Pen(aktif ? Tema.YesilAcik : Tema.YaziSoluk, 1.3f))
                g.DrawEllipse(daire, r.X + 13, r.Y + r.Height / 2f - 7, 14, 14);

            Rectangle yaziAlani = new Rectangle((int)r.X + 38, (int)r.Y, (int)r.Width - 46, (int)r.Height);
            TextRenderer.DrawText(g, sohbet.Baslik, Tema.Kucuk, yaziAlani,
                aktif ? Tema.YaziBeyaz : Tema.YaziGri,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private void GecmisSecildi(object? sender, EventArgs e)
        {
            if (listeGuncelleniyor || gonderiliyor) return;

            if (lstGecmis.SelectedItem is Sohbet secilen && secilen.Id != aktifSohbet.Id)
            {
                AktifiKaydet();
                SohbetAc(secilen);
            }
        }

        // Sağ tık: sohbeti silme menüsü
        private void GecmisFareBasildi(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            int index = lstGecmis.IndexFromPoint(e.Location);
            if (index >= 0 && lstGecmis.Items[index] is Sohbet sohbet)
            {
                gecmisMenusu.Tag = sohbet;
                gecmisMenusu.Show(lstGecmis, e.Location);
            }
        }

        private void GecmisPaneliniAcKapat()
        {
            gecmisKarti.Visible = !gecmisKarti.Visible;
            sohbetKarti.Width = gecmisKarti.Visible ? 760 : 1092;
        }

        // ================= YARDIMCILAR =================

        private void DurumGoster(string yazi, Color renk)
        {
            durumRengi = renk;
            lblDurum.Text = "      " + yazi;
            lblDurum.ForeColor = renk == Tema.Hata ? Tema.Hata : Tema.YaziGri;
            lblDurum.Invalidate();
        }

        private void YardimGoster()
        {
            MessageBox.Show(
                "Pixi, Google Gemini API ile çalışan bir sohbet botudur.\n\n" +
                "• Mesajını yaz ve Enter'a bas (Shift+Enter: yeni satır)\n" +
                "• Alttaki butonlarla Pixi'nin rolünü seç: Asistan, Hoca, Çevirmen\n" +
                "• Sağ üstten kullanılacak modeli seç\n" +
                "• Soldaki ikonlar: yeni sohbet, kaydet, aç, temizle\n" +
                "• /temizle yazarak sohbeti sıfırlayabilirsin\n" +
                "• Bir mesaja çift tıklayınca metni kopyalanır\n" +
                "• Geçmişteki bir sohbete sağ tıklayıp silebilirsin",
                "Yardım", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            AktifiKaydet();
            servis?.Dispose();
            base.OnFormClosed(e);
        }
    }
}