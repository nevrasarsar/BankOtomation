using System;
using System.Collections.Generic;
using System.Text;

namespace banka_otomasyon
{
    public class TicariMusteri:Musteri
    {
        public string VergiNo { get; set; }
        public string SirketAdi { get; set; }
        public TicariMusteri(string musteriNo, string ad, string soyad,
                         string vergiNo, string sirketAdi)
        : base(musteriNo, ad, soyad)
        {
            VergiNo = vergiNo;
            SirketAdi = sirketAdi;
        }

        public override string MusteriTipi => "Ticari";

        public override decimal HavaleUcretiHesapla(decimal tutar)
        {
            return 0m;
        }
        public override string BilgiOzeti()
        {
            return base.BilgiOzeti() + $" | Vergi No: {VergiNo} | Şirket: {SirketAdi}";
        }

    }
}
