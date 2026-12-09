using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Translator
{
    public partial class Form1 : Form
    {
        private CeviriServisi servis;

        public Form1()
        {
            InitializeComponent();
            servis = new CeviriServisi();

            // Dil listeleri doldurulur; varsayılan: Türkçe -> İngilizce
            Dil[] diller = Dil.TumDiller();
            for (int i = 0; i < diller.Length; i++)
            {
                cmbKaynak.Items.Add(diller[i]);
                cmbHedef.Items.Add(diller[i]);
            }
            cmbKaynak.SelectedIndex = 0;
            cmbHedef.SelectedIndex = 1;

            BoyutuGoster();
        }

        // Çevir butonu: istek arka planda beklenirken arayüz donmaz (async/await).
        private async void btnCevir_Click(object sender, EventArgs e)
        {
            Dil kaynak = (Dil)cmbKaynak.SelectedItem;
            Dil hedef = (Dil)cmbHedef.SelectedItem;

            btnCevir.Enabled = false;
            txtSonuc.Text = "";
            DurumYaz("Çevriliyor, lütfen bekleyin...", Color.DarkBlue);

            try
            {
                CeviriSonucu sonuc = await servis.CevirAsync(txtKaynak.Text, kaynak.Kod, hedef.Kod);
                txtSonuc.Text = sonuc.CevrilenMetin;
                DurumYaz("Çeviri tamamlandı (" + kaynak.Ad + " → " + hedef.Ad +
                         ", eşleşme oranı: %" + (sonuc.EslesmeOrani * 100).ToString("0") + ")", Color.ForestGreen);
            }
            catch (Exception ex)
            {
                DurumYaz("Çeviri yapılamadı.", Color.Firebrick);
                MessageBox.Show(ex.Message, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            btnCevir.Enabled = true;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKaynak.Text = "";
            txtSonuc.Text = "";
            DurumYaz("Hazır", Color.DarkBlue);
        }

        // Metin değiştikçe API sınırına göre boyut bilgisi güncellenir.
        private void txtKaynak_TextChanged(object sender, EventArgs e)
        {
            BoyutuGoster();
        }

        private void BoyutuGoster()
        {
            int bayt = Encoding.UTF8.GetByteCount(txtKaynak.Text);
            lblBoyut.Text = bayt + " / " + CeviriServisi.AzamiByte + " bayt";
            if (bayt > CeviriServisi.AzamiByte)
                lblBoyut.ForeColor = Color.Firebrick;
            else
                lblBoyut.ForeColor = Color.DimGray;
        }

        private void DurumYaz(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = renk;
        }
    }
}