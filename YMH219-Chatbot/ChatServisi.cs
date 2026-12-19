using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot
{
    // Kullanıcıya gösterilecek anlaşılır hata
    public class ChatHatasi : Exception
    {
        public ChatHatasi(string mesaj) : base(mesaj) { }
    }

    // Gemini API ile konuşan servis sınıfı
    public class ChatServisi : IDisposable
    {
        private const string TemelAdres = "https://generativelanguage.googleapis.com/v1beta/";
        public const string VarsayilanModel = "gemini-4-hydrogen";

        private readonly HttpClient istemci;

        public string Model { get; set; } = VarsayilanModel;
        public BotRolu Rol { get; set; } = BotRolu.Hepsi()[0];

        public ChatServisi(string apiAnahtari)
        {
            istemci = new HttpClient
            {
                BaseAddress = new Uri(TemelAdres),
                Timeout = TimeSpan.FromSeconds(60)
            };
            // Anahtar adrese değil, başlığa (header) eklenir
            istemci.DefaultRequestHeaders.Add("x-goog-api-key", apiAnahtari);
        }

        // ================= API ANAHTARI =================

        // Önce ortam değişkenine, sonra programın yanındaki apikey.txt dosyasına bakar
        public static string AnahtariOku()
        {
            string? ortam = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (!string.IsNullOrWhiteSpace(ortam))
                return ortam.Trim();

            string yol = Path.Combine(AppContext.BaseDirectory, "apikey.txt");
            if (!File.Exists(yol))
                throw new ChatHatasi("API anahtarı bulunamadı. Proje klasörüne apikey.txt dosyası ekleyin.");

            string anahtar = File.ReadAllText(yol).Trim();
            if (anahtar.Length == 0)
                throw new ChatHatasi("apikey.txt dosyası boş. İçine Gemini API anahtarınızı yazın.");

            return anahtar;
        }

        // ================= SOHBET =================

        // Tüm konuşma geçmişini gönderir, botun cevabını döndürür
        public async Task<string> CevapAlAsync(IEnumerable<Mesaj> gecmis)
        {
            // Hata mesajları modele gönderilmez
            var icerikler = gecmis
                .Where(m => m.Kimden != Gonderen.Hata)
                .Select(m => new
                {
                    role = m.KullaniciMi ? "user" : "model",
                    parts = new[] { new { text = m.Metin } }
                })
                .ToList();

            var govde = new
            {
                system_instruction = new { parts = new[] { new { text = Rol.Talimat } } },
                contents = icerikler
            };

            string json = JsonSerializer.Serialize(govde);
            using StringContent istekIcerigi = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage yanit;
            string yanitMetni;
            try
            {
                yanit = await istemci.PostAsync($"models/{Model}:generateContent", istekIcerigi);
                yanitMetni = await yanit.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException)
            {
                throw new ChatHatasi("İnternet bağlantısı yok veya Gemini servisine ulaşılamıyor.");
            }
            catch (TaskCanceledException)
            {
                throw new ChatHatasi("Servis zamanında yanıt vermedi (zaman aşımı). Tekrar deneyin.");
            }

            if (!yanit.IsSuccessStatusCode)
                throw new ChatHatasi(HataMesajiOlustur((int)yanit.StatusCode, yanitMetni));

            return CevabiCoz(yanitMetni);
        }

        // Gelen JSON'dan botun metnini çıkarır
        private static string CevabiCoz(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                JsonElement kok = belge.RootElement;

                if (!kok.TryGetProperty("candidates", out JsonElement adaylar) || adaylar.GetArrayLength() == 0)
                    throw new ChatHatasi("Mesaj güvenlik filtresine takıldı veya cevap üretilemedi.");

                JsonElement ilk = adaylar[0];
                if (!ilk.TryGetProperty("content", out JsonElement icerik) ||
                    !icerik.TryGetProperty("parts", out JsonElement parcalar))
                    throw new ChatHatasi("Pixi bu mesaja cevap veremedi. Farklı bir şekilde sormayı deneyin.");

                StringBuilder sb = new StringBuilder();
                foreach (JsonElement parca in parcalar.EnumerateArray())
                {
                    // Modelin iç düşünce kısımlarını atla
                    if (parca.TryGetProperty("thought", out JsonElement dusunce) &&
                        dusunce.ValueKind == JsonValueKind.True)
                        continue;

                    if (parca.TryGetProperty("text", out JsonElement metin))
                        sb.Append(metin.GetString());
                }

                string cevap = sb.ToString().Trim();
                if (cevap.Length == 0)
                    throw new ChatHatasi("Servis boş bir cevap döndürdü.");

                return cevap;
            }
            catch (JsonException)
            {
                throw new ChatHatasi("Servisten gelen cevap okunamadı.");
            }
        }

        // HTTP hata koduna göre anlaşılır mesaj üretir
        private string HataMesajiOlustur(int kod, string json)
        {
            string detay = "";
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                if (belge.RootElement.TryGetProperty("error", out JsonElement hata) &&
                    hata.TryGetProperty("message", out JsonElement mesaj))
                    detay = mesaj.GetString() ?? "";
            }
            catch (JsonException) { }

            if (detay.Contains("API key", StringComparison.OrdinalIgnoreCase))
                return "API anahtarı geçersiz. apikey.txt dosyasını kontrol edin.";

            return kod switch
            {
                400 => "İstek hatalı: " + detay,
                401 or 403 => "API anahtarı geçersiz veya bu işlem için yetkisi yok.",
                404 => $"'{Model}' modeli bulunamadı. Yukarıdan başka bir model seçin.",
                429 => "Ücretsiz kullanım limiti doldu. Biraz bekleyip tekrar deneyin.",
                >= 500 => "Gemini servisi şu anda yanıt vermiyor. Daha sonra tekrar deneyin.",
                _ => $"Beklenmeyen hata ({kod}): {detay}"
            };
        }

        // ================= MODELLER =================

        // Bu anahtarla kullanılabilen sohbet modellerini listeler
        public async Task<List<string>> ModelleriGetirAsync()
        {
            List<string> modeller = new List<string>();
            try
            {
                string json = await istemci.GetStringAsync("models?pageSize=100");
                using JsonDocument belge = JsonDocument.Parse(json);

                foreach (JsonElement model in belge.RootElement.GetProperty("models").EnumerateArray())
                {
                    string ad = (model.GetProperty("name").GetString() ?? "").Replace("models/", "");
                    bool sohbetDestekli = model.TryGetProperty("supportedGenerationMethods", out JsonElement yontemler) &&
                                          yontemler.EnumerateArray().Any(y => y.GetString() == "generateContent");

                    bool uygun = ad.StartsWith("gemini") &&
                                 !ad.Contains("tts") && !ad.Contains("image") &&
                                 !ad.Contains("audio") && !ad.Contains("live") && !ad.Contains("embedding");

                    if (sohbetDestekli && uygun)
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