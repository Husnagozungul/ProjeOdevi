using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjeOdevi
{
    public class RezervasyonManager
    {
        private static List<Rezervasyon> liste = new List<Rezervasyon>();

        // ✔ REZERVASYON EKLE (ÇAKIŞMA KONTROLÜ VAR)
        public string Ekle(Rezervasyon r)
        {
            // Aynı saha + aynı tarih kontrolü
            bool doluMu = liste.Any(x =>
                x.Saha.Ad == r.Saha.Ad &&
                x.RezervasyonTarihi == r.RezervasyonTarihi
            );

            if (doluMu)
            {
                return "Bu saat dolu";
            }

            liste.Add(r);

            return "Rezervasyon başarılı";
        }

        // ✔ MAIL İLE SİLME
        public string Sil(string mail)
        {
            var item = liste.FirstOrDefault(x =>
                x.Mail == mail
            );

            if (item == null)
                return "❌ Kayıt bulunamadı";

            liste.Remove(item);

            return "✔ Rezervasyon silindi";
        }

        // ✔ LİSTELEME
        public List<Rezervasyon> Liste()
        {
            return liste;
        }
    }
}