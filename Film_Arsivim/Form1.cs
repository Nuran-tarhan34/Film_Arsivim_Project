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
namespace Film_Arsivim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Data Source=LAPTOP-AFJ3B4BE\SQLEXPRESS02;Initial Catalog=DbNotKayıt;Integrated Security=True;Trust Server Certificate=True
        
        SqlConnection baglanti=new SqlConnection(@"Data Source=LAPTOP-AFJ3B4BE\\SQLEXPRESS02;Initial Catalog=FilmArsivim;Integrated Security=True;Trust Server Certificate=True");


        void filmler()
        {

            SqlDataAdapter da=new SqlDataAdapter("Select Ad,LINK from TBLFILMLER",baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            filmler();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Insert Into TBLFILMLER (ad,KATEGORİ,LINK values(@P1,@P2,P3)", baglanti);
            komut.Parameters.AddWithValue("@P1",TxtFilmAd.Text);
            komut.Parameters.AddWithValue("@P2",TxtKategori.Text);
            komut.Parameters.AddWithValue("@P3",TxtLink.Text);
            baglanti.Close();
            MessageBox.Show("Film listemize eklendi","Bilgi",MessageBoxButtons.OK, MessageBoxIcon.Information);
            filmler();

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            string link=dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            WebBrowser.Navigate(link);

        }

        private void BtnHakkımizda_Click(object sender, EventArgs e)
        {
            MessageBox.Show ("Bu Proje Nuran tarafından yazılmıştır.","Bilgi",MessageBoxButton.OK, MessageBoxIcon.Warning);
        }

        private void BtnCıkıs_Click(object sender, EventArgs e)
        {
            Application.Exit ();
        }

        private void BtnRenkDegistir_Click(object sender, EventArgs e)
        {

        }
    }
}
