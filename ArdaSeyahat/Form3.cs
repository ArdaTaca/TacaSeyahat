using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ArdaSeyahat
{
    public partial class Form3 : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQL2025;Initial Catalog=TacaSeyahat.sql;Integrated Security=True");
        int seferId, koltukNo;

        public Form3(int seferId, int koltukNo)
        {
            InitializeComponent();
            this.seferId = seferId;
            this.koltukNo = koltukNo;
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void btnOlustur_Click(object sender, EventArgs e)
        {
            // boş alan kontrolü
            if (txtAd.Text == "" || txtSoyad.Text == "" || !mskTelefon.MaskFull)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun");
                return;
            }
            if (txtTc.Text.Length != 11)
            {
                MessageBox.Show("TC 11 haneli olmalı");
                return;
            }

            baglanti.Open();

            
            SqlCommand yolcu = new SqlCommand("insert into Yolcular (Ad, Soyad, TcNo, Telefon) values (@Ad, @Soyad, @Tc, @Tel); select cast(scope_identity() as int)", baglanti);
            yolcu.Parameters.AddWithValue("@Ad", txtAd.Text);
            yolcu.Parameters.AddWithValue("@Soyad", txtSoyad.Text);
            yolcu.Parameters.AddWithValue("@Tc", txtTc.Text);
            yolcu.Parameters.AddWithValue("@Tel", mskTelefon.Text);
            int yolcuId = (int)yolcu.ExecuteScalar();



         
            SqlCommand bilet = new SqlCommand("insert into Biletler (SeferId, YolcuId, KoltukNo) values (@SeferId, @YolcuId, @KoltukNo)", baglanti);
            bilet.Parameters.AddWithValue("@SeferId", seferId);
            bilet.Parameters.AddWithValue("@YolcuId", yolcuId);
            bilet.Parameters.AddWithValue("@KoltukNo", koltukNo);
            bilet.ExecuteNonQuery();

            
            SqlCommand sefer = new SqlCommand("select * from Seferler where SeferId=@SeferId", baglanti);
            sefer.Parameters.AddWithValue("@SeferId", seferId);
            SqlDataReader dr = sefer.ExecuteReader();
            dr.Read();
            string kalkis = dr["Kalkis"].ToString();
            string varis = dr["Varis"].ToString();
            string tarih = ((DateTime)dr["Tarih"]).ToShortDateString();
            baglanti.Close();

          
            MessageBox.Show(
                "Ad Soyad: " + txtAd.Text + " " + txtSoyad.Text +
                "\nTC: " + txtTc.Text +
                "\nTelefon: " + mskTelefon.Text +
                "\nSefer: " + kalkis + " - " + varis +
                "\nTarih: " + tarih +
                "\nKoltuk: " + koltukNo,
                "Biletiniz oluşturuldu");

            this.Close();
        }
    }
}