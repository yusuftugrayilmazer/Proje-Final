using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Proje_Final
{
    public partial class Bilgiler : Form
    {
        public Bilgiler()
        {
            InitializeComponent();
        }


        SqlConnection baglanti = new SqlConnection("Data Source = .\\SQLEXPRESS; Initial Catalog = FinalProje; Integrated Security = True;");
        private void Bilgiler_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'finalProjeDataSet14.Tbl_Giris' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.tbl_GirisTableAdapter4.Fill(this.finalProjeDataSet14.Tbl_Giris);


            button2.Visible=false;
            button3.Visible=false;
            maskedTextBox1.Focus();
            this.ActiveControl = maskedTextBox1;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool telefonEksik = string.IsNullOrWhiteSpace(maskedTextBox1.Text) || !maskedTextBox1.MaskCompleted;
            bool adresEksik = string.IsNullOrWhiteSpace(richTextBox1.Text);

            if (telefonEksik || adresEksik)
            {
                MessageBox.Show("Eksik bilgi! Lütfen telefon numarası ve adres alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                button2.Visible = false;
                return;
            }
            else
            {

                MessageBox.Show("Bilgiler başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into Tbl_Giris (TelNumara,Adres) values (@p1,@p2)", baglanti);
            komut.Parameters.AddWithValue("@p1", maskedTextBox1.Text);
            komut.Parameters.AddWithValue("@p2", richTextBox1.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            button2.Visible = true;
            button3.Visible = true;
            button1.Enabled = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.tbl_GirisTableAdapter4.Fill(this.finalProjeDataSet14.Tbl_Giris);
            AnaMenü frm2 = new AnaMenü();
            frm2.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            frm1.Show();
            this.Hide();
        }

        
    }
}
