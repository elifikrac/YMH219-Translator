using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Translator
{
    // MyMemory çeviri API'si ile iletişimi kapsülleyen servis sınıfı.
    // Ücretsiz ve anahtarsız bir API'dir: https://mymemory.translated.net
    public class CeviriServisi
    {
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";
        public const int AzamiByte = 500; // API'nin tek istekte kabul ettiği en fazla metin boyutu

        private HttpClient istemci;

        public CeviriServisi()
        {
            istemci = new HttpClient();
            istemci.Timeout = TimeSpan.FromSeconds(15); // 15 saniyede cevap gelmezse vazgeçilir
        }

        // Metni kaynak dilden hedef dile çevirir. Hata olursa anlaşılır mesajlı bir Exception fırlatır.
        public async Task<CeviriSonucu> CevirAsync(string metin, string kaynakKod, string hedefKod)
        {
            if (metin.Trim() == "")
                throw new Exception("Lütfen çevrilecek bir metin yazın.");
            if (Encoding.UTF8.GetByteCount(metin) > AzamiByte)
                throw new Exception("Metin çok uzun. Ücretsiz servis tek seferde en fazla 500 bayt (yaklaşık 250-500 karakter) çevirebilir.");
            if (kaynakKod == hedefKod)
                throw new Exception("Kaynak ve hedef dil aynı olamaz.");

            // Örnek adres: ...get?q=Merhaba&langpair=tr|en
            string adres = ApiAdresi + "?q=" + Uri.EscapeDataString(metin) +
                           "&langpair=" + kaynakKod + "|" + hedefKod;

            string json;
            try
            {
                HttpResponseMessage cevap = await istemci.GetAsync(adres);
                if (!cevap.IsSuccessStatusCode)
                    throw new Exception("Çeviri servisi hata döndürdü (HTTP " + (int)cevap.StatusCode + "). Lütfen biraz sonra tekrar deneyin.");
                json = await cevap.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException)
            {
                throw new Exception("Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("Çeviri servisi zamanında cevap vermedi. Lütfen tekrar deneyin.");
            }

            return CevabiCozumle(json);
        }

        // API'den gelen JSON metnini çözümler.
        // Örnek cevap: { "responseData": { "translatedText": "Hello", "match": 1 }, "responseStatus": 200, ... }
        private CeviriSonucu CevabiCozumle(string json)
        {
            JsonDocument belge;
            try
            {
                belge = JsonDocument.Parse(json);
            }
            catch (JsonException)
            {
                throw new Exception("Çeviri servisinden geçersiz bir cevap geldi.");
            }

            JsonElement kok = belge.RootElement;

            // responseStatus bazen sayı (200), bazen metin ("403") olarak gelebilir.
            int durum = 0;
            JsonElement durumElemani;
            if (kok.TryGetProperty("responseStatus", out durumElemani))
            {
                if (durumElemani.ValueKind == JsonValueKind.Number)
                    durum = durumElemani.GetInt32();
                else if (durumElemani.ValueKind == JsonValueKind.String)
                    int.TryParse(durumElemani.GetString(), out durum);
            }

            if (durum != 200)
            {
                string ayrinti = "";
                JsonElement ayrintiElemani;
                if (kok.TryGetProperty("responseDetails", out ayrintiElemani) && ayrintiElemani.ValueKind == JsonValueKind.String)
                    ayrinti = ayrintiElemani.GetString();
                belge.Dispose();
                throw new Exception("Çeviri yapılamadı (servis durum kodu: " + durum + ").\n" + ayrinti);
            }

            JsonElement veri = kok.GetProperty("responseData");
            string cevrilen = veri.GetProperty("translatedText").GetString();

            double oran = 0;
            JsonElement oranElemani;
            if (veri.TryGetProperty("match", out oranElemani) && oranElemani.ValueKind == JsonValueKind.Number)
                oran = oranElemani.GetDouble();

            belge.Dispose();

            // Günlük ücretsiz kota dolduğunda servis uyarıyı çeviri yerine yazar.
            if (cevrilen.StartsWith("MYMEMORY WARNING"))
                throw new Exception("Ücretsiz çeviri servisinin günlük kotası doldu. Lütfen daha sonra tekrar deneyin.");

            return new CeviriSonucu(cevrilen, oran);
        }
    }
}