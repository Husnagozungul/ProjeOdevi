using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;

namespace ProjeOdevi
{
    public partial class TenisForm : Form
    {
        string ad;
        string mail;

        RezervasyonManager rm = new RezervasyonManager();

        public TenisForm(string kullaniciAd, string kullaniciMail)
        {
            InitializeComponent();

            ad = kullaniciAd;
            mail = kullaniciMail;
        }

        private void TenisForm_Load(object sender, EventArgs e)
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
            r.Saha.Ad = "Tenis";

            string[] saatParca = cmbSaat.SelectedItem.ToString().Split(':');

            int saat = Convert.ToInt32(saatParca[0]);
            int dakika = Convert.ToInt32(saatParca[1]);

            r.RezervasyonTarihi = new DateTime(
                dtTarih.Value.Year,
                dtTarih.Value.Month,
                dtTarih.Value.Day,
                saat,
                dakika,
                0
            );

            string sonuc = rm.Ekle(r);

            MessageBox.Show(sonuc);

            ListeGuncelle();
        }

        // ✅ EKLENDİ: MAIL İLE SİLME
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

        private void cmbSaat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstRezervasyonlar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ListeGuncelle()
        {
            lstRezervasyonlar.Items.Clear();

            foreach (var item in rm.Liste())
            {
                if (item.Saha.Ad == "Tenis")
                {
                    lstRezervasyonlar.Items.Add(
                        item.Ad + " | " +
                        item.Mail + " | " +
                        item.RezervasyonTarihi
                    );
                }
            }
        }

        private void txtMail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}