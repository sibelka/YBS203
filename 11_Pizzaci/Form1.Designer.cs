namespace Pizzaci
{
    partial class FormPizza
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbSalam = new System.Windows.Forms.CheckBox();
            this.cbSosis = new System.Windows.Forms.CheckBox();
            this.cbBiber = new System.Windows.Forms.CheckBox();
            this.cbZeytin = new System.Windows.Forms.CheckBox();
            this.cbMisir = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbAdet = new System.Windows.Forms.TextBox();
            this.tbAd = new System.Windows.Forms.TextBox();
            this.tbAdres = new System.Windows.Forms.TextBox();
            this.lbKalinlik = new System.Windows.Forms.ListBox();
            this.bSiparis = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Müşteri adı:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(41, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Adres:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(41, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Hamur kalınlığı:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbMisir);
            this.groupBox1.Controls.Add(this.cbZeytin);
            this.groupBox1.Controls.Add(this.cbBiber);
            this.groupBox1.Controls.Add(this.cbSosis);
            this.groupBox1.Controls.Add(this.cbSalam);
            this.groupBox1.Location = new System.Drawing.Point(52, 176);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(259, 242);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Üstüne Koyun:";
            // 
            // cbSalam
            // 
            this.cbSalam.AutoSize = true;
            this.cbSalam.Location = new System.Drawing.Point(21, 32);
            this.cbSalam.Name = "cbSalam";
            this.cbSalam.Size = new System.Drawing.Size(65, 20);
            this.cbSalam.TabIndex = 0;
            this.cbSalam.Text = "Salam";
            this.cbSalam.UseVisualStyleBackColor = true;
            // 
            // cbSosis
            // 
            this.cbSosis.AutoSize = true;
            this.cbSosis.Location = new System.Drawing.Point(21, 70);
            this.cbSosis.Name = "cbSosis";
            this.cbSosis.Size = new System.Drawing.Size(60, 20);
            this.cbSosis.TabIndex = 1;
            this.cbSosis.Text = "Sosis";
            this.cbSosis.UseVisualStyleBackColor = true;
            // 
            // cbBiber
            // 
            this.cbBiber.AutoSize = true;
            this.cbBiber.Location = new System.Drawing.Point(21, 111);
            this.cbBiber.Name = "cbBiber";
            this.cbBiber.Size = new System.Drawing.Size(58, 20);
            this.cbBiber.TabIndex = 2;
            this.cbBiber.Text = "Biber";
            this.cbBiber.UseVisualStyleBackColor = true;
            // 
            // cbZeytin
            // 
            this.cbZeytin.AutoSize = true;
            this.cbZeytin.Location = new System.Drawing.Point(21, 153);
            this.cbZeytin.Name = "cbZeytin";
            this.cbZeytin.Size = new System.Drawing.Size(62, 20);
            this.cbZeytin.TabIndex = 3;
            this.cbZeytin.Text = "Zeytin";
            this.cbZeytin.UseVisualStyleBackColor = true;
            // 
            // cbMisir
            // 
            this.cbMisir.AutoSize = true;
            this.cbMisir.Location = new System.Drawing.Point(21, 194);
            this.cbMisir.Name = "cbMisir";
            this.cbMisir.Size = new System.Drawing.Size(54, 20);
            this.cbMisir.TabIndex = 4;
            this.cbMisir.Text = "Mısır";
            this.cbMisir.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(41, 462);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Adet:";
            // 
            // tbAdet
            // 
            this.tbAdet.Location = new System.Drawing.Point(136, 459);
            this.tbAdet.Name = "tbAdet";
            this.tbAdet.Size = new System.Drawing.Size(100, 22);
            this.tbAdet.TabIndex = 5;
            this.tbAdet.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbAd
            // 
            this.tbAd.Location = new System.Drawing.Point(136, 29);
            this.tbAd.Name = "tbAd";
            this.tbAd.Size = new System.Drawing.Size(489, 22);
            this.tbAd.TabIndex = 6;
            // 
            // tbAdres
            // 
            this.tbAdres.Location = new System.Drawing.Point(136, 72);
            this.tbAdres.Name = "tbAdres";
            this.tbAdres.Size = new System.Drawing.Size(489, 22);
            this.tbAdres.TabIndex = 7;
            // 
            // lbKalinlik
            // 
            this.lbKalinlik.FormattingEnabled = true;
            this.lbKalinlik.ItemHeight = 16;
            this.lbKalinlik.Items.AddRange(new object[] {
            "İnce",
            "Kalın"});
            this.lbKalinlik.Location = new System.Drawing.Point(175, 112);
            this.lbKalinlik.Name = "lbKalinlik";
            this.lbKalinlik.Size = new System.Drawing.Size(120, 20);
            this.lbKalinlik.TabIndex = 8;
            // 
            // bSiparis
            // 
            this.bSiparis.Location = new System.Drawing.Point(524, 455);
            this.bSiparis.Name = "bSiparis";
            this.bSiparis.Size = new System.Drawing.Size(101, 23);
            this.bSiparis.TabIndex = 9;
            this.bSiparis.Text = "Sipariş Ver";
            this.bSiparis.UseVisualStyleBackColor = true;
            this.bSiparis.Click += new System.EventHandler(this.bSiparis_Click);
            // 
            // FormPizza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(791, 521);
            this.Controls.Add(this.bSiparis);
            this.Controls.Add(this.lbKalinlik);
            this.Controls.Add(this.tbAdres);
            this.Controls.Add(this.tbAd);
            this.Controls.Add(this.tbAdet);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormPizza";
            this.Text = "Pizza Sipariş Formu";
            this.Load += new System.EventHandler(this.FormPizza_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox cbMisir;
        private System.Windows.Forms.CheckBox cbZeytin;
        private System.Windows.Forms.CheckBox cbBiber;
        private System.Windows.Forms.CheckBox cbSosis;
        private System.Windows.Forms.CheckBox cbSalam;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbAdet;
        private System.Windows.Forms.TextBox tbAd;
        private System.Windows.Forms.TextBox tbAdres;
        private System.Windows.Forms.ListBox lbKalinlik;
        private System.Windows.Forms.Button bSiparis;
    }
}

