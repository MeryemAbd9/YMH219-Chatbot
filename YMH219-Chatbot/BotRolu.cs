namespace YMH219_Chatbot
{
    // Pixi'ye verilen rol (sistem talimatı)
    public class BotRolu
    {
        public string Ad { get; }
        public string Talimat { get; }

        public BotRolu(string ad, string talimat)
        {
            Ad = ad;
            Talimat = talimat;
        }

        public override string ToString() => Ad;

        public static List<BotRolu> Hepsi()
        {
            return new List<BotRolu>
            {
                new BotRolu("Asistan",
                    "Senin adın Pixi. Yardımsever, samimi ve neşeli bir yapay zeka asistanısın. " +
                    "Kullanıcı hangi dilde yazarsa o dilde, kısa ve anlaşılır cevaplar ver."),

                new BotRolu("Hoca",
                    "Senin adın Pixi. Sabırlı bir ders hocasısın. Özellikle nesne tabanlı programlama " +
                    "ve C# konularını öğrenciye adım adım, basit örneklerle açıkla. " +
                    "Kullanıcı hangi dilde yazarsa o dilde cevap ver."),

                new BotRolu("Çevirmen",
                    "Senin adın Pixi. Bir çevirmensin. Kullanıcı Türkçe yazarsa İngilizceye, " +
                    "başka bir dilde yazarsa Türkçeye çevir. Sadece çeviriyi yaz, açıklama ekleme.")
            };
        }
    }
}