using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot
{
    // Kullanıcıya gösterilecek anlaşılır hata
    public class ChatHatasi : Exception
    {
        public ChatHatasi(string mesaj) : base(mesaj) { }
    }

    // Bilgisayarda yerel çalışan Ollama ile konuşan servis sınıfı (ücretsiz, API anahtarı gerekmez)
    public class ChatServisi : IDisposable
    {
        private const string TemelAdres = "http://localhost:11434/api/";
        public const string VarsayilanModel = "qwen2.5:3b";

        private readonly HttpClient istemci;

        public string Model { get; set; } = VarsayilanModel;
        public BotRolu Rol { get; set; } = BotRolu.Hepsi()[0];

        public ChatServisi()
        {
            istemci = new HttpClient
            {
                BaseAddress = new Uri(TemelAdres),
                // Model ilk kez belleğe yüklenirken cevap biraz gecikebilir
                Timeout = TimeSpan.FromMinutes(3)
            };
        }

        // ================= SOHBET =================

        // Tüm konuşma geçmişini gönderir, botun cevabını döndürür
        public async Task<string> CevapAlAsync(IEnumerable<Mesaj> gecmis)
        {
            // 1) Mesaj listesini hazırla: önce sistem talimatı (rol), sonra tüm geçmiş
            List<object> mesajlar = new List<object>
            {
                new { role = "system", content = Rol.Talimat }
            };

            foreach (Mesaj m in gecmis.Where(m => m.Kimden != Gonderen.Hata))
            {
                mesajlar.Add(new
                {
                    role = m.KullaniciMi ? "user" : "assistant",
                    content = m.Metin
                });
            }

            var govde = new
            {
                model = Model,
                messages = mesajlar,
                stream = false
            };

            // 2) JSON gövdesini oluştur ve POST isteği gönder
            string json = JsonSerializer.Serialize(govde);
            using StringContent istekIcerigi = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage yanit;
            string yanitMetni;
            try
            {
                yanit = await istemci.PostAsync("chat", istekIcerigi);
                yanitMetni = await yanit.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException)
            {
                throw new ChatHatasi("Ollama servisine ulaşılamıyor. Ollama uygulamasının açık olduğundan emin olun.");
            }
            catch (TaskCanceledException)
            {
                throw new ChatHatasi("Model zamanında yanıt vermedi (zaman aşımı). Tekrar deneyin.");
            }

            if (!yanit.IsSuccessStatusCode)
                throw new ChatHatasi(HataMesajiOlustur((int)yanit.StatusCode, yanitMetni));

            // 3) JSON cevabını çöz
            return CevabiCoz(yanitMetni);
        }

        // Gelen JSON'dan botun metnini çıkarır: { "message": { "content": "..." } }
        private static string CevabiCoz(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                string? cevap = belge.RootElement
                                     .GetProperty("message")
                                     .GetProperty("content")
                                     .GetString();

                if (string.IsNullOrWhiteSpace(cevap))
                    throw new ChatHatasi("Model boş bir cevap döndürdü.");

                return cevap.Trim();
            }
            catch (JsonException)
            {
                throw new ChatHatasi("Servisten gelen cevap okunamadı.");
            }
            catch (KeyNotFoundException)
            {
                throw new ChatHatasi("Servisten beklenmeyen bir cevap geldi.");
            }
        }

        // HTTP hata koduna göre anlaşılır mesaj üretir
        private string HataMesajiOlustur(int kod, string json)
        {
            string detay = "";
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                if (belge.RootElement.TryGetProperty("error", out JsonElement hata))
                    detay = hata.GetString() ?? "";
            }
            catch (JsonException) { }

            return kod switch
            {
                404 => $"'{Model}' modeli yüklü değil. Komut satırında şunu çalıştırın: ollama pull {Model}",
                >= 500 => "Ollama bir hata verdi: " + detay,
                _ => $"Beklenmeyen hata ({kod}): {detay}"
            };
        }

        // ================= MODELLER =================

        // Bilgisayarda yüklü Ollama modellerini listeler
        public async Task<List<string>> ModelleriGetirAsync()
        {
            List<string> modeller = new List<string>();
            try
            {
                string json = await istemci.GetStringAsync("tags");
                using JsonDocument belge = JsonDocument.Parse(json);

                foreach (JsonElement model in belge.RootElement.GetProperty("models").EnumerateArray())
                {
                    string? ad = model.GetProperty("name").GetString();
                    if (!string.IsNullOrEmpty(ad))
                        modeller.Add(ad);
                }
            }
            catch (Exception)
            {
                // Liste alınamazsa varsayılan modelle devam edilir
            }

            if (!modeller.Contains(VarsayilanModel))
                modeller.Insert(0, VarsayilanModel);

            return modeller;
        }

        public void Dispose()
        {
            istemci.Dispose();
        }
    }
}