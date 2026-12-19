using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    // Mesajı kimin gönderdiği
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Gonderen
    {
        Kullanici,
        Bot,
        Hata
    }

    // Sohbetteki tek bir mesaj
    public class Mesaj
    {
        public Gonderen Kimden { get; set; }
        public string Metin { get; set; } = "";
        public DateTime Zaman { get; set; } = DateTime.Now;

        // JSON'dan okurken gerekli boş yapıcı
        public Mesaj() { }

        public Mesaj(Gonderen kimden, string metin)
        {
            Kimden = kimden;
            Metin = metin;
            Zaman = DateTime.Now;
        }

        [JsonIgnore]
        public bool KullaniciMi => Kimden == Gonderen.Kullanici;
    }
}