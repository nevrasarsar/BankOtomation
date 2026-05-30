using System;
using System.Collections.Generic;
using System.Text;

namespace banka_otomasyon
{
    public class VadesizHesap:Hesap
    {
        public VadesizHesap EkHesap { get; set; }  // bakiye yetersizse buradan çekilir
        public decimal GunlukCekilenTutar { get; private set; }
        private DateTime sonIslemTarihi;
        public VadesizHesap(string hesapNo, decimal baslangicBakiye)
        : base(hesapNo, baslangicBakiye)
        {
            GunlukCekilenTutar = 0m;
            sonIslemTarihi = DateTime.Today;
        }
        public override string HesapTuru => "Vadesiz";
        public override bool ParaCek(decimal tutar)
        {
            if (sonIslemTarihi < DateTime.Today)
            {
                GunlukCekilenTutar = 0m;
                sonIslemTarihi = DateTime.Today;
            }

            if (GunlukCekilenTutar + tutar > 750m)
                return false;

            if (Bakiye >= tutar)
            {
                Bakiye -= tutar;
                GunlukCekilenTutar += tutar;
                return true;
            }
            else if (EkHesap != null && (Bakiye + EkHesap.Bakiye) >= tutar)
            {
                decimal ekHesaptanCekilecek = tutar - Bakiye;
                Bakiye = 0m;
                EkHesap.Bakiye -= ekHesaptanCekilecek;
                GunlukCekilenTutar += tutar;
                return true;
            }

            return false;
        }
        public override void ParaYatir(decimal tutar)
        {
            Bakiye += tutar;
        }
    }
}
