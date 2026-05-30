using System;
using System.Collections.Generic;
using System.Text;

namespace banka_otomasyon
{
    public class VadeliHesap:Hesap
    {
        public DateTime VadeTarihi { get; set; }
        public decimal FaizOrani { get; set; }
        public VadeliHesap(string hesapNo, decimal baslangicBakiye,
                       DateTime vadeTarihi, decimal faizOrani)
        : base(hesapNo, baslangicBakiye)
        {
            VadeTarihi = vadeTarihi;
            FaizOrani = faizOrani;
        }
        public override string HesapTuru => "Vadeli";
        public override bool ParaCek(decimal tutar)
        {
            if (DateTime.Today < VadeTarihi)
                return false;

            if (Bakiye < tutar)
                return false;

            Bakiye -= tutar;
            return true;
        }
        public override void ParaYatir(decimal tutar)
        {
            Bakiye += tutar;
        }
    }
}
