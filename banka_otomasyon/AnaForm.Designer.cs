namespace banka_otomasyon
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tcAnaYapisi = new System.Windows.Forms.TabControl();
            this.tpMusteriIslemleri = new System.Windows.Forms.TabPage();
            this.gbMusteriEkle = new System.Windows.Forms.GroupBox();
            this.rbBireysel = new System.Windows.Forms.RadioButton();
            this.rbTicari = new System.Windows.Forms.RadioButton();
            this.lblMusteriNo = new System.Windows.Forms.Label();
            this.txtMusteriNo = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.pnlBireysel = new System.Windows.Forms.Panel();
            this.lblTCKN = new System.Windows.Forms.Label();
            this.txtTCKN = new System.Windows.Forms.TextBox();
            this.pnlTicari = new System.Windows.Forms.Panel();
            this.lblVergiNo = new System.Windows.Forms.Label();
            this.txtVergiNo = new System.Windows.Forms.TextBox();
            this.lblSirketAdi = new System.Windows.Forms.Label();
            this.txtSirketAdi = new System.Windows.Forms.TextBox();
            this.btnMusteriEkle = new System.Windows.Forms.Button();

            this.tpHesapIslemleri = new System.Windows.Forms.TabPage();
            this.gbHesapAc = new System.Windows.Forms.GroupBox();
            this.lblHesapSahibi = new System.Windows.Forms.Label();
            this.cmbHesapSahibi = new System.Windows.Forms.ComboBox();
            this.lblHesapNo = new System.Windows.Forms.Label();
            this.txtHesapNo = new System.Windows.Forms.TextBox();
            this.lblIlkBakiye = new System.Windows.Forms.Label();
            this.txtIlkBakiye = new System.Windows.Forms.TextBox();
            this.btnHesapAc = new System.Windows.Forms.Button();

            this.tpFinansalIslemler = new System.Windows.Forms.TabPage();
            this.gbYatirmaCekme = new System.Windows.Forms.GroupBox();
            this.lblIslemMusteri = new System.Windows.Forms.Label();
            this.cmbIslemMusteri = new System.Windows.Forms.ComboBox();
            this.lblMusteriHesaplari = new System.Windows.Forms.Label();
            this.cmbMusteriHesaplari = new System.Windows.Forms.ComboBox();
            this.lblFinansTutar = new System.Windows.Forms.Label();
            this.txtFinansTutar = new System.Windows.Forms.TextBox();
            this.btnParaYatır = new System.Windows.Forms.Button();
            this.btnParaCek = new System.Windows.Forms.Button();
            this.gbHavaleYap = new System.Windows.Forms.GroupBox();
            this.lblHavaleGonderen = new System.Windows.Forms.Label();
            this.cmbHavaleGonderen = new System.Windows.Forms.ComboBox();
            this.lblHavaleGonderenHesapNo = new System.Windows.Forms.Label();
            this.txtHavaleGonderenHesapNo = new System.Windows.Forms.TextBox();
            this.lblHavaleAliciHesapNo = new System.Windows.Forms.Label();
            this.txtHavaleAliciHesapNo = new System.Windows.Forms.TextBox();
            this.lblHavaleTutar = new System.Windows.Forms.Label();
            this.txtHavaleTutar = new System.Windows.Forms.TextBox();
            this.btnHavaleGonder = new System.Windows.Forms.Button();

            this.tpHesapOzetiVeRaporlar = new System.Windows.Forms.TabPage();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnHesapOzetiListele = new System.Windows.Forms.Button();
            this.dgvHesapOzeti = new System.Windows.Forms.DataGridView();
            this.btnBankaRaporuGuncelle = new System.Windows.Forms.Button();
            this.dgvBankaGenelRapor = new System.Windows.Forms.DataGridView();

            this.tcAnaYapisi.SuspendLayout();
            this.tpMusteriIslemleri.SuspendLayout();
            this.gbMusteriEkle.SuspendLayout();
            this.pnlBireysel.SuspendLayout();
            this.pnlTicari.SuspendLayout();
            this.tpHesapIslemleri.SuspendLayout();
            this.gbHesapAc.SuspendLayout();
            this.tpFinansalIslemler.SuspendLayout();
            this.gbYatirmaCekme.SuspendLayout();
            this.gbHavaleYap.SuspendLayout();
            this.tpHesapOzetiVeRaporlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesapOzeti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBankaGenelRapor)).BeginInit();
            this.SuspendLayout();

            // 
            // tcAnaYapisi
            // 
            this.tcAnaYapisi.Controls.Add(this.tpMusteriIslemleri);
            this.tcAnaYapisi.Controls.Add(this.tpHesapIslemleri);
            this.tcAnaYapisi.Controls.Add(this.tpFinansalIslemler);
            this.tcAnaYapisi.Controls.Add(this.tpHesapOzetiVeRaporlar);
            this.tcAnaYapisi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcAnaYapisi.Location = new System.Drawing.Point(0, 0);
            this.tcAnaYapisi.Size = new System.Drawing.Size(850, 550);
            this.tcAnaYapisi.TabIndex = 0;

            // 
            // tpMusteriIslemleri
            // 
            this.tpMusteriIslemleri.Controls.Add(this.gbMusteriEkle);
            this.tpMusteriIslemleri.Text = "Müşteri İşlemleri";

            // 
            // gbMusteriEkle
            // 
            this.gbMusteriEkle.Controls.Add(this.rbBireysel);
            this.gbMusteriEkle.Controls.Add(this.rbTicari);
            this.gbMusteriEkle.Controls.Add(this.lblMusteriNo);
            this.gbMusteriEkle.Controls.Add(this.txtMusteriNo);
            this.gbMusteriEkle.Controls.Add(this.lblAd);
            this.gbMusteriEkle.Controls.Add(this.txtAd);
            this.gbMusteriEkle.Controls.Add(this.lblSoyad);
            this.gbMusteriEkle.Controls.Add(this.txtSoyad);
            this.gbMusteriEkle.Controls.Add(this.pnlBireysel);
            this.gbMusteriEkle.Controls.Add(this.pnlTicari);
            this.gbMusteriEkle.Controls.Add(this.btnMusteriEkle);
            this.gbMusteriEkle.Location = new System.Drawing.Point(20, 20);
            this.gbMusteriEkle.Size = new System.Drawing.Size(790, 450);
            this.gbMusteriEkle.Text = "Yeni Müşteri Tanımlama Ekranı";

            this.rbBireysel.Location = new System.Drawing.Point(30, 30);
            this.rbBireysel.Size = new System.Drawing.Size(130, 24);
            this.rbBireysel.Text = "Bireysel Müşteri";
            this.rbBireysel.Checked = true;
            this.rbBireysel.CheckedChanged += new System.EventHandler(this.rbMusteriTipi_CheckedChanged);

            this.rbTicari.Location = new System.Drawing.Point(180, 30);
            this.rbTicari.Size = new System.Drawing.Size(130, 24);
            this.rbTicari.Text = "Ticari Müşteri";

            this.lblMusteriNo.Location = new System.Drawing.Point(30, 80); this.lblMusteriNo.Text = "Müşteri No (*):";
            this.txtMusteriNo.Location = new System.Drawing.Point(150, 77); this.txtMusteriNo.Size = new System.Drawing.Size(180, 22);

            this.lblAd.Location = new System.Drawing.Point(30, 120); this.lblAd.Text = "Ad (*):";
            this.txtAd.Location = new System.Drawing.Point(150, 117); this.txtAd.Size = new System.Drawing.Size(180, 22);

            this.lblSoyad.Location = new System.Drawing.Point(30, 160); this.lblSoyad.Text = "Soyad (*):";
            this.txtSoyad.Location = new System.Drawing.Point(150, 157); this.txtSoyad.Size = new System.Drawing.Size(180, 22);

            // pnlBireysel
            this.pnlBireysel.Location = new System.Drawing.Point(30, 200);
            this.pnlBireysel.Size = new System.Drawing.Size(350, 60);
            this.lblTCKN.Location = new System.Drawing.Point(0, 10); this.lblTCKN.Text = "T.C. Kimlik No:";
            this.txtTCKN.Location = new System.Drawing.Point(120, 7); this.txtTCKN.Size = new System.Drawing.Size(180, 22);
            this.pnlBireysel.Controls.Add(this.lblTCKN);
            this.pnlBireysel.Controls.Add(this.txtTCKN);

            // pnlTicari
            this.pnlTicari.Location = new System.Drawing.Point(30, 200);
            this.pnlTicari.Size = new System.Drawing.Size(350, 100);
            this.lblVergiNo.Location = new System.Drawing.Point(0, 10); this.lblVergiNo.Text = "Vergi Numarası:";
            this.txtVergiNo.Location = new System.Drawing.Point(120, 7); this.txtVergiNo.Size = new System.Drawing.Size(180, 22);
            this.lblSirketAdi.Location = new System.Drawing.Point(0, 50); this.lblSirketAdi.Text = "Şirket Ünvanı:";
            this.txtSirketAdi.Location = new System.Drawing.Point(120, 47); this.txtSirketAdi.Size = new System.Drawing.Size(180, 22);
            this.pnlTicari.Controls.Add(this.lblVergiNo);
            this.pnlTicari.Controls.Add(this.txtVergiNo);
            this.pnlTicari.Controls.Add(this.lblSirketAdi);
            this.pnlTicari.Controls.Add(this.txtSirketAdi);

            this.btnMusteriEkle.Location = new System.Drawing.Point(150, 330);
            this.btnMusteriEkle.Size = new System.Drawing.Size(180, 35);
            this.btnMusteriEkle.Text = "Sisteme Kaydet";
            this.btnMusteriEkle.Click += new System.EventHandler(this.btnMusteriEkle_Click);

            // 
            // tpHesapIslemleri
            // 
            this.tpHesapIslemleri.Controls.Add(this.gbHesapAc);
            this.tpHesapIslemleri.Text = "Hesap İşlemleri";

            // gbHesapAc
            this.gbHesapAc.Location = new System.Drawing.Point(20, 20);
            this.gbHesapAc.Size = new System.Drawing.Size(790, 360);
            this.gbHesapAc.Text = "Müşteriye Bağlı Hesap Tanımlama";
            this.gbHesapAc.Controls.Add(this.lblHesapSahibi);
            this.gbHesapAc.Controls.Add(this.cmbHesapSahibi);
            this.gbHesapAc.Controls.Add(this.lblHesapNo);
            this.gbHesapAc.Controls.Add(this.txtHesapNo);
            this.gbHesapAc.Controls.Add(this.lblIlkBakiye);
            this.gbHesapAc.Controls.Add(this.txtIlkBakiye);
            this.gbHesapAc.Controls.Add(this.btnHesapAc);

            this.lblHesapSahibi.Location = new System.Drawing.Point(30, 45); this.lblHesapSahibi.Text = "Müşteri Kartı Seçin:";
            this.cmbHesapSahibi.Location = new System.Drawing.Point(180, 42);
            this.cmbHesapSahibi.Size = new System.Drawing.Size(450, 24);
            this.cmbHesapSahibi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblHesapNo.Location = new System.Drawing.Point(30, 105); this.lblHesapNo.Text = "Hesap Numarası:";
            this.txtHesapNo.Location = new System.Drawing.Point(180, 102);
            this.txtHesapNo.Size = new System.Drawing.Size(200, 22);

            this.lblIlkBakiye.Location = new System.Drawing.Point(30, 165); this.lblIlkBakiye.Text = "Başlangıç Bakiyesi:";
            this.txtIlkBakiye.Location = new System.Drawing.Point(180, 162);
            this.txtIlkBakiye.Size = new System.Drawing.Size(200, 22);

            this.btnHesapAc.Location = new System.Drawing.Point(180, 230);
            this.btnHesapAc.Size = new System.Drawing.Size(200, 40);
            this.btnHesapAc.Text = "Mevduat Hesabı Aç";
            this.btnHesapAc.Click += new System.EventHandler(this.btnHesapAc_Click);

            // 
            // tpFinansalIslemler
            // 
            this.tpFinansalIslemler.Controls.Add(this.gbYatirmaCekme);
            this.tpFinansalIslemler.Controls.Add(this.gbHavaleYap);
            this.tpFinansalIslemler.Text = "Finansal İşlemler";

            // gbYatirmaCekme
            this.gbYatirmaCekme.Location = new System.Drawing.Point(20, 20);
            this.gbYatirmaCekme.Size = new System.Drawing.Size(390, 450);
            this.gbYatirmaCekme.Text = "Kasa Para Çekme / Yatırma";
            this.gbYatirmaCekme.Controls.Add(this.lblIslemMusteri);
            this.gbYatirmaCekme.Controls.Add(this.cmbIslemMusteri);
            this.gbYatirmaCekme.Controls.Add(this.lblMusteriHesaplari);
            this.gbYatirmaCekme.Controls.Add(this.cmbMusteriHesaplari);
            this.gbYatirmaCekme.Controls.Add(this.lblFinansTutar);
            this.gbYatirmaCekme.Controls.Add(this.txtFinansTutar);
            this.gbYatirmaCekme.Controls.Add(this.btnParaYatır);
            this.gbYatirmaCekme.Controls.Add(this.btnParaCek);

            this.lblIslemMusteri.Location = new System.Drawing.Point(20, 40); this.lblIslemMusteri.Text = "Müşteri Seçin:";
            this.cmbIslemMusteri.Location = new System.Drawing.Point(130, 37);
            this.cmbIslemMusteri.Size = new System.Drawing.Size(240, 24);
            this.cmbIslemMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIslemMusteri.SelectedIndexChanged += new System.EventHandler(this.cmbIslemMusteri_SelectedIndexChanged);

            this.lblMusteriHesaplari.Location = new System.Drawing.Point(20, 90); this.lblMusteriHesaplari.Text = "Hesap Seçin:";
            this.cmbMusteriHesaplari.Location = new System.Drawing.Point(130, 87);
            this.cmbMusteriHesaplari.Size = new System.Drawing.Size(240, 24);
            this.cmbMusteriHesaplari.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteriHesaplari.SelectedIndexChanged += new System.EventHandler(this.cmbMusteriHesaplari_SelectedIndexChanged);

            this.lblFinansTutar.Location = new System.Drawing.Point(20, 140); this.lblFinansTutar.Text = "Tutar (TL):";
            this.txtFinansTutar.Location = new System.Drawing.Point(130, 137);
            this.txtFinansTutar.Size = new System.Drawing.Size(240, 22);

            // Butonların Yerleşimleri (Kaymaları Önlemek İçin Düzenlendi)
            this.btnParaYatır.Location = new System.Drawing.Point(130, 185);
            this.btnParaYatır.Size = new System.Drawing.Size(115, 38);
            this.btnParaYatır.Text = "Nakit Yatır";
            this.btnParaYatır.Click += new System.EventHandler(this.btnParaYatirma_Click);

            this.btnParaCek.Location = new System.Drawing.Point(255, 185);
            this.btnParaCek.Size = new System.Drawing.Size(115, 38);
            this.btnParaCek.Text = "Nakit Çek";
            this.btnParaCek.Click += new System.EventHandler(this.btnParaCek_Click);

            // gbHavaleYap
            this.gbHavaleYap.Location = new System.Drawing.Point(430, 20);
            this.gbHavaleYap.Size = new System.Drawing.Size(380, 450);
            this.gbHavaleYap.Text = "Banka Havale Transfer Merkezi";
            this.gbHavaleYap.Controls.Add(this.lblHavaleGonderen);
            this.gbHavaleYap.Controls.Add(this.cmbHavaleGonderen);
            this.gbHavaleYap.Controls.Add(this.lblHavaleGonderenHesapNo);
            this.gbHavaleYap.Controls.Add(this.txtHavaleGonderenHesapNo);
            this.gbHavaleYap.Controls.Add(this.lblHavaleAliciHesapNo);
            this.gbHavaleYap.Controls.Add(this.txtHavaleAliciHesapNo);
            this.gbHavaleYap.Controls.Add(this.lblHavaleTutar);
            this.gbHavaleYap.Controls.Add(this.txtHavaleTutar);
            this.gbHavaleYap.Controls.Add(this.btnHavaleGonder);

            this.lblHavaleGonderen.Location = new System.Drawing.Point(20, 40); this.lblHavaleGonderen.Text = "Gönderen Müşteri:";
            this.cmbHavaleGonderen.Location = new System.Drawing.Point(140, 37);
            this.cmbHavaleGonderen.Size = new System.Drawing.Size(220, 24);
            this.cmbHavaleGonderen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblHavaleGonderenHesapNo.Location = new System.Drawing.Point(20, 90); this.lblHavaleGonderenHesapNo.Text = "Kaynak Hesap:";
            this.txtHavaleGonderenHesapNo.Location = new System.Drawing.Point(140, 87);
            this.txtHavaleGonderenHesapNo.Size = new System.Drawing.Size(220, 22);

            this.lblHavaleAliciHesapNo.Location = new System.Drawing.Point(20, 140); this.lblHavaleAliciHesapNo.Text = "Alıcı Hesap No:";
            this.txtHavaleAliciHesapNo.Location = new System.Drawing.Point(140, 137);
            this.txtHavaleAliciHesapNo.Size = new System.Drawing.Size(220, 22);

            this.lblHavaleTutar.Location = new System.Drawing.Point(20, 190); this.lblHavaleTutar.Text = "Transfer Tutarı:";
            this.txtHavaleTutar.Location = new System.Drawing.Point(140, 187);
            this.txtHavaleTutar.Size = new System.Drawing.Size(220, 22);

            this.btnHavaleGonder.Location = new System.Drawing.Point(140, 240);
            this.btnHavaleGonder.Size = new System.Drawing.Size(220, 38);
            this.btnHavaleGonder.Text = "EFT/Havale Emri Ver";
            this.btnHavaleGonder.Click += new System.EventHandler(this.btnHavaleGonder_Click);

            // 
            // tpHesapOzetiVeRaporlar
            // 
            this.tpHesapOzetiVeRaporlar.Controls.Add(this.lblBaslangic);
            this.tpHesapOzetiVeRaporlar.Controls.Add(this.dtpBaslangic);
            this.tpHesapOzetiVeRaporlar.Controls.Add(this.lblBitis);
            this.tpHesapOzetiVeRaporlar.Controls.Add(this.dtpBitis);
            this.tpHesapOzetiVeRaporlar.Controls.Add(this.btnHesapOzetiListele);
            this.tpHesapOzetiVeRaporlar.Controls.Add(this.dgvHesapOzeti);
            this.tpHesapOzetiVeRaporlar.Controls.Add(this.btnBankaRaporuGuncelle);
            this.tpHesapOzetiVeRaporlar.Controls.Add(this.dgvBankaGenelRapor);
            this.tpHesapOzetiVeRaporlar.Text = "Hesap Özeti & Banka Raporları";

            this.lblBaslangic.Location = new System.Drawing.Point(20, 20);
            this.lblBaslangic.Size = new System.Drawing.Size(80, 22);
            this.lblBaslangic.Text = "Başlangıç:";

            this.dtpBaslangic.Location = new System.Drawing.Point(100, 17);
            this.dtpBaslangic.Size = new System.Drawing.Size(130, 22);
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblBitis.Location = new System.Drawing.Point(260, 20);
            this.lblBitis.Size = new System.Drawing.Size(40, 22);
            this.lblBitis.Text = "Bitiş:";

            this.dtpBitis.Location = new System.Drawing.Point(310, 17); 
            this.dtpBitis.Size = new System.Drawing.Size(130, 22); 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.btnHesapOzetiListele.Location = new System.Drawing.Point(480, 14);
            this.btnHesapOzetiListele.Size = new System.Drawing.Size(180, 28);
            this.btnHesapOzetiListele.Text = "Seçili Hesap Özetini Çek";
            this.btnHesapOzetiListele.Click += new System.EventHandler(this.btnHesapOzetiListele_Click);

            this.dgvHesapOzeti.Location = new System.Drawing.Point(20, 60);
            this.dgvHesapOzeti.Size = new System.Drawing.Size(795, 180);
            this.dgvHesapOzeti.AllowUserToAddRows = false;
            this.dgvHesapOzeti.ReadOnly = true;
            this.dgvHesapOzeti.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.btnBankaRaporuGuncelle.Location = new System.Drawing.Point(20, 260);
            this.btnBankaRaporuGuncelle.Size = new System.Drawing.Size(280, 30);
            this.btnBankaRaporuGuncelle.Text = "Banka Gelir-Gider Havuz Raporunu Hesapla";
            this.btnBankaRaporuGuncelle.Click += new System.EventHandler(this.btnBankaRaporuGuncelle_Click);

            this.dgvBankaGenelRapor.Location = new System.Drawing.Point(20, 300);
            this.dgvBankaGenelRapor.Size = new System.Drawing.Size(795, 140);
            this.dgvBankaGenelRapor.AllowUserToAddRows = false;
            this.dgvBankaGenelRapor.ReadOnly = true;
            this.dgvBankaGenelRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // AnaForm Özellikleri
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 550);
            this.Controls.Add(this.tcAnaYapisi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İzmir Bakırçay Üniversitesi - Banka Otomasyon Sistemi";
            this.Load += new System.EventHandler(this.AnaForm_Load);

            this.tcAnaYapisi.ResumeLayout(false);
            this.tpMusteriIslemleri.ResumeLayout(false);
            this.gbMusteriEkle.ResumeLayout(false);
            this.gbMusteriEkle.PerformLayout();
            this.pnlBireysel.ResumeLayout(false);
            this.pnlBireysel.PerformLayout();
            this.pnlTicari.ResumeLayout(false);
            this.pnlTicari.PerformLayout();
            this.tpHesapIslemleri.ResumeLayout(false);
            this.gbHesapAc.ResumeLayout(false);
            this.gbHesapAc.PerformLayout();
            this.tpFinansalIslemler.ResumeLayout(false);
            this.gbYatirmaCekme.ResumeLayout(false);
            this.gbYatirmaCekme.PerformLayout();
            this.gbHavaleYap.ResumeLayout(false);
            this.gbHavaleYap.PerformLayout();
            this.tpHesapOzetiVeRaporlar.ResumeLayout(false);
            this.tpHesapOzetiVeRaporlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesapOzeti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBankaGenelRapor)).EndInit();
            this.ResumeLayout(false);

            this.lnkGitHub = new System.Windows.Forms.LinkLabel();
            this.lnkGitHub.AutoSize = true;
            this.lnkGitHub.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular);
            this.lnkGitHub.LinkColor = System.Drawing.Color.MediumPurple;
            this.lnkGitHub.ActiveLinkColor = System.Drawing.Color.Plum;
            this.lnkGitHub.Location = new System.Drawing.Point(20, 492);
            this.lnkGitHub.Size = new System.Drawing.Size(250, 18);
            this.lnkGitHub.TabIndex = 99;
            this.lnkGitHub.TabStop = true;
            this.lnkGitHub.Text = "Proje Kaynak Kodları (GitHub)";
            this.lnkGitHub.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkGitHub_LinkClicked);
            this.Controls.Add(this.lnkGitHub);
            this.lnkGitHub.BringToFront();
        }

        #endregion

        private System.Windows.Forms.TabControl tcAnaYapisi;
        private System.Windows.Forms.TabPage tpMusteriIslemleri;
        private System.Windows.Forms.GroupBox gbMusteriEkle;
        private System.Windows.Forms.RadioButton rbBireysel;
        private System.Windows.Forms.RadioButton rbTicari;
        private System.Windows.Forms.Label lblMusteriNo;
        private System.Windows.Forms.TextBox txtMusteriNo;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Panel pnlBireysel;
        private System.Windows.Forms.Label lblTCKN;
        private System.Windows.Forms.TextBox txtTCKN;
        private System.Windows.Forms.Panel pnlTicari;
        private System.Windows.Forms.Label lblVergiNo;
        private System.Windows.Forms.TextBox txtVergiNo;
        private System.Windows.Forms.Label lblSirketAdi;
        private System.Windows.Forms.TextBox txtSirketAdi;
        private System.Windows.Forms.Button btnMusteriEkle;

        private System.Windows.Forms.TabPage tpHesapIslemleri;
        private System.Windows.Forms.GroupBox gbHesapAc;
        private System.Windows.Forms.Label lblHesapSahibi;
        private System.Windows.Forms.ComboBox cmbHesapSahibi;
        private System.Windows.Forms.Label lblHesapNo;
        private System.Windows.Forms.TextBox txtHesapNo;
        private System.Windows.Forms.Label lblIlkBakiye;
        private System.Windows.Forms.TextBox txtIlkBakiye;
        private System.Windows.Forms.Button btnHesapAc;

        private System.Windows.Forms.TabPage tpFinansalIslemler;
        private System.Windows.Forms.GroupBox gbYatirmaCekme;
        private System.Windows.Forms.Label lblIslemMusteri;
        private System.Windows.Forms.ComboBox cmbIslemMusteri;
        private System.Windows.Forms.Label lblMusteriHesaplari;
        private System.Windows.Forms.ComboBox cmbMusteriHesaplari;
        private System.Windows.Forms.Label lblFinansTutar;
        private System.Windows.Forms.TextBox txtFinansTutar;
        private System.Windows.Forms.Button btnParaYatır;
        private System.Windows.Forms.Button btnParaCek;
        private System.Windows.Forms.GroupBox gbHavaleYap;
        private System.Windows.Forms.Label lblHavaleGonderen;
        private System.Windows.Forms.ComboBox cmbHavaleGonderen;
        private System.Windows.Forms.Label lblHavaleGonderenHesapNo;
        private System.Windows.Forms.TextBox txtHavaleGonderenHesapNo;
        private System.Windows.Forms.Label lblHavaleAliciHesapNo;
        private System.Windows.Forms.TextBox txtHavaleAliciHesapNo;
        private System.Windows.Forms.Label lblHavaleTutar;
        private System.Windows.Forms.TextBox txtHavaleTutar;
        private System.Windows.Forms.Button btnHavaleGonder;

        private System.Windows.Forms.TabPage tpHesapOzetiVeRaporlar;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnHesapOzetiListele;
        private System.Windows.Forms.DataGridView dgvHesapOzeti;
        private System.Windows.Forms.Button btnBankaRaporuGuncelle;
        private System.Windows.Forms.DataGridView dgvBankaGenelRapor;
        private System.Windows.Forms.LinkLabel lnkGitHub;
    }
}