using System;
using System.Collections.Generic;
using System.Text;

namespace banka_otomasyon
{
    public class BireyselMusteri: Musteri
    {
        public string TCKN { get; set; }

        public BireyselMusteri(string musteriNo, string ad, string soyad, string tckn)
            : base(musteriNo, ad, soyad)
        {
            TCKN = tckn;
        }

        public override string MusteriTipi => "Bireysel";
        public override string BilgiOzeti => base.BilgiOzeti + $" | T.C. No: {TCKN}";
        public override decimal HavaleUcretiHesapla(decimal tutar)
        {
            return tutar * 0.02m;
        }
    }
}
