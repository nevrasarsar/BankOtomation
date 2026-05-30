using System;
using System.Collections.Generic;
using System.Text;

namespace banka_otomasyon
{
    public abstract class Musteri
    {
        public string MusteriNo { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public DateTime KayitTarihi { get; private set; }
        public List<Hesap> Hesaplar { get; set; }
        protected Musteri(string musteriNo, string ad, string soyad)
        {
            MusteriNo = musteriNo;
            Ad = ad;
            Soyad = soyad;
            KayitTarihi = DateTime.Now;
            Hesaplar = new List<Hesap>();
        }

        public abstract string MusteriTipi { get; }
        public abstract decimal HavaleUcretiHesapla(decimal tutar);

        public virtual string BilgiOzeti()
        {
            return $"{MusteriNo} - {Ad} {Soyad} ({MusteriTipi})";
        }
    }
}
