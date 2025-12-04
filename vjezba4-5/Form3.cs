using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace vjezba4_5
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void ButtonS_Click(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter("studenti.txt", true);
            string linija = textBoxIme.Text + "|" + textBoxPrezime.Text + "|" + comboBoxRaz.SelectedItem + "|" + comboBoxUspjeh.SelectedItem;
            sw.WriteLine(linija);
            sw.Close();
            textBoxIme.Clear();
            textBoxPrezime.Clear();
            comboBoxRaz.SelectedIndex = -1;
            comboBoxUspjeh.SelectedIndex = -1;
            MessageBox.Show("Podaci spremljeni.");
        }

        private void ButtonZ_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
