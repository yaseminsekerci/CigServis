using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp17
{
    public partial class FrmUrunYonetimi : Form
    {
        public FrmUrunYonetimi()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-DI8CBL0\\SQLEXPRESS;Initial Catalog=CigServisDB;Integrated Security=True;TrustServerCertificate=True");


        private void FrmUrunYonetimi_Load_1(object sender, EventArgs e)
        {

            UrunleriGetir();
        }


        // FlowLayoutPanel'e ürün butonlarını ekle
        void UrunleriGetir()
        {
            flowLayoutPanel2.Controls.Clear();

            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT * FROM ürünler ", baglanti);
            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read())
            {
                Button btn = new Button();
                btn.Text = dr["ProductName"].ToString();
                btn.Tag = dr["ProductID"];
                btn.Width = 120;
                btn.Height = 80;

                // Resim varsa butona ekle
                if (dr["Image"] != DBNull.Value)
                {
                    byte[] resimData = (byte[])dr["Image"];
                    using (MemoryStream ms = new MemoryStream(resimData))
                    {
                        Image img = Image.FromStream(ms);
                        btn.BackgroundImage = img;
                        btn.BackgroundImageLayout = ImageLayout.Zoom; // Taşmayı önler
                    }
                }

                btn.Click += UrunTikla;

                flowLayoutPanel2.Controls.Add(btn);
            }

            dr.Close();
            baglanti.Close();
        }

        // Ürün butonuna tıklandığında bilgileri doldur
        void UrunTikla(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int urunID = Convert.ToInt32(btn.Tag);

            SqlCommand komut = new SqlCommand(
                "SELECT ProductName, Price, IsActive ,Image FROM ürünler WHERE ProductID=@id", baglanti);
            komut.Parameters.AddWithValue("@id", urunID);

            baglanti.Open();
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                txturunıd.Text = urunID.ToString();   // Gizli ID
                txtürünadı.Text = dr["ProductName"].ToString();
               txtfiyat.Text = dr["Price"].ToString();
                checkBoxaktif.Checked = Convert.ToBoolean(dr["IsActive"]);

                if (dr["Image"] != DBNull.Value)
                {
                    byte[] resimData = (byte[])dr["Image"];
                    using (MemoryStream ms = new MemoryStream(resimData))
                    {
                        pictureBox3.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureBox3.Image = null;
                }
            }
            dr.Close();
            baglanti.Close();
        }

        

        private void btnekle_Click(object sender, EventArgs e)
        {

            string urunAdi = txtürünadı.Text;
            decimal fiyat = Convert.ToDecimal(txtfiyat.Text);
            bool aktifMi = checkBoxaktif.Checked;

            byte[] resimData = null;
            if (pictureBox3.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBox3.Image.Save(ms, pictureBox3.Image.RawFormat);
                    resimData = ms.ToArray();
                }
            }

            SqlCommand ekle = new SqlCommand(
                "INSERT INTO ürünler (ProductName, Price, IsActive , Image) VALUES (@ad, @fiyat, @aktif , @img)", baglanti);
            ekle.Parameters.AddWithValue("@ad", urunAdi);
            ekle.Parameters.AddWithValue("@fiyat", fiyat);
            ekle.Parameters.AddWithValue("@aktif", aktifMi);
            ekle.Parameters.Add("@img", System.Data.SqlDbType.VarBinary, -1).Value = (object)resimData ?? DBNull.Value;


            baglanti.Open();
            ekle.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Yeni ürün eklendi!");
            UrunleriGetir();
        }

        private void btngüncelle_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(txturunıd.Text)) return;

            int urunID = Convert.ToInt32(txturunıd.Text);
            string urunAdi = txtürünadı.Text;
            decimal fiyat = Convert.ToDecimal(txtfiyat.Text);
            bool aktifMi = checkBoxaktif.Checked;

            byte[] resimData = null;
            if (pictureBox3.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBox3.Image.Save(ms, pictureBox3.Image.RawFormat);
                    resimData = ms.ToArray();
                }
            }

            SqlCommand guncelle = new SqlCommand(
    "UPDATE ürünler SET ProductName=@ad, Price=@fiyat, IsActive=@aktif, Image=@img WHERE ProductID=@id", baglanti);
            guncelle.Parameters.AddWithValue("@ad", urunAdi);
            guncelle.Parameters.AddWithValue("@fiyat", fiyat);
            guncelle.Parameters.AddWithValue("@aktif", aktifMi);
            guncelle.Parameters.Add("@img", System.Data.SqlDbType.VarBinary, -1).Value = (object)resimData ?? DBNull.Value;

            guncelle.Parameters.AddWithValue("@id", urunID);

           

            baglanti.Open();
            guncelle.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Ürün güncellendi!");
            UrunleriGetir();
        }

        private void btnsil_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txturunıd.Text)) return;

            int urunID = Convert.ToInt32(txturunıd.Text);

            // Soft delete (aktif değil yap)
            SqlCommand sil = new SqlCommand(
              " DELETE FROM ürünler WHERE ProductID = @id", baglanti);
            sil.Parameters.AddWithValue("@id", urunID);

            baglanti.Open();
            sil.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Ürün silindi!");
            UrunleriGetir();

        }

        private void btnresimsec_Click(object sender, EventArgs e)
        {


            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox3.Image = Image.FromFile(ofd.FileName); // PictureBox'ta göster
            }
        }

        private void btncıkıs_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}