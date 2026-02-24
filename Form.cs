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

//Souleymane Sow Projet de la session d'hiver 2024 section 1

namespace Loto_Max
{
    public partial class Form : System.Windows.Forms.Form
    {
        private Random Random = new Random();

        public Form()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          HashSet<int>nombres = new HashSet<int>();
            while(nombres.Count < 7)
            {
                nombres.Add(Random.Next(1, 50));
            }
            int complementaire = Random.Next(1, 50);
            while (nombres.Contains(complementaire))
            {
                complementaire = Random.Next(1, 50);
            }
            string resultat = " MAX, " + DateTime.Now.ToString("G") + " \n " +
                string.Join(", ", nombres) + ", Complémentaire " + complementaire;

            textBox1.Text = resultat;File.AppendAllText("LottoMaxNbrs.txt", resultat + " \n ");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Ferme la fenêtre actuelle (le formulaire)
            if (MessageBox.Show("Vous-voulez quitter l'App.?", "Quitter",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question).ToString() == "Yes")
            {
                this.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //MessageBox.Show(this.Text.Length.ToString());
            this.Text = this.Text + " " +
                DateTime.Now.ToShortDateString() + " " +
                DateTime.Now.ToShortTimeString();
            //MessageBox.Show(this.Text.Length.ToString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string content = File.ReadAllText("LottoMaxNbrs.txt");
            MessageBox.Show(content, "Résultats Lotto MAX", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
