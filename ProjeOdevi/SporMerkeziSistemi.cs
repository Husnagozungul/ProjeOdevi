using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq; // FirstOrDefault ve Max için gerekli

namespace ProjeOdevi
{
    public class SporMerkezi
    {
        public List<Saha> Sahalar { get; set; } = new List<Saha>();
        public List<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
        public List<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();

        public SporMerkezi()
        {
            Kullanicilar = new List<Kullanici>();
            Rezervasyonlar = new List<Rezervasyon>();
            Sahalar = new List<Saha>
            {
                new FutbolSahasi { Id = 1, Ad = "Futbol Sahası 1", SaatlikUcret = 500 },
                new FutbolSahasi { Id = 2, Ad = "Futbol Sahası 2", SaatlikUcret = 500 },
                new FutbolSahasi { Id = 3, Ad = "Futbol Sahası 3", SaatlikUcret = 500 },
                new BasketbolSahasi { Id = 4, Ad = "Basketbol Sahası 1", SaatlikUcret = 300 },
                new BasketbolSahasi { Id = 5, Ad = "Basketbol Sahası 2", SaatlikUcret = 300 },
                new VoleybolSahasi { Id = 6, Ad = "Voleybol Sahası 1", SaatlikUcret = 250 },
                new VoleybolSahasi { Id = 7, Ad = "Voleybol Sahası 2", SaatlikUcret = 250 },
                new TenisKortu { Id = 8, Ad = "Tenis Kortu 1", SaatlikUcret = 600 },
                new TenisKortu { Id = 9, Ad = "Tenis Kortu 2", SaatlikUcret = 600 },
            };
        }

        public void DosyayaKaydet()
        {
            string json = JsonSerializer.Serialize(Rezervasyonlar, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("rezervasyonlar.json", json);
        }

        public void DosyadanYukle()
        {
            if (File.Exists("rezervasyonlar.json"))
            {
                string json = File.ReadAllText("rezervasyonlar.json");
                Rezervasyonlar = JsonSerializer.Deserialize<List<Rezervasyon>>(json) ?? new List<Rezervasyon>();
            }
        }

        // WinForms için yeni ekleme metodu: Geriye mesaj döndürür (string)
        public string RezervasyonYap(string kullaniciAdi, string email, Rol rol, int sahaId, DateTime rezervasyonTarihi)
        {
            Kullanici kullanici = Kullanicilar.FirstOrDefault(k => k.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (kullanici == null)
            {
                kullanici = new Kullanici
                {
                    Id = Kullanicilar.Any() ? Kullanicilar.Max(k => k.Id) + 1 : 1,
                    Ad = kullaniciAdi,
                    Email = email,
                    rol = rol
                };
                Kullanicilar.Add(kullanici);
            }

            Saha saha = Sahalar.FirstOrDefault(s => s.Id == sahaId);
            if (saha == null) return "Hata: Saha bulunamadı!";

            bool cakisma = Rezervasyonlar.Any(r => r.Saha.Id == sahaId && r.RezervasyonTarihi == rezervasyonTarihi);
            if (cakisma) return "Hata: Bu saat dolu!";

            bool bugunRezervasyonVarMi = Rezervasyonlar.Any(r =>
                r.Kullanici.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                r.RezervasyonTarihi.Date == rezervasyonTarihi.Date);

            if (bugunRezervasyonVarMi) return "Hata: Bir günde sadece 1 rezervasyon yapabilirsiniz!";

            Rezervasyon rezervasyon = new Rezervasyon
            {
                Id = Rezervasyonlar.Any() ? Rezervasyonlar.Max(r => r.Id) + 1 : 1,
                Kullanici = kullanici,
                Saha = saha,
                RezervasyonTarihi = rezervasyonTarihi
            };
            Rezervasyonlar.Add(rezervasyon);
            DosyayaKaydet();

            return "Başarı: Rezervasyon başarıyla oluşturuldu.";
        }

        // WinForms'ta listeyi DataGridView'da göstermek için bu metodu kullanacağız
        public List<Rezervasyon> RezervasyonlariGetir()
        {
            return Rezervasyonlar;
        }

        public bool RezervasyonSil(int id)
        {
            Rezervasyon rez = Rezervasyonlar.FirstOrDefault(r => r.Id == id);
            if (rez != null)
            {
                Rezervasyonlar.Remove(rez);
                DosyayaKaydet();
                return true;
            }
            return false;
        }
    }
}