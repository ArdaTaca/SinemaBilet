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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=SinemaBilet;Integrated Security=True;TrustServerCertificate=True");

        private void Form2_Load(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLFILM", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            comboBox1.DisplayMember = "FILMAD";
            comboBox1.ValueMember = "FILMID";
            comboBox1.DataSource = dt;



            SqlDataAdapter d2 = new SqlDataAdapter("SELECT * FROM TBLSALON", baglanti);
            DataTable dt2 = new DataTable();
            d2.Fill(dt2);
            comboBox2.DisplayMember = "SALONAD";
            comboBox2.ValueMember = "SALONID";
            comboBox2.DataSource = dt2;



            SqlDataAdapter d3 = new SqlDataAdapter("Execute SeansListesi", baglanti);
            DataTable dt3 = new DataTable();
            d3.Fill(dt3);
            dataGridView1.DataSource = dt3;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Saat ve fiyat girin");
                return;
            }

            SqlCommand komut = new SqlCommand("INSERT INTO TBLSEANS (FILMID, SALONID, TARIH, SAAT, FIYAT) VALUES (@p1, @p2, @p3, @p4, @p5)", baglanti);
            komut.Parameters.AddWithValue("@p1", comboBox1.SelectedValue);
            komut.Parameters.AddWithValue("@p2", comboBox2.SelectedValue);
            komut.Parameters.AddWithValue("@p3", dateTimePicker1.Value.Date);
            komut.Parameters.AddWithValue("@p4", textBox1.Text);
            komut.Parameters.AddWithValue("@p5", Convert.ToDecimal(textBox2.Text));
            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Seans eklendi");
            Form2_Load(sender, e);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            try
            {
                SqlCommand komut = new SqlCommand("DELETE FROM TBLSEANS WHERE SEANSID=@p1", baglanti);
                komut.Parameters.AddWithValue("@p1", dataGridView1.CurrentRow.Cells["SEANSID"].Value);
                komut.ExecuteNonQuery();
                MessageBox.Show("Seans silindi");
            }
            catch
            {
                MessageBox.Show("Bu seansa bilet satılmış, silinemez");
            }
            baglanti.Close();
            Form2_Load(sender, e);
        }
    }
}