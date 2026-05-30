using System;
using System.Collections.Generic;
using System.Text;

namespace banka_otomasyon
{
    public abstract class Hesap
    {
        public string HesapNo { get; set; }
        public decimal Bakiye { get; set; }
        public DateTime AcilisTarihi { get; private set; }
        public List<Islem> Islemler { get; set; }
        protected Hesap(string hesapNo, decimal baslangicBakiye)
        {
            HesapNo = hesapNo;
            Bakiye = baslangicBakiye;
            AcilisTarihi = DateTime.Now;
            Islemler = new List<Islem>();
        }
        public abstract string HesapTuru { get; }
        public abstract bool ParaCek(decimal tutar);
        public abstract void ParaYatir(decimal tutar);

        public override string ToString()
        {
            return $"{HesapNo} - {HesapTuru} - Bakiye: {Bakiye:C2}";
        }
    }
}
