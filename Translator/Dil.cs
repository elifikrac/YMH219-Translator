namespace Translator
{
    // Bir dili temsil eden sınıf: ekranda görünen adı ve API'nin beklediği kodu.
    public class Dil
    {
        private string ad;
        private string kod;

        public Dil(string ad, string kod)
        {
            this.ad = ad;
            this.kod = kod;
        }

        public string Ad
        {
            get { return ad; }
        }

        public string Kod
        {
            get { return kod; }
        }

        // ComboBox'ta görünecek yazı
        public override string ToString()
        {
            return ad + " (" + kod + ")";
        }

        // Uygulamada seçilebilecek diller
        public static Dil[] TumDiller()
        {
            Dil[] diller = new Dil[]
            {
                new Dil("Türkçe", "tr"),
                new Dil("İngilizce", "en"),
                new Dil("Almanca", "de"),
                new Dil("Fransızca", "fr"),
                new Dil("İspanyolca", "es"),
                new Dil("İtalyanca", "it"),
                new Dil("Rusça", "ru"),
                new Dil("Arapça", "ar")
            };
            return diller;
        }
    }
}