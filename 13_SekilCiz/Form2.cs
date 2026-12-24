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
    public partial class FircaBoyu : Form
    {
        public int Kalinlik
        {
            get { return tbFircaBoyu.Value; }
        }
        public FircaBoyu()
        {
            InitializeComponent();
        }


        private void bOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void tbFircaBoyu_ValueChanged(object sender, EventArgs e)
        {
            label1.Text = "Fırça boyu: " + tbFircaBoyu.Value.ToString();
        }
    }
}
