namespace Translator
{
    // API'den dönen çeviri bilgisi: çevrilen metin ve eşleşme oranı.
    public class CeviriSonucu
    {
        private string cevrilenMetin;
        private double eslesmeOrani;

        public CeviriSonucu(string cevrilenMetin, double eslesmeOrani)
        {
            this.cevrilenMetin = cevrilenMetin;
            this.eslesmeOrani = eslesmeOrani;
        }

        public string CevrilenMetin
        {
            get { return cevrilenMetin; }
        }

        // 0 ile 1 arası; 1'e yakın değer çevirinin güvenilir olduğunu gösterir.
        public double EslesmeOrani
        {
            get { return eslesmeOrani; }
        }
    }
}