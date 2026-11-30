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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQL2025;Initial Catalog=TacaSeyahat.sql;Integrated Security=True");
        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbKalkis.Text ==  cmbVaris.Text)
            {
                MessageBox.Show("Aynı Yerlere Gidemezsiniz");
                return;
            }
            if (cmbKalkis.Text == "" || cmbVaris.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun");
                return;
            }
            baglanti.Open();

            // bu sefer daha önce eklenmiş mi?
            SqlCommand ara = new SqlCommand("select SeferId from Seferler where Kalkis=@Kalkis and Varis=@Varis and Tarih=@Tarih", baglanti);
            ara.Parameters.AddWithValue("@Kalkis", cmbKalkis.Text);
            ara.Parameters.AddWithValue("@Varis", cmbVaris.Text);
            ara.Parameters.AddWithValue("@Tarih", dateTimePicker1.Value.Date);
            object seferId = ara.ExecuteScalar();

            // yoksa ekle ve ID'sini al
            if (seferId == null)
            {
                SqlCommand komut = new SqlCommand("insert into Seferler (Kalkis, Varis, Tarih) values (@Kalkis, @Varis, @Tarih); select cast(scope_identity() as int)", baglanti);
                komut.Parameters.AddWithValue("@Kalkis", cmbKalkis.Text);
                komut.Parameters.AddWithValue("@Varis", cmbVaris.Text);
                komut.Parameters.AddWithValue("@Tarih", dateTimePicker1.Value.Date);
                seferId = komut.ExecuteScalar();

                MessageBox.Show("Sefer Eklendi");
            }
            baglanti.Close();

            // koltuk formunu aç
            Form2 frm = new Form2((int)seferId);
            this.Hide();
            frm.ShowDialog();
            this.Show();

        }
    }
}
