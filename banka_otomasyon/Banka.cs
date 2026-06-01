using System;
using System.Collections.Generic;
using System.Text;

namespace banka_otomasyon
{
    public static class Banka
    {
        public static List<Musteri> Musteriler { get; set; } = new List<Musteri>();
        public static List<Hesap> Hesaplar { get; set; } = new List<Hesap>();
        public static decimal ToplamToplananHavaleUcreti { get; private set; } = 0m;
        public static decimal BankadakiToplamNakit => Hesaplar.Sum(h => h.Bakiye);

        public static bool MusteriEkle(Musteri musteri)
        {
            if (Musteriler.Any(m => m.MusteriNo == musteri.MusteriNo))
                return false;

            Musteriler.Add(musteri);
            return true;
        }

        public static bool HesapEkle(Musteri musteri, Hesap hesap)
        {
            if (Hesaplar.Any(h => h.HesapNo == hesap.HesapNo))
                return false;

            Hesaplar.Add(hesap);
            musteri.Hesaplar.Add(hesap);
            return true;
        }

        public static Hesap HesapBul(string hesapNo)
        {
            return Hesaplar.FirstOrDefault(h => h.HesapNo == hesapNo);
        }


        public static Musteri MusteriBul(string musteriNo)
        {
            return Musteriler.FirstOrDefault(m => m.MusteriNo == musteriNo);
        }

        public static string HavaleYap(Musteri gonderenMusteri, Hesap gonderenHesap, string aliciHesapNo, decimal tutar)
        {
            Hesap aliciHesap = HesapBul(aliciHesapNo);
            if (aliciHesap == null)
                return "Hata: Alıcı hesap numarası sistemde bulunamadı!";

            if (gonderenHesap.HesapNo == aliciHesapNo)
                return "Hata: Kendi hesabınıza havale transferi yapamazsınız!";

            Musteri aliciMusteri = Musteriler.FirstOrDefault(m => m.Hesaplar.Any(h => h.HesapNo == aliciHesapNo));
            string aliciAdSoyad = aliciMusteri != null ? $"{aliciMusteri.Ad} {aliciMusteri.Soyad}" : "Bilinmeyen Alıcı";
            decimal havaleUcreti = gonderenMusteri.HavaleUcretiHesapla(tutar);
            decimal toplamMaliyet = tutar + havaleUcreti;

            if (!gonderenHesap.ParaCek(toplamMaliyet))
                return "Hata: Kaynak hesap bakiyesi yetersiz, günlük limit (750 TL) sınırı aşıldı veya vade tarihi dolmadı!";

            aliciHesap.ParaYatir(tutar);
            ToplamToplananHavaleUcreti += havaleUcreti;
            gonderenHesap.Islemler.Add(new Islem(tutar, IslemTuru.HavaleGonderme,
                $"Havale Gönderildi. Kesilen Komisyon: {havaleUcreti:C2}", aliciHesapNo, aliciAdSoyad));

            aliciHesap.Islemler.Add(new Islem(tutar, IslemTuru.HavaleAlma,
                "Hesaba Havale Geldi.", gonderenHesap.HesapNo, $"{gonderenMusteri.Ad} {gonderenMusteri.Soyad}"));

            return "Başarılı";
        }
    }
}
