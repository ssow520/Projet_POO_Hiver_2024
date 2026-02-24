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
using System.Reflection.Emit;

//Souleymane Sow, Projet sur lotto Max section 1

namespace Projet_POO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {      
           GenererNombre generateur = new GenererNombre();

            string result = generateur.NombresUniques();
            string dateHeure = DateTime.Now.ToString("G");
            string output = $"MAX, {dateHeure}\n{result}\t";
            MessageBox.Show(result);
        
            
            // Affichage dans le textBox
            MessageBox.Show(output, ", Résultats LottoMAX");
            textBox1.Text = output;

            string path = @".\Files\LottoMaxNbrs.txt";

            // Créer le dossier si il n'existe pas
            if (!Directory.Exists(Path.GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
            }

            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
                {
                    using (StreamWriter textOut = new StreamWriter(fs))
                    {
                        textOut.Write(textBox1.Text);
                    }
                }
                MessageBox.Show("Le fichier a été sauvegardé avec succès", "Fichier sauvegardé");
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(path + " pas trouvé.", "Fichier Introuvable");
            }
            catch (DirectoryNotFoundException)
            {
                MessageBox.Show(path + " pas trouvé.", "Dossier introuvable");
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "IOException");
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            string path = @".\Files\LottoMaxNbrs.txt";

            try
            {
                using (FileStream fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Read))
                {
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        string fileContent = sr.ReadToEnd();
                        MessageBox.Show(fileContent, "Contenu du fichier LottoMaxNbrs.txt");
                    }
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(path + "pas trouvé.", "Fichier introuvable");
            }
            catch (DirectoryNotFoundException)
            {
                MessageBox.Show(path + "pas trouvé.", "Dossier introuvable");
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "IO Exception");
            }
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
            this.Text = this.Text + " " +
                DateTime.Now.ToShortDateString() + " " +
                DateTime.Now.ToShortTimeString();
        }
    }
}
