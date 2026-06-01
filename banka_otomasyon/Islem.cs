using System;
using System.Collections.Generic;
using System.Text;

namespace banka_otomasyon
{
    public enum IslemTuru
    {
        ParaYatirma,
        ParaCekme,
        HavaleGonderme,
        HavaleAlma
    }
    public class Islem
    {
        public DateTime IslemTarihi { get; set; }
        public decimal Tutar { get; set; }
        public IslemTuru IslemTuru { get; set; }
        public string Aciklama { get; set; }

        // Havale işlemlerinde karşı tarafın bilgileri
        public string KarsiHesapNo { get; set; }
        public string KarsiMusteriAd { get; set; }

        public Islem(decimal tutar, IslemTuru islemTuru,
                     string aciklama = "",
                     string karsiHesapNo = "",
                     string karsiMusteriAd = "")
        {
            Tutar = tutar;
            IslemTuru = islemTuru;
            Aciklama = aciklama;
            KarsiHesapNo = karsiHesapNo;
            KarsiMusteriAd = karsiMusteriAd;
            IslemTarihi = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{IslemTarihi:dd.MM.yyyy HH:mm} | {IslemTuru} | {Tutar:C2} | {Aciklama}";
        }
    }
}
