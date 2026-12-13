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

namespace SinemaBilet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=SinemaBilet;Integrated Security=True;TrustServerCertificate=True");
        decimal fiyat = 0; 

        private void Form1_Load(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLFILM", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            comboBox1.DisplayMember = "FILMAD";
            comboBox1.ValueMember = "FILMID";
            comboBox1.DataSource = dt;

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Film değişince eski seçimi temizle, seans seçilene kadar koltuklar kapalı
            listBox1.Items.Clear();
            label6.Text = "TOPLAM : 0 TL";
            foreach (Button btn in flowLayoutPanel1.Controls)
            {
                btn.BackColor = Color.LightGray;
                btn.Enabled = false;
            }

            SqlDataAdapter da = new SqlDataAdapter("SELECT SEANSID, CONVERT(varchar, TARIH, 104) + ' - ' + SAAT AS SEANS FROM TBLSEANS WHERE FILMID=@p1", baglanti);
            da.SelectCommand.Parameters.AddWithValue("@p1", comboBox1.SelectedValue);
            DataTable dt = new DataTable();
            da.Fill(dt);
            comboBox2.DisplayMember = "SEANS";
            comboBox2.ValueMember = "SEANSID";
            comboBox2.DataSource = dt;

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null) return;

            listBox1.Items.Clear();
            label6.Text = "TOPLAM : 0 TL";

     foreach(Button btn in flowLayoutPanel1.Controls)
            {
                btn.BackColor = Color.LightGreen;
                btn.Enabled = true;

            }      
     baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT FIYAT FROM TBLSEANS WHERE SEANSID=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", comboBox2.SelectedValue);
            fiyat = Convert.ToDecimal(komut.ExecuteScalar());
            SqlCommand komut2 = new SqlCommand("execute DoluKoltuklar @p1", baglanti);
            komut2.Parameters.AddWithValue("@p1", comboBox2.SelectedValue);
            SqlDataReader dr = komut2.ExecuteReader();
            while (dr.Read())
            {
                foreach (Button btn in flowLayoutPanel1.Controls)
                {
                    if (btn.Text == dr[0].ToString())
                    {
                        btn.BackColor = Color.Red;
                        btn.Enabled = false;
                    }
                }
            }
            baglanti.Close();
        }
        // 8 koltuğun ortak Click'i
        private void button3_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;   // tıklanan koltuk

            if (btn.BackColor == Color.LightGreen)
            {
                btn.BackColor = Color.Yellow;        // seç
                listBox1.Items.Add(btn.Text);
            }
            else
            {
                btn.BackColor = Color.LightGreen;    // seçimi kaldır
                listBox1.Items.Remove(btn.Text);
            }

            label6.Text = "Toplam: " + (listBox1.Items.Count * fiyat) + " TL";
        }

        // Satış Yap
        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Koltuk seçin");
                return;
            }

            baglanti.Open();
            foreach (string koltuk in listBox1.Items)
            {
                SqlCommand komut = new SqlCommand("INSERT INTO TBLBILET (SEANSID, KOLTUKNO, MUSTERIAD, SATISTARIHI) VALUES (@p1, @p2, @p3, GETDATE())", baglanti);
                komut.Parameters.AddWithValue("@p1", comboBox2.SelectedValue);
                komut.Parameters.AddWithValue("@p2", koltuk);
                komut.Parameters.AddWithValue("@p3", textBox1.Text);
                komut.ExecuteNonQuery();
            }
            baglanti.Close();

            MessageBox.Show("Satış yapıldı");
            textBox1.Text = "";
            comboBox2_SelectedIndexChanged(sender, e);
        }

        // Seans İşlemleri
        private void button2_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.ShowDialog();
            comboBox1_SelectedIndexChanged(sender, e);
        }

    }
}
