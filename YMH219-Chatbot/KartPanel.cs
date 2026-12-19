using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace YMH219_Chatbot
{
    // Köşeleri yuvarlak, isteğe bağlı yeşil ışıklı koyu kart
    public class KartPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int KoseYaricapi { get; set; } = 16;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsikVar { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Dolgu { get; set; } = Tema.Kart;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color KenarRengi { get; set; } = Tema.Kenar;

        public KartPanel()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Tema.Zemin;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Tema.Zemin);

            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using GraphicsPath yol = Tema.YuvarlakYol(r, KoseYaricapi);

            using (SolidBrush firca = new SolidBrush(Dolgu))
                g.FillPath(firca, yol);

            if (IsikVar)
            {
                // Sol üstte zeytin yeşili, altta koyu yeşil yumuşak ışık
                g.SetClip(yol);
                Tema.IsikCiz(g, new RectangleF(-Width * 0.35f, -Height * 0.35f, Width * 0.95f, Height * 0.9f), Tema.Zeytin, 150);
                Tema.IsikCiz(g, new RectangleF(Width * 0.1f, Height * 0.75f, Width * 0.8f, Height * 0.6f), Tema.KullaniciBalon, 90);
                g.ResetClip();
            }

            using Pen kalem = new Pen(KenarRengi, 1f);
            g.DrawPath(kalem, yol);
        }
    }
}