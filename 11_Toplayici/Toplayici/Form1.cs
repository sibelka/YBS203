using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Toplayici
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show("Programdan çıkılıyor", "Çıkış");
        }

        private void Form1_KoordinatGoster(object sender, MouseEventArgs e)
        {
            MessageBox.Show("X: " + e.X + "\nY: " + e.Y, "Koordinatlar");
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            string strSayi1 = txtSayi1.Text;
            double sayi1 = Convert.ToDouble(strSayi1);

            string strSayi2 = txtSayi2.Text;
            double sayi2 = Convert.ToDouble(strSayi2);

            double toplam = sayi1 + sayi2;
            string strToplam = toplam.ToString();

            txtSonuc.ReadOnly = true;
            txtSonuc.Text = strToplam;

            MessageBox.Show(strSayi1 + " + " + strSayi2 + " = " + strToplam, "Toplam");
        }
    }
}
