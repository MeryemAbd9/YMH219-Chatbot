using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace YMH219_Chatbot
{
    public enum ButonStili
    {
        Kapsul,  // Uzun, kenarları yuvarlak (Sohbet, Asistan...)
        Daire,   // Yuvarlak ikon butonu (soldaki menü)
        Gonder   // Yeşil degrade gönder butonu
    }

    // Koyu temaya uygun, kendisi çizilen özel buton
    public class KapsulButon : Control
    {
        private bool secili = false;
        private bool fareUstunde = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ButonStili Stil { get; set; } = ButonStili.Kapsul;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IkonMu { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float IkonBoyutu { get; set; } = 11f;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Dolgu { get; set; } = Tema.KartKoyu;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Secili
        {
            get => secili;
            set { secili = value; Invalidate(); }
        }

        public KapsulButon()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Tema.YaziGri;
            Font = Tema.Normal;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            fareUstunde = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            fareUstunde = false;
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            Color yaziRengi;

            if (Stil == ButonStili.Gonder)
            {
                // Yeşil degrade daire
                Color ust = Enabled ? (fareUstunde ? Color.FromArgb(187, 247, 208) : Tema.YesilAcik) : Tema.KenarAcik;
                Color alt = Enabled ? Tema.YesilKoyu : Tema.Kenar;
                using LinearGradientBrush firca = new LinearGradientBrush(ClientRectangle, ust, alt, 45f);
                g.FillEllipse(firca, r);
                yaziRengi = Enabled ? Color.FromArgb(5, 46, 22) : Tema.YaziSoluk;
            }
            else
            {
                Color dolgu = Secili ? Tema.SeciliZemin : Dolgu;
                Color kenar = Secili ? Tema.Yesil
                            : fareUstunde ? Color.FromArgb(140, Tema.Yesil)
                            : Tema.KenarAcik;

                using GraphicsPath yol = new GraphicsPath();
                if (Stil == ButonStili.Daire)
                    yol.AddEllipse(r);
                else
                    yol.AddPath(Tema.YuvarlakYol(r, Height / 2f), false);

                using (SolidBrush firca = new SolidBrush(dolgu))
                    g.FillPath(firca, yol);
                using (Pen kalem = new Pen(kenar, 1f))
                    g.DrawPath(kalem, yol);

                yaziRengi = Secili ? Tema.YesilAcik
                          : fareUstunde ? Tema.YaziBeyaz
                          : ForeColor;
            }

            if (!Enabled) yaziRengi = Tema.YaziSoluk;

            using Font yaziTipi = IkonMu ? Ikon.Font(IkonBoyutu) : new Font(Font, Font.Style);
            TextRenderer.DrawText(g, Text, yaziTipi, ClientRectangle, yaziRengi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}