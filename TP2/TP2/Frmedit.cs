using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace TP2
{
    public partial class Frmedit : Form
    {
        public Frmedit()
        {
            InitializeComponent();
        }

        private void textBox1_Validated(object sender, EventArgs e)
        {

        }

        private void BtnQui_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnEff_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }

        private void BtnEn_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "txt files (*.txt)|*.txt";
            if ( saveFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK && saveFileDialog1.FileName.Length> 0)
            {
                
            }
        }
    }
}
