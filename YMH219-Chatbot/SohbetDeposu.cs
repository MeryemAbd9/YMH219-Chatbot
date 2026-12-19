using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot
{
    // Sohbetleri JSON dosyası olarak kaydeder ve geri okur
    public class SohbetDeposu
    {
        private static readonly JsonSerializerOptions secenekler = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        // Otomatik kayıt klasörü: %AppData%\YMH219-Chatbot\Sohbetler
        public string Klasor { get; }

        public SohbetDeposu()
        {
            Klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-Chatbot", "Sohbetler");
            Directory.CreateDirectory(Klasor);
        }

        // Sohbeti otomatik kayıt klasörüne yazar (boş sohbetler kaydedilmez)
        public void Kaydet(Sohbet sohbet)
        {
            if (sohbet.BosMu) return;
            DosyayaKaydet(sohbet, Path.Combine(Klasor, sohbet.Id + ".json"));
        }

        // Kayıtlı tüm sohbetleri yeniden eskiye sıralı getirir
        public List<Sohbet> HepsiniYukle()
        {
            List<Sohbet> liste = new List<Sohbet>();
            foreach (string dosya in Directory.GetFiles(Klasor, "*.json"))
            {
                try
                {
                    liste.Add(DosyadanYukle(dosya));
                }
                catch (Exception)
                {
                    // Bozuk dosyalar atlanır, uygulama çökmez
                }
            }
            return liste.OrderByDescending(s => s.Olusturma).ToList();
        }

        public void Sil(Sohbet sohbet)
        {
            string yol = Path.Combine(Klasor, sohbet.Id + ".json");
            if (File.Exists(yol))
                File.Delete(yol);
        }

        // ---- Dışa / içe aktarma ----

        public static void DosyayaKaydet(Sohbet sohbet, string yol)
        {
            string json = JsonSerializer.Serialize(sohbet, secenekler);
            File.WriteAllText(yol, json, Encoding.UTF8);
        }

        public static Sohbet DosyadanYukle(string yol)
        {
            string json = File.ReadAllText(yol, Encoding.UTF8);
            Sohbet? sohbet = JsonSerializer.Deserialize<Sohbet>(json);
            if (sohbet == null || sohbet.Mesajlar == null)
                throw new ChatHatasi("Dosya geçerli bir sohbet dosyası değil.");
            return sohbet;
        }

        // Okunabilir .txt olarak kaydeder
        public static void MetinOlarakKaydet(Sohbet sohbet, string yol)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Pixi sohbeti - {sohbet.Baslik} ({sohbet.Olusturma:dd.MM.yyyy HH:mm})");
            sb.AppendLine(new string('-', 50));
            foreach (Mesaj m in sohbet.Mesajlar)
            {
                string kim = m.Kimden switch
                {
                    Gonderen.Kullanici => "Sen",
                    Gonderen.Bot => "Pixi",
                    _ => "Hata"
                };
                sb.AppendLine($"[{m.Zaman:HH:mm}] {kim}: {m.Metin}");
                sb.AppendLine();
            }
            File.WriteAllText(yol, sb.ToString(), Encoding.UTF8);
        }
    }
}