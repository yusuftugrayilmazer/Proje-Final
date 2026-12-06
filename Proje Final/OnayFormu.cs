using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje_Final
{
    public partial class OnayFormu : Form
    {
        private int gecenSure = 0; // Geçen süreyi takip etmek için bir değişken
        public OnayFormu()
        {
            InitializeComponent();
        }



       

        private void OnayFormu_Load(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            progressBar1.Maximum = 100;

            // BURADA INTERVAL DEĞERİNİ 100 YAPIYORUZ
            timer1.Interval = 100;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            gecenSure += 100; // Interval değerin 100 olduğu için her adımda 100 ekler

            if (progressBar1.Value < 100)
            {
                progressBar1.Value = (gecenSure * 100) / 3000;
            }

            // TAM 4 SANİYE (4000 ms) DOLDUĞUNDA BURASI ÇALIŞIR:
            if (gecenSure >= 3500)
            {
                timer1.Stop(); // Önce zamanlayıcıyı durdur

                // --- MESAJ KUTUSUNU BURAYA ALDIK ---
                // Böylece progress bar %100 dolmadan bu mesaj asla görünmeyecek
                MessageBox.Show("Siparişiniz alındı, afiyet olsun :)", "Sipariş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();  // Mesaj kutusunda 'Tamam'a basınca yükleme ekranı kapanır
            }
        }
    }
    }

        
    
