using System.Drawing.Drawing2D;

namespace YMH219_Chatbot
{
    // Pixi'nin parlayan yeşil küresini çizer (büyük ve küçük boyutlarda)
    public static class KureCizici
    {
        // merkez: kürenin ortası, yaricap: dış halkanın yarıçapı, aci: iç halkaların dönme açısı
        public static void Ciz(Graphics g, PointF merkez, float yaricap, float aci)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = yaricap / 62f; // Tasarım 62 birimlik yarıçapa göre yapıldı

            // 1) Dıştaki yeşil hale (glow)
            float hale = 96 * s;
            Tema.IsikCiz(g, new RectangleF(merkez.X - hale, merkez.Y - hale, hale * 2, hale * 2), Tema.Yesil, 110);

            // 2) Koyu iç küre (degrade)
            RectangleF ic = Daire(merkez, 62 * s);
            using (GraphicsPath yol = new GraphicsPath())
            {
                yol.AddEllipse(ic);
                using PathGradientBrush firca = new PathGradientBrush(yol)
                {
                    CenterPoint = new PointF(merkez.X - 6 * s, merkez.Y - 6 * s),
                    CenterColor = Color.FromArgb(14, 59, 22),
                    SurroundColors = new[] { Color.FromArgb(1, 4, 2) }
                };
                g.FillEllipse(firca, ic);
            }

            // 3) Neon dış halka + yumuşak parıltısı
            CemberCiz(g, merkez, 64 * s, Color.FromArgb(64, Tema.Yesil), 10 * s);
            CemberCiz(g, merkez, 62 * s, Tema.Neon, 5 * s);
            CemberCiz(g, merkez, 61 * s, Color.FromArgb(230, 187, 247, 208), 1.2f * s);

            // 4) Dönen iç halkalar (girdap etkisi)
            ElipsCiz(g, merkez, aci * 1.0f, 3, 2, 50, 48, Color.FromArgb(217, Tema.Yesil), 3 * s, s);
            ElipsCiz(g, merkez, aci * -1.4f, -4, 3, 42, 44, Color.FromArgb(204, Tema.YesilKoyu), 2.5f * s, s);
            ElipsCiz(g, merkez, aci * 1.8f, 5, -3, 33, 31, Color.FromArgb(179, Tema.Neon), 2 * s, s);
            ElipsCiz(g, merkez, aci * -2.2f, -2, 4, 24, 26, Color.FromArgb(153, Tema.Yesil), 1.6f * s, s);

            // 5) Ortadaki koyu nokta
            using (SolidBrush orta = new SolidBrush(Color.FromArgb(5, 46, 22)))
                g.FillEllipse(orta, Daire(new PointF(merkez.X + 2 * s, merkez.Y + 1 * s), 14 * s));

            // 6) Üstteki beyaz parlama
            using Pen parlama = new Pen(Color.FromArgb(217, 236, 253, 245), Math.Max(1f, 2 * s))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            g.DrawArc(parlama, Daire(merkez, 58 * s), -139, 68);
        }

        private static RectangleF Daire(PointF m, float r)
        {
            return new RectangleF(m.X - r, m.Y - r, r * 2, r * 2);
        }

        private static void CemberCiz(Graphics g, PointF m, float r, Color renk, float kalinlik)
        {
            using Pen kalem = new Pen(renk, Math.Max(1f, kalinlik));
            g.DrawEllipse(kalem, Daire(m, r));
        }

        // Merkez etrafında döndürülmüş elips çizer
        private static void ElipsCiz(Graphics g, PointF m, float aci, float dx, float dy,
                                     float rx, float ry, Color renk, float kalinlik, float s)
        {
            GraphicsState durum = g.Save();
            g.TranslateTransform(m.X, m.Y);
            g.RotateTransform(aci);
            using Pen kalem = new Pen(renk, Math.Max(1f, kalinlik));
            g.DrawEllipse(kalem, (dx - rx) * s, (dy - ry) * s, rx * 2 * s, ry * 2 * s);
            g.Restore(durum);
        }
    }
}