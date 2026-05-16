using System;
using System.Windows.Forms;

namespace ProjeOdevi
{
    public partial class FutbolForm : Form
    {
        string ad;
        string mail;

        RezervasyonManager rm = new RezervasyonManager();

        public FutbolForm(string kullaniciAd, string kullaniciMail)
        {
            InitializeComponent();

            ad = kullaniciAd;
            mail = kullaniciMail;
        }

        private void FutbolForm_Load(object sender, EventArgs e)
        {
            lblAd.Text = "Ad Soyad: " + ad;
            lblMail.Text = "Mail: " + mail;

            cmbSaat.Items.Add("09:00");
            cmbSaat.Items.Add("10:00");
            cmbSaat.Items.Add("11:00");
            cmbSaat.Items.Add("12:00");
            cmbSaat.Items.Add("13:00");
            cmbSaat.Items.Add("14:00");
            cmbSaat.Items.Add("15:00");
            cmbSaat.Items.Add("16:00");
            cmbSaat.Items.Add("17:00");
            cmbSaat.Items.Add("18:00");

            ListeGuncelle();
        }

        private void btnRezervasyon_Click(object sender, EventArgs e)
        {
            if (cmbSaat.SelectedItem == null)
            {
                MessageBox.Show("Saat seçiniz");
                return;
            }

            Rezervasyon r = new Rezervasyon();

            r.Ad = ad;
            r.Mail = mail;

            r.Saha = new Saha();
            r.Saha.Ad = "Futbol";

            string[] saatParcala = cmbSaat.SelectedItem.ToString().Split(':');

            int saat = Convert.ToInt32(saatParcala[0]);
            int dakika = Convert.ToInt32(saatParcala[1]);

            r.RezervasyonTarihi = new DateTime(
                dtTarih.Value.Year,
                dtTarih.Value.Month,
                dtTarih.Value.Day,
                saat,
                dakika,
                0
            );

            MessageBox.Show(rm.Ekle(r));

            ListeGuncelle();
        }

        // ✅ SİLME (MAIL İLE)
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMail.Text))
            {
                MessageBox.Show("Mail giriniz");
                return;
            }

            MessageBox.Show(rm.Sil(txtMail.Text));

            ListeGuncelle();
        }

        private void ListeGuncelle()
        {
            lstRezervasyonlar.Items.Clear();

            foreach (var item in rm.Liste())
            {
                if (item.Saha != null && item.Saha.Ad == "Futbol")
                {
                    lstRezervasyonlar.Items.Add(
                        item.Ad + " | " + item.Mail + " | " + item.RezervasyonTarihi
                    );
                }
            }
        }

        private void cmbSaat_SelectedIndexChanged(object sender, EventArgs e) { }

        private void lstRezervasyonlar_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}