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

namespace vjezba4_5
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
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
            listBox1.DataSource = studenti;
            sr.Close();
        }

        private void button1_Click(object sender, EventArgs e)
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
            listBox1.DataSource = studenti;
            sr.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> studenti = new List<string>();
            StreamReader sr = new StreamReader("studenti.txt");
            string linija = sr.ReadLine();
            while (linija != null)
            {
                string [] razlomljena = linija.Split('|');
                if (razlomljena[2] == comboBox1.SelectedItem.ToString())
                {
                    linija = linija.Replace("|", " ");
                    studenti.Add(linija);
                }
                linija = sr.ReadLine();
            }
            listBox1.DataSource = studenti;
            sr.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<string> studenti = new List<string>();
            StreamReader sr = new StreamReader("studenti.txt");
            string uc = listBox1.SelectedItem.ToString();
            string temp = null;
            string linija = sr.ReadLine();
            while (linija != null)
            {
                linija = linija.Replace("|", " ");
                studenti.Add(linija);
                linija = sr.ReadLine();
            }
            listBox1.DataSource = studenti;

            foreach ( string student in studenti)
            {
                if (uc == student)
                {
                    temp = uc;
                    break;

                }
            }
            if (temp != null)
            {
                studenti.Remove(temp);
            }

           listBox1.DataSource = null;
            listBox1.DataSource = studenti;
            sr.Close();
        }
    }
}
