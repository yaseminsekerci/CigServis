namespace WindowsFormsApp17
{
    partial class FrmUrunYonetimi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnekle = new System.Windows.Forms.Button();
            this.btngüncelle = new System.Windows.Forms.Button();
            this.btnsil = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txturunıd = new System.Windows.Forms.TextBox();
            this.txtürünadı = new System.Windows.Forms.TextBox();
            this.txtfiyat = new System.Windows.Forms.TextBox();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.checkBoxaktif = new System.Windows.Forms.CheckBox();
            this.btnresimsec = new System.Windows.Forms.Button();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btncıkıs = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // btnekle
            // 
            this.btnekle.Location = new System.Drawing.Point(305, 518);
            this.btnekle.Name = "btnekle";
            this.btnekle.Size = new System.Drawing.Size(202, 94);
            this.btnekle.TabIndex = 0;
            this.btnekle.Text = "Ekle";
            this.btnekle.UseVisualStyleBackColor = true;
            this.btnekle.Click += new System.EventHandler(this.btnekle_Click);
            // 
            // btngüncelle
            // 
            this.btngüncelle.Location = new System.Drawing.Point(530, 518);
            this.btngüncelle.Name = "btngüncelle";
            this.btngüncelle.Size = new System.Drawing.Size(224, 94);
            this.btngüncelle.TabIndex = 1;
            this.btngüncelle.Text = "Güncelle";
            this.btngüncelle.UseVisualStyleBackColor = true;
            this.btngüncelle.Click += new System.EventHandler(this.btngüncelle_Click);
            // 
            // btnsil
            // 
            this.btnsil.Location = new System.Drawing.Point(794, 525);
            this.btnsil.Name = "btnsil";
            this.btnsil.Size = new System.Drawing.Size(179, 87);
            this.btnsil.TabIndex = 2;
            this.btnsil.Text = "Sil";
            this.btnsil.UseVisualStyleBackColor = true;
            this.btnsil.Click += new System.EventHandler(this.btnsil_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Ürün ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 151);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Ürün Adı";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 214);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Birim / Kg Fiyatı :";
            // 
            // txturunıd
            // 
            this.txturunıd.Location = new System.Drawing.Point(141, 98);
            this.txturunıd.Name = "txturunıd";
            this.txturunıd.Size = new System.Drawing.Size(100, 22);
            this.txturunıd.TabIndex = 7;
            // 
            // txtürünadı
            // 
            this.txtürünadı.Location = new System.Drawing.Point(141, 151);
            this.txtürünadı.Name = "txtürünadı";
            this.txtürünadı.Size = new System.Drawing.Size(100, 22);
            this.txtürünadı.TabIndex = 8;
            // 
            // txtfiyat
            // 
            this.txtfiyat.Location = new System.Drawing.Point(141, 208);
            this.txtfiyat.Name = "txtfiyat";
            this.txtfiyat.Size = new System.Drawing.Size(100, 22);
            this.txtfiyat.TabIndex = 9;
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.AutoScroll = true;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(378, 33);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(595, 466);
            this.flowLayoutPanel2.TabIndex = 18;
            this.flowLayoutPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel2_Paint);
            // 
            // checkBoxaktif
            // 
            this.checkBoxaktif.AutoSize = true;
            this.checkBoxaktif.BackColor = System.Drawing.SystemColors.Control;
            this.checkBoxaktif.Location = new System.Drawing.Point(16, 274);
            this.checkBoxaktif.Name = "checkBoxaktif";
            this.checkBoxaktif.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.checkBoxaktif.Size = new System.Drawing.Size(85, 20);
            this.checkBoxaktif.TabIndex = 25;
            this.checkBoxaktif.Text = "Aktif Ürün";
            this.checkBoxaktif.UseVisualStyleBackColor = false;
            // 
            // btnresimsec
            // 
            this.btnresimsec.Location = new System.Drawing.Point(3, 532);
            this.btnresimsec.Name = "btnresimsec";
            this.btnresimsec.Size = new System.Drawing.Size(129, 67);
            this.btnresimsec.TabIndex = 26;
            this.btnresimsec.Text = "Resim Seç";
            this.btnresimsec.UseVisualStyleBackColor = true;
            this.btnresimsec.Click += new System.EventHandler(this.btnresimsec_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Location = new System.Drawing.Point(16, 319);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(147, 180);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 29;
            this.pictureBox3.TabStop = false;
            // 
            // btncıkıs
            // 
            this.btncıkıs.Image = global::WindowsFormsApp17.Properties.Resources.images__3_3;
            this.btncıkıs.Location = new System.Drawing.Point(1105, 12);
            this.btncıkıs.Name = "btncıkıs";
            this.btncıkıs.Size = new System.Drawing.Size(121, 90);
            this.btncıkıs.TabIndex = 15;
            this.btncıkıs.UseVisualStyleBackColor = true;
            this.btncıkıs.Click += new System.EventHandler(this.btncıkıs_Click);
            // 
            // FrmUrunYonetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(1238, 624);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.btnresimsec);
            this.Controls.Add(this.checkBoxaktif);
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.btncıkıs);
            this.Controls.Add(this.txtfiyat);
            this.Controls.Add(this.txtürünadı);
            this.Controls.Add(this.txturunıd);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnsil);
            this.Controls.Add(this.btngüncelle);
            this.Controls.Add(this.btnekle);
            this.Name = "FrmUrunYonetimi";
            this.Text = "Ürün Yönetimi";
            this.Load += new System.EventHandler(this.FrmUrunYonetimi_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnekle;
        private System.Windows.Forms.Button btngüncelle;
        private System.Windows.Forms.Button btnsil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txturunıd;
        private System.Windows.Forms.TextBox txtürünadı;
        private System.Windows.Forms.TextBox txtfiyat;
        private System.Windows.Forms.Button btncıkıs;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.CheckBox checkBoxaktif;
        private System.Windows.Forms.Button btnresimsec;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}