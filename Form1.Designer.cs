namespace WindowsFormsApp17
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UrunAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Adet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Fiyat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ToplamFiyat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sil = new System.Windows.Forms.DataGridViewButtonColumn();
            this.button3 = new System.Windows.Forms.Button();
            this.lblnakit = new System.Windows.Forms.Label();
            this.btnnakit = new System.Windows.Forms.Button();
            this.btnkart = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lbltoplam = new System.Windows.Forms.Label();
            this.txtnakit = new System.Windows.Forms.TextBox();
            this.lblparaustu = new System.Windows.Forms.Label();
            this.btnnakitkart = new System.Windows.Forms.Button();
            this.comboboxşirketkartı = new System.Windows.Forms.ComboBox();
            this.btnsirketkarti = new System.Windows.Forms.Button();
            this.txtkart = new System.Windows.Forms.TextBox();
            this.btnürünyönetimi = new System.Windows.Forms.Button();
            this.lblbakiye = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnraporlama = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.btnstokyönetimekranı = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ProductID,
            this.UrunAd,
            this.Adet,
            this.Fiyat,
            this.ToplamFiyat,
            this.Sil});
            this.dataGridView1.Location = new System.Drawing.Point(12, 55);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(675, 405);
            this.dataGridView1.TabIndex = 16;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // ProductID
            // 
            this.ProductID.HeaderText = "ID";
            this.ProductID.MinimumWidth = 6;
            this.ProductID.Name = "ProductID";
            this.ProductID.Visible = false;
            this.ProductID.Width = 125;
            // 
            // UrunAd
            // 
            this.UrunAd.HeaderText = "Ürün Adı";
            this.UrunAd.MinimumWidth = 6;
            this.UrunAd.Name = "UrunAd";
            this.UrunAd.Width = 125;
            // 
            // Adet
            // 
            this.Adet.HeaderText = "Adet";
            this.Adet.MinimumWidth = 6;
            this.Adet.Name = "Adet";
            this.Adet.Width = 125;
            // 
            // Fiyat
            // 
            this.Fiyat.HeaderText = "Fiyat";
            this.Fiyat.MinimumWidth = 6;
            this.Fiyat.Name = "Fiyat";
            this.Fiyat.Width = 125;
            // 
            // ToplamFiyat
            // 
            this.ToplamFiyat.HeaderText = "Toplam";
            this.ToplamFiyat.MinimumWidth = 6;
            this.ToplamFiyat.Name = "ToplamFiyat";
            this.ToplamFiyat.Width = 125;
            // 
            // Sil
            // 
            this.Sil.HeaderText = "Sil";
            this.Sil.MinimumWidth = 6;
            this.Sil.Name = "Sil";
            this.Sil.Text = "Sil";
            this.Sil.UseColumnTextForButtonValue = true;
            this.Sil.Width = 125;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.button3.Location = new System.Drawing.Point(1325, 512);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(179, 111);
            this.button3.TabIndex = 21;
            this.button3.Text = "Çıkış";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // lblnakit
            // 
            this.lblnakit.AutoSize = true;
            this.lblnakit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblnakit.Location = new System.Drawing.Point(140, 375);
            this.lblnakit.Name = "lblnakit";
            this.lblnakit.Size = new System.Drawing.Size(0, 25);
            this.lblnakit.TabIndex = 24;
            // 
            // btnnakit
            // 
            this.btnnakit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnnakit.Location = new System.Drawing.Point(26, 49);
            this.btnnakit.Name = "btnnakit";
            this.btnnakit.Size = new System.Drawing.Size(136, 69);
            this.btnnakit.TabIndex = 25;
            this.btnnakit.Text = "Nakit";
            this.btnnakit.UseVisualStyleBackColor = true;
            this.btnnakit.Click += new System.EventHandler(this.btnnakit_Click);
            // 
            // btnkart
            // 
            this.btnkart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnkart.Location = new System.Drawing.Point(202, 53);
            this.btnkart.Name = "btnkart";
            this.btnkart.Size = new System.Drawing.Size(125, 69);
            this.btnkart.TabIndex = 26;
            this.btnkart.Text = "Kart";
            this.btnkart.UseVisualStyleBackColor = true;
            this.btnkart.Click += new System.EventHandler(this.btnkart_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(930, 21);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(629, 439);
            this.flowLayoutPanel1.TabIndex = 28;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint_1);
            // 
            // lbltoplam
            // 
            this.lbltoplam.AutoSize = true;
            this.lbltoplam.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbltoplam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lbltoplam.Location = new System.Drawing.Point(693, 67);
            this.lbltoplam.Name = "lbltoplam";
            this.lbltoplam.Size = new System.Drawing.Size(123, 29);
            this.lbltoplam.TabIndex = 29;
            this.lbltoplam.Text = "Toplam : ";
            // 
            // txtnakit
            // 
            this.txtnakit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtnakit.Location = new System.Drawing.Point(833, 112);
            this.txtnakit.Name = "txtnakit";
            this.txtnakit.Size = new System.Drawing.Size(91, 30);
            this.txtnakit.TabIndex = 30;
            this.txtnakit.TextChanged += new System.EventHandler(this.txtnakit_TextChanged);
            // 
            // lblparaustu
            // 
            this.lblparaustu.AutoSize = true;
            this.lblparaustu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblparaustu.Location = new System.Drawing.Point(693, 173);
            this.lblparaustu.Name = "lblparaustu";
            this.lblparaustu.Size = new System.Drawing.Size(117, 29);
            this.lblparaustu.TabIndex = 32;
            this.lblparaustu.Text = "Para Üstü";
            this.lblparaustu.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnnakitkart
            // 
            this.btnnakitkart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnnakitkart.Location = new System.Drawing.Point(26, 134);
            this.btnnakitkart.Name = "btnnakitkart";
            this.btnnakitkart.Size = new System.Drawing.Size(135, 75);
            this.btnnakitkart.TabIndex = 34;
            this.btnnakitkart.Text = "Nakit+Kart";
            this.btnnakitkart.UseVisualStyleBackColor = true;
            this.btnnakitkart.Click += new System.EventHandler(this.btnnakitkart_Click);
            // 
            // comboboxşirketkartı
            // 
            this.comboboxşirketkartı.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboboxşirketkartı.FormattingEnabled = true;
            this.comboboxşirketkartı.Location = new System.Drawing.Point(389, 138);
            this.comboboxşirketkartı.Name = "comboboxşirketkartı";
            this.comboboxşirketkartı.Size = new System.Drawing.Size(255, 33);
            this.comboboxşirketkartı.TabIndex = 38;
            this.comboboxşirketkartı.Text = "Şirket Kartı Seç";
            this.comboboxşirketkartı.SelectedIndexChanged += new System.EventHandler(this.comboboxşirketkartı_SelectedIndexChanged);
            // 
            // btnsirketkarti
            // 
            this.btnsirketkarti.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnsirketkarti.Location = new System.Drawing.Point(202, 138);
            this.btnsirketkarti.Name = "btnsirketkarti";
            this.btnsirketkarti.Size = new System.Drawing.Size(170, 71);
            this.btnsirketkarti.TabIndex = 41;
            this.btnsirketkarti.Text = "Şirket Kartı İle Öde ";
            this.btnsirketkarti.UseVisualStyleBackColor = true;
            this.btnsirketkarti.Click += new System.EventHandler(this.btnsirketkarti_Click);
            // 
            // txtkart
            // 
            this.txtkart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtkart.Location = new System.Drawing.Point(689, 290);
            this.txtkart.Multiline = true;
            this.txtkart.Name = "txtkart";
            this.txtkart.Size = new System.Drawing.Size(198, 22);
            this.txtkart.TabIndex = 33;
            this.txtkart.TextChanged += new System.EventHandler(this.txtkart_TextChanged);
            // 
            // btnürünyönetimi
            // 
            this.btnürünyönetimi.BackColor = System.Drawing.Color.ForestGreen;
            this.btnürünyönetimi.FlatAppearance.BorderSize = 0;
            this.btnürünyönetimi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnürünyönetimi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnürünyönetimi.Location = new System.Drawing.Point(941, 511);
            this.btnürünyönetimi.Name = "btnürünyönetimi";
            this.btnürünyönetimi.Size = new System.Drawing.Size(196, 111);
            this.btnürünyönetimi.TabIndex = 42;
            this.btnürünyönetimi.Text = "Ürün Yönetimi";
            this.btnürünyönetimi.UseVisualStyleBackColor = false;
            this.btnürünyönetimi.Click += new System.EventHandler(this.btnürünyönetimi_Click);
            // 
            // lblbakiye
            // 
            this.lblbakiye.AutoSize = true;
            this.lblbakiye.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblbakiye.Location = new System.Drawing.Point(394, 184);
            this.lblbakiye.Name = "lblbakiye";
            this.lblbakiye.Size = new System.Drawing.Size(82, 25);
            this.lblbakiye.TabIndex = 44;
            this.lblbakiye.Text = "Bakiye :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(700, 524);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 25);
            this.label2.TabIndex = 45;
            this.label2.Text = "label2";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnraporlama
            // 
            this.btnraporlama.BackColor = System.Drawing.Color.ForestGreen;
            this.btnraporlama.FlatAppearance.BorderSize = 0;
            this.btnraporlama.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnraporlama.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnraporlama.Location = new System.Drawing.Point(1143, 511);
            this.btnraporlama.Name = "btnraporlama";
            this.btnraporlama.Size = new System.Drawing.Size(176, 111);
            this.btnraporlama.TabIndex = 46;
            this.btnraporlama.Text = "Raporlama";
            this.btnraporlama.UseVisualStyleBackColor = false;
            this.btnraporlama.Click += new System.EventHandler(this.btnraporlama_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(42, 478);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 29);
            this.label1.TabIndex = 47;
            this.label1.Text = "Ödeme Türü :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(684, 236);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(177, 29);
            this.label3.TabIndex = 48;
            this.label3.Text = "Kart Numarası :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(693, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 29);
            this.label4.TabIndex = 49;
            this.label4.Text = "Alınan Para :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(783, 533);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 16);
            this.label5.TabIndex = 50;
            this.label5.Text = "label5";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnkart);
            this.groupBox1.Controls.Add(this.btnnakit);
            this.groupBox1.Controls.Add(this.btnnakitkart);
            this.groupBox1.Controls.Add(this.btnsirketkarti);
            this.groupBox1.Controls.Add(this.comboboxşirketkartı);
            this.groupBox1.Controls.Add(this.lblbakiye);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(21, 471);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(650, 232);
            this.groupBox1.TabIndex = 51;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ödeme Türü :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(706, 607);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 16);
            this.label6.TabIndex = 52;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.label8.Location = new System.Drawing.Point(15, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(113, 31);
            this.label8.TabIndex = 54;
            this.label8.Text = "ÇiğServis";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // btnstokyönetimekranı
            // 
            this.btnstokyönetimekranı.Location = new System.Drawing.Point(799, 419);
            this.btnstokyönetimekranı.Name = "btnstokyönetimekranı";
            this.btnstokyönetimekranı.Size = new System.Drawing.Size(112, 78);
            this.btnstokyönetimekranı.TabIndex = 55;
            this.btnstokyönetimekranı.Text = "Stok Yönetimi";
            this.btnstokyönetimekranı.UseVisualStyleBackColor = true;
            this.btnstokyönetimekranı.Click += new System.EventHandler(this.btnstokyönetimekranı_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(705, 431);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 56;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(1569, 762);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnstokyönetimekranı);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtnakit);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnraporlama);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnürünyönetimi);
            this.Controls.Add(this.txtkart);
            this.Controls.Add(this.lblparaustu);
            this.Controls.Add(this.lbltoplam);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.lblnakit);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Çiğköfte Sıcak Satış Otomasyon Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label lblnakit;
        private System.Windows.Forms.Button btnnakit;
        private System.Windows.Forms.Button btnkart;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label lbltoplam;
        private System.Windows.Forms.TextBox txtnakit;
        private System.Windows.Forms.Label lblparaustu;
        private System.Windows.Forms.Button btnnakitkart;
        private System.Windows.Forms.ComboBox comboboxşirketkartı;
        private System.Windows.Forms.Button btnsirketkarti;
        private System.Windows.Forms.TextBox txtkart;
        private System.Windows.Forms.Button btnürünyönetimi;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn UrunAd;
        private System.Windows.Forms.DataGridViewTextBoxColumn Adet;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fiyat;
        private System.Windows.Forms.DataGridViewTextBoxColumn ToplamFiyat;
        private System.Windows.Forms.DataGridViewButtonColumn Sil;
        private System.Windows.Forms.Label lblbakiye;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnraporlama;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnstokyönetimekranı;
        private System.Windows.Forms.Button button2;
    }
}

