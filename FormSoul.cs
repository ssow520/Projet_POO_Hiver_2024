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

//Souleymane Sow Projet POO section 1

namespace Projet_POO
{
    public partial class FormSoul : Form
    {
        public FormSoul()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Ferme la fenêtre actuelle (le formulaire)
            DialogResult dialogResult = MessageBox.Show("Voulez-vous quitter l'application?",
                                             "Quitter",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           // MessageBox.Show(this.Text.Length.ToString());
            //this.Text = this.Text + " " +
              //  DateTime.Now.ToShortDateString() + " " +
                //DateTime.Now.ToShortTimeString();
           // MessageBox.Show(this.Text.Length.ToString());
            label2.Text = "Dat : " + DateTime.Now.ToShortDateString() + ", Temps : " + DateTime.Now.ToShortTimeString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 obj = new Form1();
            obj.Show();
        }

        string dir = @".\Files\";

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (
                MessageBox.Show("Êtes vous sûr de vouloir supprimer les fichiers?", "Supprimer les fichiers",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question).ToString() == "Yes")
                {
                    Directory.Delete(dir, true);
                    MessageBox.Show(@"Les numéros de lotterie ont été supprimés", "Dossier et fichiers supprimés");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de suppression du dossier: " + ex.Message, "Erreur");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            Form2 obj = new Form2();
            obj.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Chemin des fichiers XML à supprimer
            string path = @".\Files\ConversionsTemperatures.xml";
          
            // Supprimer le premier fichier XML
            if (File.Exists(path))
            {
                try
                {
                    File.Delete(path);
                    MessageBox.Show("Les fichiers XML  supprimés avec succès.");
                }
                catch (IOException ex)
                {
                    MessageBox.Show("Une erreur s'est produite lors de la suppression des fichiers XML :\n" + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Les fichiers XML  n'existent pas.");
            }
        }
    }
}
