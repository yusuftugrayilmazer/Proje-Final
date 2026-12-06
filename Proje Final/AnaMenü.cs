using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Proje_Final
{
    public partial class AnaMenü : Form
    {
        public AnaMenü()
        {
            InitializeComponent();

        }




        private void AdetDegistir_Click(object sender, EventArgs e)
        {
            // 1. Tıklanan "Ekle" butonunu yakalıyoruz (İster pizza ister burger butonu olsun)
            Button tiklananButon = (Button)sender;

            // 2. Butonun içinde bulunduğu GroupBox'ı otomatik buluyoruz
            GroupBox urunKutusu = tiklananButon.Parent as GroupBox;
            if (urunKutusu == null) return;

            // 3. Ürün adını direkt GroupBox başlığından alıyoruz ("Cheeseburger", "Margherita Pizza" vb.)
            string urunAdi = urunKutusu.Text;

            Label lblFiyat = null;
            Label lblAdet = null;

            // 4. Kutunun içindeki 'fiyat' ve 'adet' Tag'li olan label'ları buluyoruz
            foreach (Control eleman in urunKutusu.Controls)
            {
                if (eleman is Label lbl)
                {
                    if (lbl.Tag?.ToString() == "fiyat") lblFiyat = lbl;
                    if (lbl.Tag?.ToString() == "adet") lblAdet = lbl;
                }
            }

            if (lblFiyat != null && lblAdet != null)
            {
                // 5. Adet kontrolü
                int eklenecekAdet = int.TryParse(lblAdet.Text, out int sayi) ? sayi : 0;
                if (eklenecekAdet == 0)
                {
                    MessageBox.Show("Lütfen önce adet belirtiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 6. Fiyat metnini temizleyip sayıya çeviriyoruz
                string temizFiyat = lblFiyat.Text.Replace("Fiyat:", "").Replace("TL", "").Trim();
                int tekilFiyat = int.TryParse(temizFiyat, out int fiyat) ? fiyat : 0;

                bool urunBulundu = false;

                // 7. Sağdaki Siparişler tablosunda (ListView) bu ürün zaten var mı kontrolü
                foreach (ListViewItem satir in listViewSiparisler.Items)
                {
                    // Eğer tablonun 1. sütunundaki isim, eklediğimiz burger/pizza ismiyle uyuşuyorsa
                    if (satir.Text == urunAdi)
                    {
                        int mevcutAdet = int.Parse(satir.SubItems[1].Text);
                        int yeniAdet = mevcutAdet + eklenecekAdet;
                        int yeniToplamFiyat = tekilFiyat * yeniAdet;

                        // Tablodaki değerleri güncelliyoruz
                        satir.SubItems[1].Text = yeniAdet.ToString();
                        satir.SubItems[2].Text = $"{yeniToplamFiyat} TL";

                        urunBulundu = true;
                        break;
                    }
                }

                // 8. Ürün tabloda yoksa sıfırdan satır ekliyoruz
                if (!urunBulundu)
                {
                    int toplamFiyat = tekilFiyat * eklenecekAdet;

                    ListViewItem yeniSatir = new ListViewItem(urunAdi); // Ürün Adı
                    yeniSatir.SubItems.Add(eklenecekAdet.ToString());   // Adet
                    yeniSatir.SubItems.Add($"{toplamFiyat} TL");       // Fiyat

                    listViewSiparisler.Items.Add(yeniSatir);
                }

                // 9. İşlem bitince ortadaki adet değerini sıfırla
                lblAdet.Text = "0";

                // 10. Alttaki Toplam Tutarı otomatik güncelle
                SepetToplaminiGuncelle();
            }
        }











        private void SepetToplaminiGuncelle()
        {
            int genelToplam = 0;

            // Tablodaki (ListView) tüm satırları tek tek dönüyoruz
            foreach (ListViewItem satir in listViewSiparisler.Items)
            {
                // 3. sütundaki (Fiyat sütunu) metni alıyoruz (Örn: "1500 TL" veya "500 TL")
                string fiyatMetni = satir.SubItems[2].Text;

                // Metnin içindeki "TL" kelimesini temizleyip sadece sayı kalmasını sağlıyoruz
                fiyatMetni = fiyatMetni.Replace("TL", "").Trim();

                // Kalan temiz metni sayıya çevirip genel toplama ekliyoruz
                if (int.TryParse(fiyatMetni, out int satirFiyati))
                {
                    genelToplam += satirFiyati;
                }
            }

            // Hesaplanan büyük toplamı alttaki etiketimize yazdırıyoruz
            lblToplamTutar.Text = $"Toplam Tutar: {genelToplam} TL";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            // 1. Sağ taraftaki sipariş tablosunun içindeki tüm satırları siler
            listViewSiparisler.Items.Clear();

            // 2. Alttaki toplam tutar yazısını sıfırlar
            lblToplamTutar.Text = "Toplam Tutar: 0 TL";
        }

        private void btnSecileniSil_Click(object sender, EventArgs e)
        {
            // 1. Kullanıcı listeden bir şey seçmiş mi kontrol ediyoruz
            if (listViewSiparisler.SelectedItems.Count > 0)
            {
                if (listViewSiparisler.SelectedItems.Count > 0)
                {
                    // Kullanıcıya silmek istediğinden emin mi diye sorabiliriz (Opsiyonel ama profesyonelce olur)
                    DialogResult Onay = MessageBox.Show("Seçili siparişi silmek istediğinize emin misiniz?",
                        "Sipariş İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    // 2. Seçili olan ilk satırı tablodan siliyoruz
                    listViewSiparisler.SelectedItems[0].Remove();

                    // 3. Sipariş silindiği için alttaki toplam tutarı yeniden hesaplatıyoruz
                    SepetToplaminiGuncelle();
                }
            }
            else
            {
                // Eğer listeden hiçbir satıra tıklamadan butona bastıysa uyaralım
                MessageBox.Show("Lütfen silmek istediğiniz siparişin üzerine tıklayarak seçiniz!",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void BtnOrtakEkle_Click(object sender, EventArgs e)
        {
            Button tiklananButon = (Button)sender;
            Control anaKutu = tiklananButon.Parent; // Butonun içinde olduğu paneli/kutuyu buluyoruz
            if (anaKutu == null) return;

            string urunAdi = "";
            int tekilFiyat = 0;
            Label lblAdet = null;

            Label lblUrunAdi = null;
            Label lblUrunFiyat = null;

            // --- 1. YÖNTEM: İÇECEK / APARATİF (2 AYRI LABEL) KONTROLÜ ---
            foreach (Control eleman in anaKutu.Controls)
            {
                if (eleman is Label lbl)
                {
                    // Ortak adet etiketini bul (Hangi satıra tıklandıysa onun hizasındakini seçer)
                    if (lbl.Tag?.ToString() == "adet" && Math.Abs(lbl.Top - tiklananButon.Top) < 15)
                    {
                        lblAdet = lbl;
                    }
                    // Ürün adını tutan etiketi bul
                    if (lbl.Tag?.ToString() == "icecek_adi" && Math.Abs(lbl.Top - tiklananButon.Top) < 15)
                    {
                        lblUrunAdi = lbl;
                    }
                    // Fiyatı tutan etiketi bul
                    if (lbl.Tag?.ToString() == "icecek_fiyat" && Math.Abs(lbl.Top - tiklananButon.Top) < 15)
                    {
                        lblUrunFiyat = lbl;
                    }
                }
            }

            // Eğer 2 ayrı label yapısı başarıyla bulunduysa verileri çekiyoruz
            if (lblUrunAdi != null && lblUrunFiyat != null && lblAdet != null)
            {
                urunAdi = lblUrunAdi.Text.Trim();
                string temizFiyat = lblUrunFiyat.Text.Replace("TL", "").Trim();
                int.TryParse(temizFiyat, out tekilFiyat);
            }
            // --- 2. YÖNTEM: ESKİ PİZZA VE BURGER (GROUPBOX BAŞLIĞI) KONTROLÜ ---
            else if (anaKutu is GroupBox && !string.IsNullOrEmpty(anaKutu.Text))
            {
                urunAdi = anaKutu.Text; // Pizza/Burger adı direkt GroupBox başlığında

                foreach (Control eleman in anaKutu.Controls)
                {
                    if (eleman is Label lbl)
                    {
                        if (lbl.Tag?.ToString() == "adet") lblAdet = lbl;
                        if (lbl.Tag?.ToString() == "fiyat")
                        {
                            string temizFiyat = lbl.Text.Replace("Fiyat:", "").Replace("TL", "").Trim();
                            int.TryParse(temizFiyat, out tekilFiyat);
                        }
                    }
                }
            }

            // --- SİPARİŞ LİSTESİNE (LISTVIEW) EKLEME ALANI ---
            if (!string.IsNullOrEmpty(urunAdi) && lblAdet != null && tekilFiyat > 0)
            {
                int eklenecekAdet = int.TryParse(lblAdet.Text, out int sayi) ? sayi : 0;
                if (eklenecekAdet == 0)
                {
                    MessageBox.Show("Lütfen önce adet belirtiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool urunBulundu = false;

                // Sağdaki tabloda ürün zaten ekli mi kontrol et
                foreach (ListViewItem satir in listViewSiparisler.Items)
                {
                    if (satir.Text == urunAdi)
                    {
                        int mevcutAdet = int.Parse(satir.SubItems[1].Text);
                        int yeniAdet = mevcutAdet + eklenecekAdet;
                        int yeniToplamFiyat = tekilFiyat * yeniAdet;

                        satir.SubItems[1].Text = yeniAdet.ToString();
                        satir.SubItems[2].Text = $"{yeniToplamFiyat} TL";

                        urunBulundu = true;
                        break;
                    }
                }

                // Ürün ilk defa ekleniyorsa
                if (!urunBulundu)
                {
                    int toplamFiyat = tekilFiyat * eklenecekAdet;

                    ListViewItem yeniSatir = new ListViewItem(urunAdi);
                    yeniSatir.SubItems.Add(eklenecekAdet.ToString());
                    yeniSatir.SubItems.Add($"{toplamFiyat} TL");

                    listViewSiparisler.Items.Add(yeniSatir);
                }

                // İşlem bitince adeti sıfırla ve genel sepet toplamını güncelle
                lblAdet.Text = "0";
                SepetToplaminiGuncelle();
            }
        }

        private void BtnAdetArttir_Click(object sender, EventArgs e)

        {
            // 1. Tıklanan "+" butonunu yakala
            Button tiklananButon = (Button)sender;

            // 2. Butonun içinde bulunduğu ana kutuyu bul
            Control anaKutu = tiklananButon.Parent;
            if (anaKutu == null) return;

            // 3. Kutunun içindeki tüm kontrolleri tara
            foreach (Control eleman in anaKutu.Controls)
            {
                if (eleman is Label lbl && lbl.Tag?.ToString() == "adet")
                {
                    // Sihirli Nokta: Sadece tıklanan butonla AYNI SATIRDA (aynı yükseklikte) olan Label'ı bul
                    if (Math.Abs(lbl.Top - tiklananButon.Top) < 15)
                    {
                        int mevcutAdet = int.TryParse(lbl.Text, out int sayi) ? sayi : 0;
                        mevcutAdet++; // Sayıyı 1 arttır

                        lbl.Text = mevcutAdet.ToString();
                        break; // Doğru label'ı bulup değiştirdiğimiz için döngüden çıkıyoruz
                    }
                }
            }
        }

        private void BtnAdetAzalt_Click(object sender, EventArgs e)
        {
            // 1. Tıklanan "-" butonunu yakala
            Button tiklananButon = (Button)sender;

            // 2. Butonun içinde bulunduğu ana kutuyu bul
            Control anaKutu = tiklananButon.Parent;
            if (anaKutu == null) return;

            // 3. Kutunun içindeki tüm kontrolleri tara
            foreach (Control eleman in anaKutu.Controls)
            {
                if (eleman is Label lbl && lbl.Tag?.ToString() == "adet")
                {
                    // Sihirli Nokta: Sadece tıklanan butonla AYNI SATIRDA (aynı yükseklikte) olan Label'ı bul
                    if (Math.Abs(lbl.Top - tiklananButon.Top) < 15)
                    {
                        int mevcutAdet = int.TryParse(lbl.Text, out int sayi) ? sayi : 0;

                        // Sıfırın altına düşmesini engelle
                        if (mevcutAdet > 0)
                        {
                            mevcutAdet--; // Sayıyı 1 azalt
                            lbl.Text = mevcutAdet.ToString();
                        }
                        break; // Doğru label'ı bulduğumuz için döngüden çıkıyoruz
                    }
                }
            }
        }

        private void AnaMenü_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'finalProjeDataSet9.Tbl_SiparisDetay' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.tbl_SiparisDetayTableAdapter2.Fill(this.finalProjeDataSet9.Tbl_SiparisDetay);

            // İlk açılışta sadece pizzalar açık gelsin
            pnlPizzalar.Visible = true;

            // Diğer tüm kategorileri başlangıçta gizliyoruz
            pnlBurgerler.Visible = false;
            pnlMakarnalar.Visible = false;
            pnlTostlar.Visible = false;
            pnlIceceklerAparatifler.Visible = false;

            // Tasarımda panelleri nereye koymuş olursan ol, 
            // hepsini tam pizza panelinin olduğu konuma üst üste eşitliyoruz.
            pnlBurgerler.Location = pnlPizzalar.Location;
            pnlMakarnalar.Location = pnlPizzalar.Location;
            pnlTostlar.Location = pnlPizzalar.Location;
            pnlIceceklerAparatifler.Location = pnlPizzalar.Location;

            // Boyutlarını da tam uyması için pizza paneline eşitliyoruz
            pnlBurgerler.Size = pnlPizzalar.Size;
            pnlMakarnalar.Size = pnlPizzalar.Size;
            pnlTostlar.Size = pnlPizzalar.Size;
            pnlIceceklerAparatifler.Size = pnlPizzalar.Size;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlPizzalar.Visible = true; // Sadece pizza açılsın

            pnlBurgerler.Visible = false;
            pnlMakarnalar.Visible = false;
            pnlTostlar.Visible = false;
            pnlIceceklerAparatifler.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlBurgerler.Visible = true; // Sadece burger açılsın

            pnlPizzalar.Visible = false;
            pnlMakarnalar.Visible = false;
            pnlTostlar.Visible = false;
            pnlIceceklerAparatifler.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pnlMakarnalar.Visible = true; // Sadece makarna açılsın

            pnlPizzalar.Visible = false;
            pnlBurgerler.Visible = false;
            pnlTostlar.Visible = false;
            pnlIceceklerAparatifler.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pnlTostlar.Visible = true; // Sadece tost açılsın

            pnlPizzalar.Visible = false;
            pnlBurgerler.Visible = false;
            pnlMakarnalar.Visible = false;
            pnlIceceklerAparatifler.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            pnlIceceklerAparatifler.Visible = true; // Sadece içecekler/aparatifler açılsın

            pnlPizzalar.Visible = false;
            pnlBurgerler.Visible = false;
            pnlMakarnalar.Visible = false;
            pnlTostlar.Visible = false;
        }

        private void btnSİparisiOnayla_Click(object sender, EventArgs e)
        {
            // Formundaki nesnenin adı 'Siparisler' olduğu için düzeltildi
            if (listViewSiparisler.Items.Count == 0)
            {
                MessageBox.Show("Sepetiniz boş! Lütfen önce ürün ekleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lütfen buradaki veritabanı adını kendi oluşturduğun isimle değiştir
            string baglantiCumlesi = "Data Source=.\\SQLEXPRESS;Initial Catalog=FinalProje;Integrated Security=True;";
            DateTime siparisTarihi = DateTime.Now;

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    // Tablo adın veritabanındaki gibi 'SiparisDetay' yapıldı
                    string sorgu = "INSERT INTO Tbl_SiparisDetay (UrunAdi, Adet, ToplamFiyat, Tarih) VALUES (@urunAdi, @adet, @toplamFiyat, @tarih)";

                    foreach (ListViewItem satir in listViewSiparisler.Items) //
                    {
                        using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("@urunAdi", satir.Text);
                            komut.Parameters.AddWithValue("@adet", int.Parse(satir.SubItems[1].Text));

                            // TL ifadesini temizleyip sayıya çeviriyoruz
                            string fiyatMetni = satir.SubItems[2].Text.Replace("TL", "").Trim();
                            komut.Parameters.AddWithValue("@toplamFiyat", int.Parse(fiyatMetni));
                            komut.Parameters.AddWithValue("@tarih", siparisTarihi);

                            komut.ExecuteNonQuery();
                        }
                    }

                    // 1. Önce sepeti arkada temizliyoruz
                    listViewSiparisler.Items.Clear(); //
                    lblToplamTutar.Text = "Toplam Tutar: 0 TL"; //

                    // 2. Şimdi yükleme ekranını açıyoruz (Timer 5 saniye sayacak)
                    OnayFormu onayEkrani = new OnayFormu();
                    onayEkrani.ShowDialog();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                this.Close();
                
            }
        }

        
    }
}
    

            
        




















