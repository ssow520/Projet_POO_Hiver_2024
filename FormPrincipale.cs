using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projet_POO
{
    public partial class FormPrincipale : Form
    {
        public FormPrincipale()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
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
            Form obj = new Form();
            obj.Show();
        }
    }
}
