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
namespace ArdaSeyahat
{

    public partial class Form2 : Form
    {
        public Form2(int id)
        {
            InitializeComponent();
            SeferID = id;

            // butonları tıklama metotlarına bağla
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            button4.Click += button4_Click;
            button5.Click += button5_Click;
            button6.Click += button6_Click;
            button7.Click += button7_Click;
            button8.Click += button8_Click;
            button9.Click += button9_Click;
            button10.Click += button10_Click;
            button11.Click += button11_Click;
            button12.Click += button12_Click;
            button13.Click += button13_Click;
            button14.Click += button14_Click;
            button15.Click += button15_Click;

            Getir();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQL2025;Initial Catalog=TacaSeyahat.sql;Integrated Security=True");
        int SeferID;
        int secilenKoltuk = 0;   // EKLENDİ

        private void Getir()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from Biletler where SeferID=@SeferID", baglanti);   // DEĞİŞTİ
            komut.Parameters.AddWithValue("@SeferID", SeferID);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                Controls["button" + dr["KoltukNo"]].BackColor = Color.Red;
                Controls["button" + dr["KoltukNo"]].Enabled = false;
            }
            baglanti.Close();
        }

        // EKLENDİ
        void KoltukSec(int koltukNo)
        {
            if (secilenKoltuk != 0)
            {
                Controls["button" + secilenKoltuk].BackColor = Color.White;
            }
            secilenKoltuk = koltukNo;
            Controls["button" + koltukNo].BackColor = Color.LightGreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            KoltukSec(1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            KoltukSec(2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            KoltukSec(3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            KoltukSec(4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            KoltukSec(5);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            KoltukSec(6);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            KoltukSec(7);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            KoltukSec(8);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            KoltukSec(9);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            KoltukSec(10);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            KoltukSec(11);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            KoltukSec(12);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            KoltukSec(13);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            KoltukSec(14);
        }

        // Koltuğu Seç butonu: Form3'ü açar
        private void button15_Click(object sender, EventArgs e)
        {
            if (secilenKoltuk == 0)
            {
                MessageBox.Show("Önce koltuk seçiniz");
                return;
            }

            Form3 frm = new Form3(SeferID, secilenKoltuk);
            frm.ShowDialog();

            Controls["button" + secilenKoltuk].BackColor = Color.White;
            secilenKoltuk = 0;
            Getir();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
