using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje3_Sinema_Bufe_Satis_Uygulaması
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int kasatutar = 0;
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int misir, bilet, su, cay, toplam;
            misir=Convert.ToInt16(txtMisir.Text);
            bilet=Convert.ToInt16(txtBilet.Text);
            su=Convert.ToInt16(txtSu.Text);
            cay=Convert.ToInt16(txtCay.Text);

            toplam = misir * 4 + su * 1 + cay * 2 + bilet * 8;
            lblToplam.Text="Toplam:" +toplam.ToString() + " TL";


            kasatutar = kasatutar + toplam;
            lblKasa.Text = "Kasa:" + kasatutar.ToString() + " TL";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtBilet.Text = "";
            txtCay.Text = "";
            txtBilet.Text = "";
            txtMisir.Focus();
        }
    }
}
