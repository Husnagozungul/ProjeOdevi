using System;
using System.Collections.Generic;
using System.Text;

namespace ProjeOdevi
{
    public class Rezervasyon
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Mail { get; set; }
        public string Ad { get; set; }
        public DateTime Saat { get; set; }
        public Saha Saha { get; set; }
        public Kullanici Kullanici { get; set; }
        public DateTime RezervasyonTarihi { get; set; }

        public string RezervasyonSil(string mail)
        {
            return mail + " için rezervasyon silindi";
        }

        public string RezervasyonEkle(string userName, string mail, string spor, DateTime tarih, string saat)
        {
            UserName = userName;
            Mail = mail;
            RezervasyonTarihi = tarih;

            return userName + " - " + mail + " - " + spor + " - " +
                   tarih.ToShortDateString() + " - " + saat;
        }

        public override string ToString()
        {
            return UserName + " - " +
                   Mail + " - " +
                   RezervasyonTarihi.ToShortDateString();
        }
    }
}