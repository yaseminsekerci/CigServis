using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsApp17
{
    public partial class Frmraporlama : Form
    {
        public Frmraporlama()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-DI8CBL0\\SQLEXPRESS;Initial Catalog=CigServisDB;Integrated Security=True;TrustServerCertificate=True");
        private void Form3_Load(object sender, EventArgs e)
        {

        }


        private void btngetir_Click_1(object sender, EventArgs e)
        {

            DateTime baslangic = dateTimePicker1.Value.Date;
            DateTime bitis = dateTimePicker2.Value.Date;

            baglanti.Open();
         
            // 1. Kasa Özeti (Nakit ve Kart Ayrı)
            SqlCommand kasaCmd = new SqlCommand(@"
        SELECT 
            SUM(CASE WHEN PaymentType = 'Nakit' THEN TotalPrice WHEN PaymentType = 'Nakit+Kart' THEN PaidCash ELSE 0 END) as Nakit,
            SUM(CASE WHEN PaymentType = 'Kart' THEN TotalPrice WHEN PaymentType = 'Nakit+Kart' THEN PaidCard ELSE 0 END) as Kart,
            SUM(TotalPrice) as Toplam
        FROM siparişler WHERE OrderDate >= @bas AND OrderDate < DATEADD(DAY,1,@bit)", baglanti);

            kasaCmd.Parameters.AddWithValue("@bas", baslangic);
            kasaCmd.Parameters.AddWithValue("@bit", bitis);

            SqlDataReader drKasa = kasaCmd.ExecuteReader();
            if (drKasa.Read())
            {
                lblnakit.Text = "Nakit: " + (drKasa["Nakit"] == DBNull.Value ? "0" : drKasa["Nakit"].ToString()) + " TL";
                lblkartlısatıs.Text = "Kart: " + (drKasa["Kart"] == DBNull.Value ? "0" : drKasa["Kart"].ToString()) + " TL";
                lbltoplamciro.Text = "Ciro: " + (drKasa["Toplam"] == DBNull.Value ? "0" : drKasa["Toplam"].ToString()) + " TL";
            }

            drKasa.Close();



            // 2. En Çok Satan (Gramaj Uyumlu)
            SqlCommand enCokCmd = new SqlCommand(@"
        SELECT TOP 1 p.ProductName, SUM(sd.Quantity) as Miktar
        FROM siparişler s 
        JOIN siparişdetay sd ON s.OrderID = sd.OrderID
        JOIN ürünler p ON sd.ProductID = p.ProductID
        WHERE s.OrderDate >= @bas AND s.OrderDate < DATEADD(DAY,1,@bit)
        GROUP BY p.ProductName ORDER BY Miktar DESC", baglanti);

            enCokCmd.Parameters.AddWithValue("@bas", baslangic);
            enCokCmd.Parameters.AddWithValue("@bit", bitis);


            using (SqlDataReader drEn = enCokCmd.ExecuteReader())
            {
                if (drEn.Read())
                {
                    string birim = drEn["ProductName"].ToString().Contains("Çiğköfte") ? " kg" : " adet";
                    label2.Text = "Lider: " + drEn["ProductName"] + " (" + Convert.ToDecimal(drEn["Miktar"]).ToString("N2") + birim + ")";
                }
            }


            // 1️⃣ Toplam Ciro
            SqlCommand komut = new SqlCommand(
                "SELECT SUM(TotalPrice) FROM siparişler WHERE OrderDate >= @baslangic AND OrderDate < DATEADD(DAY,1,@bitis)", baglanti);
            komut.Parameters.AddWithValue("@baslangic", baslangic);
            komut.Parameters.AddWithValue("@bitis", bitis);
            object sonuc = komut.ExecuteScalar();
            decimal toplamCiro = sonuc != DBNull.Value ? Convert.ToDecimal(sonuc) : 0;
            lbltoplamciro.Text = "Toplam Ciro: " + toplamCiro.ToString("0.00") + " TL";

            // 2️⃣ Satış Sayısı
            SqlCommand komut2 = new SqlCommand(
                "SELECT COUNT(*) FROM siparişler WHERE OrderDate >= @baslangic AND OrderDate < DATEADD(DAY,1,@bitis)", baglanti);
            komut2.Parameters.AddWithValue("@baslangic", baslangic);
            komut2.Parameters.AddWithValue("@bitis", bitis);
            int satisSayisi = (int)komut2.ExecuteScalar();
            lbltoplamsatıs.Text = "Satış Sayısı: " + satisSayisi;


            // 3️⃣ DataGridView Detay
            SqlCommand detayKomut = new SqlCommand(
                @"SELECT s.OrderID, p.ProductName, sd.Quantity, sd.Price, 
                 (sd.Quantity * sd.Price) AS ToplamFiyat, s.PaymentType, s.OrderDate
          FROM siparişler AS s
          INNER JOIN siparişdetay AS sd ON s.OrderID = sd.OrderID
          INNER JOIN ürünler AS p ON sd.ProductID = p.ProductID
          WHERE s.OrderDate >= @baslangic AND s.OrderDate < DATEADD(DAY,1,@bitis)", baglanti);
            detayKomut.Parameters.AddWithValue("@baslangic", baslangic);
            detayKomut.Parameters.AddWithValue("@bitis", bitis);

            SqlDataReader dr = detayKomut.ExecuteReader();
            dataGridView1.Rows.Clear();

            while (dr.Read())
            {
                dataGridView1.Rows.Add(
                    dr["OrderID"].ToString(),
                    dr["ProductName"].ToString(),
                    dr["Quantity"].ToString(),
                    dr["Price"].ToString(),
                    dr["ToplamFiyat"].ToString(),
                    dr["PaymentType"].ToString(),
                   Convert.ToDateTime(dr["OrderDate"]).ToString("dd.MM.yyyy HH:mm")
                );
            }
            dr.Close();

           decimal  toplamNakitKasa = 0;
            decimal toplamKartBanka = 0;
            decimal toplamSirketkartı = 0;

            SqlCommand kasaKomut = new SqlCommand(@"
    SELECT 
        SUM(CASE 
            WHEN PaymentType = 'Nakit' THEN TotalPrice 
            WHEN PaymentType = 'Nakit+Kart' THEN PaidCash 
            ELSE 0 END) AS ToplamNakit,
        SUM(CASE 
            WHEN PaymentType = 'Kart' THEN TotalPrice 
            WHEN PaymentType = 'Nakit+Kart' THEN PaidCard 
            ELSE 0 END) AS ToplamKart,
        SUM(CASE 
            WHEN PaymentType = 'Şirket Kartı' THEN TotalPrice 
            ELSE 0 END) AS ToplamSirketKarti
    FROM siparişler 
    WHERE OrderDate >= @baslangic AND OrderDate < DATEADD(DAY, 1, @bitis)" , baglanti);

            kasaKomut.Parameters.AddWithValue("@baslangic", baslangic);
            kasaKomut.Parameters.AddWithValue("@bitis", bitis);

            using (SqlDataReader drKasaYeni = kasaKomut.ExecuteReader()) // İsim çakışmaması için drKasaYeni dedik
            {
                if (drKasaYeni.Read())
                {
                    toplamNakitKasa = drKasaYeni["ToplamNakit"] != DBNull.Value ? Convert.ToDecimal(drKasaYeni["ToplamNakit"]) : 0;
                    toplamKartBanka = drKasaYeni["ToplamKart"] != DBNull.Value ? Convert.ToDecimal(drKasaYeni["ToplamKart"]) : 0;
                    toplamSirketkartı = drKasaYeni["ToplamSirketKarti"] != DBNull.Value ? Convert.ToDecimal(drKasaYeni["ToplamSirketKarti"]) : 0;
                }
            }
          

            lblnakit.Text = "Nakit Tahsilatı : " + toplamNakitKasa.ToString("0.00") + " TL";
            lblkartlısatıs.Text = "Kartlı Satış : " + toplamKartBanka.ToString("0.00") + " TL";
            lblşirketkartı.Text = "Şirket Kartı : " + toplamSirketkartı.ToString("0.00") + " TL";


            // 4️⃣ En Çok Satan Ürün
            SqlCommand enCokSatanKomut = new SqlCommand(
                @"SELECT TOP 1 p.ProductName, SUM(sd.Quantity) AS ToplamAdet
          FROM siparişler AS s
          INNER JOIN siparişdetay AS sd ON s.OrderID = sd.OrderID
          INNER JOIN ürünler AS p ON sd.ProductID = p.ProductID
          WHERE s.OrderDate >= @baslangic AND s.OrderDate < DATEADD(DAY,1,@bitis)
          GROUP BY p.ProductName
          ORDER BY ToplamAdet DESC", baglanti);
            enCokSatanKomut.Parameters.AddWithValue("@baslangic", baslangic);
            enCokSatanKomut.Parameters.AddWithValue("@bitis", bitis);

            SqlDataReader drEnCok = enCokSatanKomut.ExecuteReader();
            if (drEnCok.Read())
            {
                string enCokUrun = drEnCok["ProductName"].ToString();
                int adet = Convert.ToInt32(drEnCok["ToplamAdet"]);


                dataGridView1.Rows.Add("", $"En Çok Satan: {enCokUrun}", adet, "", "", "");

            }

            drEnCok.Close();





            

            // 5️⃣ Chart Detay
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.ChartAreas.Add("Alan1");
            chart1.Series.Add("Satış Adedi");
            chart1.Series["Satış Adedi"].ChartType = SeriesChartType.Column;
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -90;
            chart1.ChartAreas[0].AxisX.Interval = 1;

            SqlCommand chartKomut = new SqlCommand(
                @"SELECT p.ProductName, SUM(sd.Quantity) AS ToplamAdet
          FROM siparişler AS s
          INNER JOIN siparişdetay AS sd ON s.OrderID = sd.OrderID
          INNER JOIN ürünler AS p ON sd.ProductID = p.ProductID
          WHERE s.OrderDate >= @baslangic AND s.OrderDate < DATEADD(DAY,1,@bitis)
          GROUP BY p.ProductName", baglanti);
            chartKomut.Parameters.AddWithValue("@baslangic", baslangic);
            chartKomut.Parameters.AddWithValue("@bitis", bitis);

            SqlDataReader drChart = chartKomut.ExecuteReader();
            while (drChart.Read())
            {
                string urun = drChart["ProductName"].ToString();
                int adet = Convert.ToInt32(drChart["ToplamAdet"]);

                DataPoint dp = new DataPoint();
                dp.AxisLabel = urun;
                dp.YValues = new double[] { adet };
                dp.Label = adet.ToString();
                dp.LabelForeColor = Color.Black;

                chart1.Series["Satış Adedi"].Points.Add(dp);
            }
            drChart.Close();

            baglanti.Close();

                chart1.Series[0].Color = Color.FromArgb(192, 57, 43);

            chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
        }

        
        
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          

            decimal toplamFiyat = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                toplamFiyat += Convert.ToDecimal(row.Cells["ToplamFiyat"].Value);
            }
            lbltoplamciro.Text = "Toplam Ciro: " + toplamFiyat.ToString("0.00") + " TL";

       
          
        }

        private void chart1_Click(object sender, EventArgs e)
        {
          
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
    }

