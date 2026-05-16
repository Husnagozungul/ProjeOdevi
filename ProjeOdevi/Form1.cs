using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace ProjeOdevi
{
    public partial class txtSilId : Form
    {
        // Merkezi sistemi burada tanımlıyoruz
        SporMerkezi sistem = new SporMerkezi();
        RezervasyonManager Sistem = new RezervasyonManager();

        public txtSilId()
        {
            InitializeComponent();
            // Program açıldığında eski kayıtları yükle
            sistem.DosyadanYukle();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnEkle.Enabled = false ;
            btnListele.Enabled = false ;
            btnGuncelle.Enabled =false;
            btnSil.Enabled = false ;

            // Görsel ayarlar
            this.Text = "Spor Sahası Rezervasyon Sistemi";
            this.BackColor = Color.FromArgb(220, 245, 255);

            // Buton renklerini ayarla
           /* btnEkle.BackColor = Color.;
            btnListele.BackColor = Color.DodgerBlue;
            btnGuncelle.BackColor = Color.MediumSeaGreen;
            btnSil.BackColor = Color.IndianRed;
            btnSaha.BackColor = Color.DodgerBlue;
            btnCikis.BackColor = Color.DarkSlateGray;
           */
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // Verileri formdaki araçlardan alıyoruz
                // Not: txtAd, txtMail ve cmbRol isimli araçları tasarıma eklemiş olmalısın
                string ad = txtAd.Text;
                string mail = txtMail.Text;
                if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(mail))
                {
                    MessageBox.Show("Ad ve mail boş olamaz");
                    return;
                }
                if (!mail.Contains("@"))
                {
                    MessageBox.Show("Geçerli mail gir (@ eksik)");
                    return;
                }
                Rol seciliRol = (Rol)cmbRol.SelectedIndex;
                int sahaId = 1; // Örnek olarak 1 verildi, bunu bir TextBox'tan alabilirsin
                DateTime tarih = DateTime.Now; // Örnek tarih

                string sonuc = sistem.RezervasyonYap(ad, mail, seciliRol, sahaId, tarih);
                MessageBox.Show(sonuc);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            // Verileri bir ListBox (adı listBox1 olsun) içinde gösterelim
            listRezervasyonlar.Items.Clear();
            var liste = sistem.RezervasyonlariGetir();

            if (liste.Count == 0)
            {
                listRezervasyonlar.Items.Add("Henüz rezervasyon bulunmuyor.");
            }
            else
            {
                foreach (var r in liste)
                {
                    listRezervasyonlar.Items.Add($"ID: {r.Id} | {r.Kullanici.Ad} | Saha: {r.Saha.Ad} | Tarih: {r.RezervasyonTarihi}");
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // txtSilId isimli kutuya yazılan ID'yi siler
            /*       if (int.TryParse(s: txtSilId.Text, out int id))
                   {
                       bool silindi = sistem.RezervasyonSil(id);
                       if (silindi) MessageBox.Show("Rezervasyon silindi.");
                       else MessageBox.Show("ID bulunamadı.");
                   }
            */
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEkle_Click_1(object sender, EventArgs e)
        {
            FutbolForm frm = new
                FutbolForm(txtAd.Text, txtMail.Text);
            frm.Show();
        }

        private void btnFutbol_Click(object sender, EventArgs e)
        {
            FutbolForm frm = new
                FutbolForm(txtAd.Text, txtMail.Text);
            frm.Show();
        }

        private void btnListele_Click_1(object sender, EventArgs e)
        {
            BasketbolForm frm = new
                BasketbolForm(txtAd.Text, txtMail.Text);
            frm.Show();
        }





        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {

        }

        private void btnTenis_Click(object sender, EventArgs e)
        {
            TenisForm frm = new TenisForm(txtAd.Text, txtMail.Text);
            frm.Show();
        }

        private void btnVoleybol_Click(object sender, EventArgs e)
        {
            VoleybolForm frm = new VoleybolForm(txtAd.Text, txtMail.Text);
            frm.Show();
        }

        private void txtMail_TextChanged(object sender, EventArgs e)
        {
            bool mailDogru = txtMail.Text.Contains("@");

            btnEkle.Enabled = mailDogru;
            btnListele.Enabled = mailDogru;
            btnGuncelle.Enabled = mailDogru;
            btnSil.Enabled = mailDogru;

        }
    }
}
