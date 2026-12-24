using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CizimProgrami
{
    public partial class Form1 : Form
    {
        Color fircaRengi = Color.Black;
        int kalinlik = 6;
        List<Nokta> noktalar = new List<Nokta>();

        public Form1()
        {
            InitializeComponent();
        }

        private void renkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog renkDialog = new ColorDialog();

            if (renkDialog.ShowDialog() == DialogResult.OK)
            {
                fircaRengi = renkDialog.Color;
            }
        }

        private void yardimToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Her hakkı saklıdır.\nSibel Kuzgun Akın (c) 2026", "Yardım");
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            Nokta a = new Nokta(fircaRengi, e.X, e.Y, kalinlik);
            a.Ciz(this.CreateGraphics());
            noktalar.Add(a);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (Nokta a in noktalar)
            {
                a.Ciz(this.CreateGraphics());
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Nokta n = new Nokta(fircaRengi, e.X, e.Y, kalinlik);
                n.Ciz(this.CreateGraphics());
                noktalar.Add(n);
            }
        }

        private void fircaBoyuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FircaBoyu frm = new FircaBoyu();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                kalinlik = frm.Kalinlik;
                MessageBox.Show("Yeni kalınlık: " + kalinlik);
            }
        }
    }

    /***************************************************************************/
    public class Nokta
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Color Renk { get; set; }
        public int Kalinlik { get; set; }
        public Nokta(Color renk, int x = 0, int y = 0, int kalinlik = 3)
        {
            X = x;
            Y = y;
            Renk = renk;
            Kalinlik = kalinlik;
        }
        public void Ciz(Graphics g)
        {
            using (SolidBrush firca = new SolidBrush(Renk))
            {
                g.FillEllipse(firca, X - Kalinlik/2, Y - Kalinlik/2, Kalinlik, Kalinlik);
            }
        }
    }

}
