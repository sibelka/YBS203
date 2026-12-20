using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzaci
{
    public partial class FormPizza : Form
    {
        public FormPizza()
        {
            InitializeComponent();
        }

        private void FormPizza_Load(object sender, EventArgs e)
        {

        }

        private void bSiparis_Click(object sender, EventArgs e)
        {
            DialogResult sonuc;
            sonuc = MessageBox.Show("Siparişiniz hazırlansın mı?", "Pizza Siparişi", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (sonuc == DialogResult.Yes)
            {
                MessageBox.Show("Sayın " + tbAd.Text + ", siparişiniz hazırlanıyor...", "Pizza Siparişi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                string mesaj;
                mesaj = "Teslimat adresi: " + tbAdres.Text + "\n";
                mesaj += tbAdet.Text + " adet pizza" + "\n";
                mesaj += "Hamur kalınlığı: " + lbKalinlik.Text + "\n";

                mesaj += "Malzemeler:\n";
                if (cbSalam.Checked) mesaj += "* Salam\n";
                if (cbSosis.Checked) mesaj += "* Sosis\n";
                if (cbBiber.Checked) mesaj += "* Biber\n";
                if (cbZeytin.Checked) mesaj += "* Zeytin\n";
                if (cbMisir.Checked) mesaj += "* Mısır\n";

                MessageBox.Show(mesaj, "Sipariş Detayı");


            }
            else
                MessageBox.Show("Sipariş iptal edildi", "Pizza Siparişi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
