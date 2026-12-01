using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsApp17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-DI8CBL0\\SQLEXPRESS;Initial Catalog=CigServisDB;Integrated Security=True;TrustServerCertificate=True");

        private void Form1_Load_1(object sender, EventArgs e)
        {
            UrunleriGetir();
            KartlariGetir();
        }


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

                btn.Click += UrunTikla;  // butona basınca UrunTikla() çalışır

                flowLayoutPanel1.Controls.Add(btn);
            }

            baglanti.Close();
        }

        void UrunTikla(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int urunID = Convert.ToInt32(btn.Tag);
            string urunAd = btn.Text;
            decimal birimFiyat = Convert.ToDecimal(btn.AccessibleDescription); // KG Fiyatı veya Adet Fiyatı

            decimal miktar = 1; // Varsayılan miktar (Adet)

            // EĞER ÜRÜN ÇİĞKÖFTE İSE (İsminde Çiğköfte geçiyorsa)
            if (urunAd.ToLower().Contains("çiğköfte"))
            {
                // Gramaj giriş penceresi (Referanslarda Microsoft.VisualBasic ekli olmalı)
                string giris = Microsoft.VisualBasic.Interaction.InputBox(
                    $"{urunAd} Kaç Gram?",
                    "Gramaj Girişi",
                    "250"); // Varsayılan 250 gram gelsin

                if (string.IsNullOrEmpty(giris)) return; // İptal edilirse işlem yapma

                if (decimal.TryParse(giris, out decimal gram))
                {
                    miktar = gram / 1000; // Gramı KG'ye çeviriyoruz (Örn: 250 / 1000 = 0.25)
                    urunAd = $"{urunAd} ({gram} gr)";
                }
                else
                {
                    MessageBox.Show("Lütfen geçerli bir sayı girin!");
                    return;
                }
            }

            // SEPETTE BULMA MANTIĞI
            bool bulundu = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Gramajlı ürünleri üst üste eklemek yerine yeni satır açmak daha iyidir 
                // ama normal ürünleri (Ayran) adet artırabiliriz.
                if (Convert.ToInt32(row.Cells["ProductID"].Value) == urunID && !urunAd.Contains("gr"))
                {
                    row.Cells["Adet"].Value = Convert.ToDecimal(row.Cells["Adet"].Value) + 1;
                    row.Cells["ToplamFiyat"].Value = Convert.ToDecimal(row.Cells["Adet"].Value) * birimFiyat;
                    bulundu = true;
                    break;
                }
            }

            if (!bulundu)
            {
                // DataGridView'e ekle (Sütun sırasına göre: ID, Ad, Miktar, BirimFiyat, Toplam)
                // miktar.ToString("N3") kullanarak 0,250 gibi 3 basamak gösteriyoruz.
                dataGridView1.Rows.Add(urunID, urunAd, miktar, birimFiyat, (miktar * birimFiyat));
            }

            ToplamHesapla();
        }


        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
      
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "Sil")
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                int adet = Convert.ToInt32(row.Cells["Adet"].Value);
                decimal fiyat = Convert.ToDecimal(row.Cells["Fiyat"].Value);

                if (adet >= 1)
                {
                    adet--;
                    row.Cells["Adet"].Value = adet ;
                    row.Cells["ToplamFiyat"].Value = adet * fiyat;
                }
                else
                {
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }

                ToplamHesapla();
            }
        }

        private void btnnakit_Click(object sender, EventArgs e)
        {



            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Sepet boş!"); // sepet boşsa durur
                return;
            }

            decimal toplam = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
                if (!row.IsNewRow)
                    toplam += Convert.ToDecimal(row.Cells["ToplamFiyat"].Value);

            decimal girilenPara;
            if (!decimal.TryParse(txtnakit.Text, out girilenPara))
            {
                MessageBox.Show("Geçerli bir nakit girin!");
                return;
            }

            if (girilenPara < toplam)
            {
                MessageBox.Show("Girilen tutar yetersiz!");
                return;
            }

            decimal paraUstu = girilenPara - toplam;
            lblparaustu.Text = "Para Üstü: " + paraUstu.ToString("0.00") + " TL";


            SatisiKaydet("Nakit", null, toplam, 0);
        }
        void SatisiKaydet(string odemeTuru, int? cardID = null, decimal pNakit = 0,decimal pKart = 0 )
        {

            decimal toplam = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                toplam += Convert.ToDecimal(row.Cells["ToplamFiyat"].Value);
            }

            baglanti.Open();
            SqlTransaction islem = baglanti.BeginTransaction(); 

            try
            {
                // 1. ADIM: Ana Siparişi Kaydet
                SqlCommand komutSatis = new SqlCommand(
                    "INSERT INTO [siparişler] (OrderDate, TotalPrice, PaymentType, PaidCash, PaidCard) " +
                    "OUTPUT INSERTED.OrderID VALUES (@tarih, @tutar, @odeme, @pCash, @pCard)", baglanti, islem);

                komutSatis.Parameters.AddWithValue("@tarih", DateTime.Now);
                komutSatis.Parameters.AddWithValue("@tutar", toplam);
                komutSatis.Parameters.AddWithValue("@odeme", odemeTuru);
                komutSatis.Parameters.AddWithValue("@pCash", pNakit);
                komutSatis.Parameters.AddWithValue("@pCard", pKart);

                int orderID = (int)komutSatis.ExecuteScalar();

                // 2. ADIM: Ürünleri Tek Tek İşle (Detay ve Stok)
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    int productID = Convert.ToInt32(row.Cells["ProductID"].Value);
                    decimal miktar = Convert.ToDecimal(row.Cells["Adet"].Value);
                    decimal fiyat = Convert.ToDecimal(row.Cells["Fiyat"].Value);

                    // Sipariş Detay Kaydı
                    SqlCommand komutDetay = new SqlCommand(
                        "INSERT INTO [siparişdetay] (OrderID, ProductID, Quantity, Price) VALUES (@orderID, @productID, @adet, @fiyat)",
                        baglanti, islem);
                    komutDetay.Parameters.AddWithValue("@orderID", orderID);
                    komutDetay.Parameters.AddWithValue("@productID", productID);
                    komutDetay.Parameters.AddWithValue("@adet", miktar); // Gramajlı miktar gider
                    komutDetay.Parameters.AddWithValue("@fiyat", fiyat);
                    komutDetay.ExecuteNonQuery();

                    // STOK DÜŞME (Ödeme türünden bağımsız olarak HER SATIŞTA çalışmalı)
                    SqlCommand stokDus = new SqlCommand(
                        "UPDATE stok SET Quantity = Quantity - @adet WHERE ProductID = @id", baglanti, islem);
                    stokDus.Parameters.AddWithValue("@adet", miktar);
                    stokDus.Parameters.AddWithValue("@id", productID);
                    stokDus.ExecuteNonQuery();
                }

                // 3. ADIM: Şirket Kartı Bakiyesi Güncelleme (Sadece Şirket Kartı ise)
                if (odemeTuru == "Şirket Kartı" && cardID.HasValue)
                {
                    SqlCommand komutKart = new SqlCommand(
                        "UPDATE [şirket kartları] SET Balance = Balance - @tutar WHERE CardID = @id", baglanti, islem);
                    komutKart.Parameters.AddWithValue("@tutar", toplam);
                    komutKart.Parameters.AddWithValue("@id", cardID.Value);
                    komutKart.ExecuteNonQuery();

                    SqlCommand komutHareket = new SqlCommand(
                        "INSERT INTO [kart hareketleri] (CardID, Amount, Date) VALUES (@id, @amount, @date)", baglanti, islem);
                    komutHareket.Parameters.AddWithValue("@id", cardID.Value);
                    komutHareket.Parameters.AddWithValue("@amount", toplam);
                    komutHareket.Parameters.AddWithValue("@date", DateTime.Now);
                    komutHareket.ExecuteNonQuery();
                }

                islem.Commit(); // Her şey tamamsa kaydet
                MessageBox.Show("Satış Başarıyla Kaydedildi!");
            }
            catch (Exception ex)
            {
                islem.Rollback(); // Hata varsa hiçbirini kaydetme, geri al
                MessageBox.Show("Hata Oluştu: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }

            // Temizlik
            dataGridView1.Rows.Clear();
            lbltoplam.Text = "Toplam: 0 TL";
            txtnakit.Text = "";
            txtkart.Text = "";
            lblparaustu.Text = "Para Üstü: 0";
        }

        private void btnkart_Click(object sender, EventArgs e)
        {
            
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Sepet boş!");
                return;
            }
          
            decimal toplam = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
                toplam += Convert.ToDecimal(row.Cells["ToplamFiyat"].Value);


            string kartNo = txtkart.Text.Trim();

            if (string.IsNullOrEmpty(kartNo))
            {
                MessageBox.Show("Lütfen kart numarasını girin!");
                return;
            }

            if (!kartNo.All(char.IsDigit))
            {
                MessageBox.Show("Kart numarası sadece rakamlardan oluşmalı!");
                return;
            }

            if (kartNo.Length != 16)
            {
                MessageBox.Show("Kart numarası 16 haneli olmalıdır!");
                return;
            }

            string maskeliKart = "**** **** **** " + kartNo.Substring(kartNo.Length - 4);

            DialogResult result = MessageBox.Show($"Kart ile {toplam:0.00} TL ödemeyi onaylıyor musunuz?", "Kart Ödeme", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {

                SatisiKaydet("Kart", null, 0, toplam);


                MessageBox.Show($"Kart No: {maskeliKart} ile ödeme yapıldı.");
            }
          
        }

        private void btnnakitkart_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count <= 1)
            {
                MessageBox.Show("Sepet boş!");
                return;
            }

            decimal nakit;
            if (!decimal.TryParse(txtnakit.Text, out nakit))
            {
                MessageBox.Show("Geçerli nakit tutarı girin!");
                return;
            }

            if (nakit < 0)
            {
                MessageBox.Show("Nakit tutarı negatif olamaz!");
                return;
            }

            string kartNumarası = txtkart.Text.Trim();

            if (string.IsNullOrEmpty(kartNumarası))
            {
                MessageBox.Show("Kart numarası girin!");
                return;
            }

            if (!kartNumarası.All(char.IsDigit))
            {
                MessageBox.Show("Kart numarası sadece rakamlardan oluşmalı!");
                return;
            }

            if (kartNumarası.Length != 16)
            {
                MessageBox.Show("Kart numarası 16 haneli olmalıdır!");
                return;
            }

            string maskeliKart = "**** **** **** " + kartNumarası.Substring(12);

            decimal toplam = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                toplam += Convert.ToDecimal(row.Cells["ToplamFiyat"].Value);
            }

            decimal kart = toplam - nakit;
            decimal paraUstu = 0;

            if (nakit > toplam)
            {
                paraUstu = nakit - toplam;
                kart = 0;
            }

            if (kart < 0)
            {
                MessageBox.Show("Hata oluştu!");
                return;
            }

            lblparaustu.Text = "Para Üstü: " + paraUstu.ToString("0.00") + " TL";

           

            MessageBox.Show(
                $"Ödeme tamamlandı!\n" +
                $"Nakit: {nakit:0.00} TL\n" +
                $"Kart: {kart:0.00} TL ({maskeliKart})\n" +
                $"Para Üstü: {paraUstu:0.00} TL\n" +
                $"Toplam: {toplam:0.00} TL"
            );

            txtnakit.Text = "";
            txtkart.Text = "";

            SatisiKaydet("Nakit+Kart", null, nakit, kart);
        }

        class Kart
        {
            public int Id { get; set; }
            public string Number { get; set; }
            public string Company { get; set; }
            public decimal Balance { get; set; }

            public override string ToString()
            {
                return $"{Company} - ****{Number.Substring(Number.Length - 4)} (Bakiye: {Balance} TL)";
            }
        }
        void KartlariGetir()
        {

            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "SELECT CardID, CardNumber, CompanyName, Balance FROM [şirket kartları]",
                baglanti);

            SqlDataReader dr = komut.ExecuteReader();
            comboboxşirketkartı.Items.Clear();

            while (dr.Read())
            {
                Kart kart = new Kart
                {
                    Id = Convert.ToInt32(dr["CardID"]),
                    Number = dr["CardNumber"].ToString(),
                    Company = dr["CompanyName"].ToString(),
                    Balance = Convert.ToDecimal(dr["Balance"])
                };

                comboboxşirketkartı.Items.Add(kart);
            }

            baglanti.Close();
        }


        
        private void comboboxşirketkartı_SelectedIndexChanged(object sender, EventArgs e)
        {
         
            if (comboboxşirketkartı.SelectedItem == null)
                return;

            Kart secilenKart = (Kart)comboboxşirketkartı.SelectedItem;

            lblbakiye.Text = "Bakiye: " + secilenKart.Balance.ToString("0.00") + " TL";
        }
        
        private void btnsirketkarti_Click(object sender, EventArgs e)
        {
            if (comboboxşirketkartı.SelectedItem == null)
            {
                MessageBox.Show("Kart seçin!");
                return;
            }

            Kart secilenKart = (Kart)comboboxşirketkartı.SelectedItem;

            decimal toplam = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                toplam += Convert.ToDecimal(row.Cells["ToplamFiyat"].Value);
            }

           
            if (secilenKart.Balance < toplam)
            {
                MessageBox.Show("Yetersiz bakiye!");
                return;
            }

            SatisiKaydet("Şirket Kartı", secilenKart.Id);


            decimal yeniBakiye = secilenKart.Balance - toplam;

            
            lblbakiye.Text = "Bakiye: " + yeniBakiye.ToString("0.00") + " TL";

          
            MessageBox.Show(
                $"Ödeme alındı!\nKalan bakiye: {yeniBakiye:0.00} TL"
            );


        }
        void ToplamHesapla()
        {
            decimal toplam = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue; // Boş satırı hesaplamaya katma
                if (row.Cells["ToplamFiyat"].Value != null)
                {
                    toplam += Convert.ToDecimal(row.Cells["ToplamFiyat"].Value);
                }
            }
            lbltoplam.Text = "Toplam: " + toplam.ToString("N2") + " TL";
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void btnürünyönetimi_Click(object sender, EventArgs e)
        {
            FrmUrunYonetimi frm = new FrmUrunYonetimi(); // Yeni form oluşturur
            frm.ShowDialog(); // Formu açar

            UrunleriGetir(); // Form kapandıktan sonra ürünleri yenile
        }

        private void btnraporlama_Click(object sender, EventArgs e)
        {

            Frmraporlama frm = new Frmraporlama();
            frm.ShowDialog(); 

          
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtnakit_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtkart_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void btnstokyönetimekranı_Click(object sender, EventArgs e)
        {

            Form7 frm = new Form7();
            frm.Show();
        }
    }
    }
    
   

