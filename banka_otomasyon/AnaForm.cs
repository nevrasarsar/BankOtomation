using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace banka_otomasyon
{
    public partial class AnaForm : Form
    {

        private Label lblAnlikBakiyeBaslik;
        private Label lblAnlikBakiyeTutar;

        public AnaForm()
        {
            InitializeComponent();
            BakiyeAlanlariniOlustur(); 
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            PanelGuncelle();

            txtMusteriNo.KeyPress += SadeceSayiGirisi;
            txtHesapNo.KeyPress += SadeceSayiGirisi;
            txtTCKN.KeyPress += SadeceSayiGirisi;
            txtVergiNo.KeyPress += SadeceSayiGirisi;
            txtFinansTutar.KeyPress += OndalikliSayiGirisi;
            txtIlkBakiye.KeyPress += OndalikliSayiGirisi;
            txtHavaleGonderenHesapNo.KeyPress += SadeceSayiGirisi;
            txtHavaleAliciHesapNo.KeyPress += SadeceSayiGirisi;
            txtHavaleTutar.KeyPress += OndalikliSayiGirisi;
        }

        private void BakiyeAlanlariniOlustur()
        {
            this.lblAnlikBakiyeBaslik = new Label();
            this.lblAnlikBakiyeTutar = new Label();

            this.lblAnlikBakiyeBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblAnlikBakiyeBaslik.Location = new System.Drawing.Point(20, 245);
            this.lblAnlikBakiyeBaslik.Size = new System.Drawing.Size(200, 25);
            this.lblAnlikBakiyeBaslik.Text = "Anlık Hesap Bakiyesi:";

            this.lblAnlikBakiyeTutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblAnlikBakiyeTutar.ForeColor = System.Drawing.Color.Green;
            this.lblAnlikBakiyeTutar.Location = new System.Drawing.Point(20, 275);
            this.lblAnlikBakiyeTutar.Size = new System.Drawing.Size(300, 40);
            this.lblAnlikBakiyeTutar.Text = "0,00 ₺";

            this.gbYatirmaCekme.Controls.Add(this.lblAnlikBakiyeBaslik);
            this.gbYatirmaCekme.Controls.Add(this.lblAnlikBakiyeTutar);
        }
        private void BakiyeGostergesiniYenile()
        {
            if (cmbMusteriHesaplari.SelectedItem != null)
            {
                Hesap secilenHesap = (Hesap)cmbMusteriHesaplari.SelectedItem;
                lblAnlikBakiyeTutar.Text = secilenHesap.Bakiye.ToString("C2"); 
            }
            else
            {
                lblAnlikBakiyeTutar.Text = "0,00 ₺";
            }
        }

        private void ArayuzKombolariniYenile()
        {
            cmbHesapSahibi.Items.Clear();
            cmbIslemMusteri.Items.Clear();
            cmbHavaleGonderen.Items.Clear();
            cmbHesapSahibi.DisplayMember = "BilgiOzeti";
            cmbIslemMusteri.DisplayMember = "BilgiOzeti";
            cmbHavaleGonderen.DisplayMember = "BilgiOzeti";

            foreach (var m in Banka.Musteriler)
            {
                cmbHesapSahibi.Items.Add(m);
                cmbIslemMusteri.Items.Add(m);
                cmbHavaleGonderen.Items.Add(m);
            }
        }

        private void rbMusteriTipi_CheckedChanged(object sender, EventArgs e)
        {
            PanelGuncelle();
        }

        private void PanelGuncelle()
        {
            pnlBireysel.Visible = rbBireysel.Checked;
            pnlTicari.Visible = rbTicari.Checked;
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteriNo.Text) || string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Müşteri No, Ad ve Soyad alanları boş geçilemez!", "Eksik Giriş");
                return;
            }

            Musteri yeniMusteri;
            if (rbBireysel.Checked)
            {
                yeniMusteri = new BireyselMusteri(txtMusteriNo.Text, txtAd.Text, txtSoyad.Text, txtTCKN.Text);
            }
            else
            {
                yeniMusteri = new TicariMusteri(txtMusteriNo.Text, txtAd.Text, txtSoyad.Text, txtVergiNo.Text, txtSirketAdi.Text);
            }

            if (Banka.MusteriEkle(yeniMusteri))
            {
                MessageBox.Show("Müşteri başarıyla sisteme kaydedildi.", "Başarılı");
                ArayuzKombolariniYenile();
                txtMusteriNo.Clear(); txtAd.Clear(); txtSoyad.Clear(); txtTCKN.Clear(); txtVergiNo.Clear(); txtSirketAdi.Clear();
            }
            else
            {
                MessageBox.Show("Hata: Bu müşteri numarası sistemde zaten mevcut!");
            }
        }

        private void btnHesapAc_Click(object sender, EventArgs e)
        {
            if (cmbHesapSahibi.SelectedItem == null || string.IsNullOrWhiteSpace(txtHesapNo.Text))
            {
                MessageBox.Show("Lütfen bir müşteri seçin ve benzersiz bir hesap numarası girin!");
                return;
            }

            Musteri secilenMusteri = (Musteri)cmbHesapSahibi.SelectedItem;
            string hNo = txtHesapNo.Text;
            decimal baslangicBakiye = string.IsNullOrWhiteSpace(txtIlkBakiye.Text) ? 0m : Convert.ToDecimal(txtIlkBakiye.Text);

            Hesap yeniHesap = new VadesizHesap(hNo, baslangicBakiye);

            if (baslangicBakiye > 0)
            {
                yeniHesap.Islemler.Add(new Islem(baslangicBakiye, IslemTuru.ParaYatirma, "Hesap açılış başlangıç bakiyesi aktarıldı."));
            }

            if (Banka.HesapEkle(secilenMusteri, yeniHesap))
            {
                MessageBox.Show("Mevduat hesabı başarıyla açıldı ve dökümü başlatıldı.", "Başarılı");
                txtHesapNo.Clear();
                txtIlkBakiye.Clear();
            }
            else
            {
                MessageBox.Show("Hata: Bu hesap numarası banka genelinde zaten kullanımda!");
            }
        }

        private void cmbIslemMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbIslemMusteri.SelectedItem == null) return;
            Musteri m = (Musteri)cmbIslemMusteri.SelectedItem;

            cmbMusteriHesaplari.Items.Clear();

            foreach (var h in m.Hesaplar)
            {
                cmbMusteriHesaplari.Items.Add(h);
            }
            BakiyeGostergesiniYenile();
        }

        private void cmbMusteriHesaplari_SelectedIndexChanged(object sender, EventArgs e)
        {
            BakiyeGostergesiniYenile();
        }

        private void btnParaYatirma_Click(object sender, EventArgs e)
        {
            if (cmbMusteriHesaplari.SelectedItem == null || string.IsNullOrWhiteSpace(txtFinansTutar.Text)) return;

            Hesap h = (Hesap)cmbMusteriHesaplari.SelectedItem;
            decimal tutar = Convert.ToDecimal(txtFinansTutar.Text);

            h.ParaYatir(tutar);
            h.Islemler.Add(new Islem(tutar, IslemTuru.ParaYatirma, "Vezneden hesaba nakit para yatırıldı."));

            MessageBox.Show($"Para başarıyla yatırıldı. Güncel Bakiye: {h.Bakiye:C2}");
            txtFinansTutar.Clear();

            BakiyeGostergesiniYenile();
            ArayuzFinansGosterimYenile();
        }

        private void btnParaCek_Click(object sender, EventArgs e)
        {
            if (cmbMusteriHesaplari.SelectedItem == null || string.IsNullOrWhiteSpace(txtFinansTutar.Text)) return;

            Hesap h = (Hesap)cmbMusteriHesaplari.SelectedItem;
            decimal tutar = Convert.ToDecimal(txtFinansTutar.Text);

            if (h.ParaCek(tutar))
            {
                h.Islemler.Add(new Islem(tutar, IslemTuru.ParaCekme, "Hesaptan nakit para çekildi."));
                MessageBox.Show($"Para çekme onaylandı. Güncel Bakiye: {h.Bakiye:C2}");
                txtFinansTutar.Clear();

                BakiyeGostergesiniYenile();
                ArayuzFinansGosterimYenile();
            }
            else
            {
                MessageBox.Show("İşlem Reddedildi! Hesap bakiyesi yetersiz veya günlük limit sınırı aşıldı.", "Banka Onay Reddi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHavaleGonder_Click(object sender, EventArgs e)
        {
            if (cmbHavaleGonderen.SelectedItem == null || string.IsNullOrWhiteSpace(txtHavaleGonderenHesapNo.Text) ||
                string.IsNullOrWhiteSpace(txtHavaleAliciHesapNo.Text) || string.IsNullOrWhiteSpace(txtHavaleTutar.Text))
            {
                MessageBox.Show("Lütfen havale alanlarını eksiksiz doldurunuz!");
                return;
            }

            Musteri gonderenM = (Musteri)cmbHavaleGonderen.SelectedItem;
            Hesap gonderenH = gonderenM.Hesaplar.FirstOrDefault(x => x.HesapNo == txtHavaleGonderenHesapNo.Text);

            if (gonderenH == null)
            {
                MessageBox.Show("Girilen hesap numarası seçilen gönderen müşteriye ait değil!");
                return;
            }

            decimal tutar = Convert.ToDecimal(txtHavaleTutar.Text);
            string aliciNo = txtHavaleAliciHesapNo.Text;

            string sonuc = Banka.HavaleYap(gonderenM, gonderenH, aliciNo, tutar);

            if (sonuc == "Başarılı")
            {
                MessageBox.Show("Havale transferi başarıyla gerçekleştirildi.", "Başarılı");
                txtHavaleGonderenHesapNo.Clear(); txtHavaleAliciHesapNo.Clear(); txtHavaleTutar.Clear();
                BakiyeGostergesiniYenile();
            }
            else
            {
                MessageBox.Show(sonuc, "Havale Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHesapOzetiListele_Click(object sender, EventArgs e)
        {
            if (cmbMusteriHesaplari.SelectedItem == null)
            {
                MessageBox.Show("Lütfen öncelikle 'Finansal İşlemler' sekmesinden bir müşteri ve hesap seçiniz!");
                return;
            }

            Hesap h = (Hesap)cmbMusteriHesaplari.SelectedItem;
            DateTime bas = dtpBaslangic.Value.Date;
            DateTime bit = dtpBitis.Value.Date.AddDays(1).AddTicks(-1);

            var filtrelenmisIslemler = h.Islemler
                .Where(x => x.IslemTarihi >= bas && x.IslemTarihi <= bit)
                .ToList();

            dgvHesapOzeti.DataSource = null;
            dgvHesapOzeti.DataSource = filtrelenmisIslemler;
        }

        private void btnBankaRaporuGuncelle_Click(object sender, EventArgs e)
        {
            var raporVerisi = new List<object>
            {
                new { Rapor_Detayi = "Bankadaki Toplam Mevduat Havuzu", Tutar = Banka.BankadakiToplamNakit.ToString("C2") },
                new { Rapor_Detayi = "Toplanan Toplam Havale Komisyon Karı", Tutar = Banka.ToplamToplananHavaleUcreti.ToString("C2") }
            };

            dgvBankaGenelRapor.DataSource = null;
            dgvBankaGenelRapor.DataSource = raporVerisi;
        }

        private void ArayuzFinansGosterimYenile()
        {
            int idx = cmbIslemMusteri.SelectedIndex;
            cmbIslemMusteri.SelectedIndex = -1;
            cmbIslemMusteri.SelectedIndex = idx;
        }

        private void SadeceSayiGirisi(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void OndalikliSayiGirisi(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ',')) e.Handled = true;
        }

        private void lnkGitHub_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://github.com/nevrasarsar/BankOtomation", 
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Link açılırken bir hata oluştu: " + ex.Message);
            }
        }
    }
}