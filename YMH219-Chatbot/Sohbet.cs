using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    // Bir sohbet: başlık + mesaj listesi (konuşma geçmişi)
    public class Sohbet
    {
        private const string VarsayilanBaslik = "Yeni sohbet";

        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Baslik { get; set; } = VarsayilanBaslik;
        public DateTime Olusturma { get; set; } = DateTime.Now;
        public string RolAdi { get; set; } = "Asistan";
        public List<Mesaj> Mesajlar { get; set; } = new List<Mesaj>();

        [JsonIgnore]
        public bool BosMu => Mesajlar.Count == 0;

        public void MesajEkle(Mesaj mesaj)
        {
            Mesajlar.Add(mesaj);

            // İlk kullanıcı mesajı sohbetin başlığı olur
            if (Baslik == VarsayilanBaslik && mesaj.KullaniciMi)
            {
                string tekSatir = mesaj.Metin.Replace("\r", " ").Replace("\n", " ").Trim();
                Baslik = tekSatir.Length > 28 ? tekSatir.Substring(0, 28).Trim() + "..." : tekSatir;
            }
        }

        public override string ToString() => Baslik;
    }
}