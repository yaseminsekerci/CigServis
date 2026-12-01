using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp17
{
    public partial class FrmStokYönetimi : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-DI8CBL0\\SQLEXPRESS;Initial Catalog=CigServisDB;Integrated Security=True;TrustServerCertificate=True");
        int secilenUrunID = 0;

        public FrmStokYönetimi()
        {
            InitializeComponent();
        }

        private void FrmStokYönetimi_Load(object sender, EventArgs e)
        {
            txturunadı.ReadOnly = true;
            txtstoksayısı.ReadOnly = true;
            UrunleriGetir();
            StoklariListele();
        }

        // Ürünleri FlowLayoutPanel'e getir
        void UrunleriGetir()
        {
            flowLayoutPanel1.Controls.Clear(); // Önce paneli temizle

            baglanti.Open();

            SqlCommand komut = new SqlCommand("SELECT * FROM ürünler WHERE IsActive=1", baglanti);
            SqlDataReader dr = komut.ExecuteReader();  // veri tabanındaki satır satır veri çeker

            while (dr.Read())  // her ürün için işlem yapacağız
            {
                Button btn = new Button();
                btn.Text = dr["ProductName"].ToString(); // kullanıcı görür 
                btn.Tag = dr["ProductID"];  // gizli id
                btn.AccessibleDescription = dr["Price"].ToString(); // Fiyatı saklıyoruz 

                btn.Width = 120;
                btn.Height = 80;

                btn.Click += UrunTikla;  // butona basınca UrunTikla() çalışır

                flowLayoutPanel1.Controls.Add(btn);
            }

            baglanti.Close();
        }

        // Ürün seçildiğinde textboxları doldur
        void UrunTikla(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int urunID = Convert.ToInt32(btn.Tag);
            string urunAd = btn.Text;
            decimal birimFiyat = Convert.ToDecimal(btn.AccessibleDescription); // KG Fiyatı veya Adet Fiyatı

            decimal miktar = 1; // Varsayılan miktar (Adet)

        }




            // DataGridView stokları listele
            void StoklariListele()
        {
            dataGridView1.Rows.Clear();
            baglanti.Open();

            SqlCommand cmd = new SqlCommand(
                @"SELECT u.ProductName, s.Quantity, s.CriticalLevel
                  FROM stok s
                  JOIN ürünler u ON s.ProductID = u.ProductID", baglanti);

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                int rowIndex = dataGridView1.Rows.Add(
                    dr["ProductName"].ToString(),
                    dr["Quantity"].ToString(),
                    dr["CriticalLevel"].ToString()
                );

                int qty = Convert.ToInt32(dr["Quantity"]);
                int crit = Convert.ToInt32(dr["CriticalLevel"]);

                if (qty <= crit)
                {
                    dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
                    dataGridView1.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
                else
                {
                    dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
                    dataGridView1.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }

            dr.Close();
            baglanti.Close();
        }

        private void btnkaydet_Click_1(object sender, EventArgs e)
        {
            if (secilenUrunID == 0)
            {
                MessageBox.Show("Lütfen bir ürün seçin!");
                return;
            }

            if (!int.TryParse(txteklenecekstok.Text, out int eklenecekStok))
            {
                MessageBox.Show("Lütfen geçerli bir sayı girin!");
                return;
            }

            int kritik = Convert.ToInt32(txtkritikstoksayısı.Text);

            baglanti.Open();

            // Stok var mı kontrol
            SqlCommand kontrol = new SqlCommand("SELECT COUNT(*) FROM stok WHERE ProductID=@id", baglanti);
            kontrol.Parameters.AddWithValue("@id", secilenUrunID);
            int sayi = (int)kontrol.ExecuteScalar();

            if (sayi == 0)
            {
                // Yeni stok ekle
                SqlCommand ekle = new SqlCommand("INSERT INTO stok (ProductID, Quantity, CriticalLevel) VALUES (@id,@miktar,@kritik)", baglanti);
                ekle.Parameters.AddWithValue("@id", secilenUrunID);
                ekle.Parameters.AddWithValue("@miktar", eklenecekStok);
                ekle.Parameters.AddWithValue("@kritik", kritik);
                ekle.ExecuteNonQuery();
            }
            else
            {
                // Var olan stok üzerine ekle ve kritik seviyeyi güncelle
                SqlCommand guncelle = new SqlCommand("UPDATE stok SET Quantity = Quantity + @miktar, CriticalLevel=@kritik WHERE ProductID=@id", baglanti);
                guncelle.Parameters.AddWithValue("@id", secilenUrunID);
                guncelle.Parameters.AddWithValue("@miktar", eklenecekStok);
                guncelle.Parameters.AddWithValue("@kritik", kritik);
                guncelle.ExecuteNonQuery();
            }

            baglanti.Close();
            StoklariListele();
            UrunleriGetir();
            MessageBox.Show("Stok başarıyla güncellendi!");
            txteklenecekstok.Clear();
        }
    }
}