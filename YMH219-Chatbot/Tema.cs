using System.Drawing.Drawing2D;

namespace YMH219_Chatbot
{
    // Uygulamanın tüm renkleri, yazı tipleri ve ortak çizim yardımcıları
    public static class Tema
    {
        // ---- Zeminler ----
        public static readonly Color Zemin = Color.FromArgb(3, 5, 3);
        public static readonly Color Kart = Color.FromArgb(10, 16, 10);
        public static readonly Color KartKoyu = Color.FromArgb(7, 12, 7);
        public static readonly Color Kenar = Color.FromArgb(28, 43, 28);
        public static readonly Color KenarAcik = Color.FromArgb(31, 58, 31);

        // ---- Yeşiller ----
        public static readonly Color Neon = Color.FromArgb(74, 222, 128);       // #4ADE80
        public static readonly Color Yesil = Color.FromArgb(34, 197, 94);       // #22C55E
        public static readonly Color YesilKoyu = Color.FromArgb(22, 163, 74);   // #16A34A
        public static readonly Color YesilAcik = Color.FromArgb(134, 239, 172); // #86EFAC
        public static readonly Color SeciliZemin = Color.FromArgb(15, 31, 18);
        public static readonly Color KullaniciBalon = Color.FromArgb(20, 83, 45);
        public static readonly Color BotBalon = Color.FromArgb(15, 26, 15);
        public static readonly Color Zeytin = Color.FromArgb(77, 94, 20);

        // ---- Yazı renkleri ----
        public static readonly Color YaziBeyaz = Color.FromArgb(243, 244, 246);
        public static readonly Color YaziGri = Color.FromArgb(156, 163, 175);
        public static readonly Color YaziSoluk = Color.FromArgb(107, 114, 128);
        public static readonly Color Hata = Color.FromArgb(248, 113, 113);

        // ---- Yazı tipleri ----
        public static readonly Font Karsilama = new Font("Segoe UI", 18f);
        public static readonly Font PanelBaslik = new Font("Segoe UI Semibold", 12f);
        public static readonly Font Normal = new Font("Segoe UI", 10.5f);
        public static readonly Font Kalin = new Font("Segoe UI Semibold", 10.5f);
        public static readonly Font Kucuk = new Font("Segoe UI", 9f);

        // Köşeleri yuvarlatılmış dikdörtgen yolu
        public static GraphicsPath YuvarlakYol(RectangleF r, float yaricap)
        {
            GraphicsPath yol = new GraphicsPath();
            float d = Math.Min(yaricap * 2, Math.Min(r.Width, r.Height));
            if (d <= 0)
            {
                yol.AddRectangle(r);
                return yol;
            }
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        // Ortası parlak, kenarlara doğru kaybolan yumuşak ışık lekesi
        public static void IsikCiz(Graphics g, RectangleF alan, Color renk, int opaklik)
        {
            using GraphicsPath yol = new GraphicsPath();
            yol.AddEllipse(alan);
            using PathGradientBrush firca = new PathGradientBrush(yol)
            {
                CenterColor = Color.FromArgb(opaklik, renk),
                SurroundColors = new[] { Color.FromArgb(0, renk) }
            };
            g.FillEllipse(firca, alan);
        }
    }
}