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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            Bilgiler frm2 = new Bilgiler();
            frm2.Show();
            this.Hide();
        }

        SqlConnection baglanti = new SqlConnection("Data Source = .\\SQLEXPRESS; Initial Catalog = FinalProje; Integrated Security = True;");
        
        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Focus();
            this.ActiveControl = textBox1;
            button2.Visible = false;
          
        }
       

        private void button1_Click_1(object sender, EventArgs e)
        {
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("Select * From Tbl_Baslangıc where [E-posta]=@p1 and Sifre=@p2", baglanti);
                komut.Parameters.AddWithValue("@p1", textBox1.Text);
                komut.Parameters.AddWithValue("@p2", textBox2.Text);
                SqlDataReader dr = komut.ExecuteReader();
                if (dr.Read())
                {
                    MessageBox.Show("Giriş Başarılı", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    button2.Visible = true;
                }
                else
                {
                    MessageBox.Show("E-posta veya şifre hatalı! Lütfen bilgilerinizi kontrol edin.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                baglanti.Close();
            }
        }
    }
}
   

