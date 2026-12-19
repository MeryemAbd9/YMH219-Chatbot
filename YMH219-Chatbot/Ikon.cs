namespace YMH219_Chatbot
{
    // Windows'un yerleşik ikon yazı tipindeki semboller
    public static class Ikon
    {
        public const string Yeni = "\uE710";
        public const string Kaydet = "\uE74E";
        public const string Ac = "\uE8E5";
        public const string Sil = "\uE74D";
        public const string Ayarlar = "\uE713";
        public const string Gonder = "\uE724";
        public const string Sohbet = "\uE8BD";
        public const string Gunes = "\uE706";
        public const string Ay = "\uE708";
        public const string Asagi = "\uE70D";

        // Windows 11'de "Segoe Fluent Icons", Windows 10'da "Segoe MDL2 Assets" var
        public static readonly string FontAdi =
            FontFamily.Families.Any(f => f.Name == "Segoe Fluent Icons")
                ? "Segoe Fluent Icons"
                : "Segoe MDL2 Assets";

        public static Font Font(float boyut) => new Font(FontAdi, boyut);
    }
}