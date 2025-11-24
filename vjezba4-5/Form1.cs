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

namespace vjezba4_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSpremi_Click(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter("studenti.txt", true);
            string linija = textBoxIme.Text + "|" + textBoxPrezime.Text + "|" + textBoxIndex.Text;
            sw.WriteLine(linija);
            sw.Close();
            textBoxIme.Clear();
            textBoxPrezime.Clear();
            textBoxIndex.Clear();
            MessageBox.Show("Podaci spremljeni.");
        }

        private void buttonPrikazi_Click(object sender, EventArgs e)
        {
            List<string> studenti = new List<string>();
            StreamReader sr = new StreamReader("studenti.txt");
            string linija = sr.ReadLine();
            while (linija!=null)
            {
                linija= linija.Replace("|", " ");
                studenti.Add(linija);
                linija = sr.ReadLine();
            }
            listBoxStudenti.DataSource = studenti;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            List<string> studenti = new List<string>();
            StreamReader sr = new StreamReader("studenti.txt");
            string linija = sr.ReadLine();
            while (linija != null)
            {
                linija = linija.Replace("|", " ");
                studenti.Add(linija);
                linija = sr.ReadLine();
            }
            listBoxStudenti.DataSource = studenti;
        }
    }
    
}
