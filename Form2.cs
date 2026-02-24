using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

//Souleymane Sow Section 2 du projet

namespace Projet_POO
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            string currentDateTime = DateTime.Now.ToString();

            // Ajout de la date et l'heure au texte existant dans le widget TextBox
            this.Text = "Conversion de Temperature-" + currentDateTime;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Ferme la fenêtre actuelle (le formulaire)
            if (MessageBox.Show("Vous-voulez fermer l'App.?", "Fermer",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question).ToString() == "Yes")
            {
                this.Close();
            }
        }

        //La corvesion et la lecture de la température en gerant les exceptions
        private void button1_Click(object sender, EventArgs e)
        {


              Conversion conversion = new Conversion();
             // Conversion de C à F (quand on clique sur le bouton radio)
             if (radioButton1.Checked)
             {
                 // Regex assure que la valeur entrée sont des chiffres.
                 Regex obj = new Regex(@"^-?[0-9]+(?:\\\\\\\\.[0-9]+)?$");
                 if (!obj.IsMatch(textBox1.Text))
                 {
                     MessageBox.Show("Veuillez entrer une température valide");
                 }
                 else
                 {
                     conversion.Celsius = double.Parse(textBox1.Text);
                     double result = conversion.CelsiusToFahrenheit();
                     textBox2.Text = result.ToString();

                     string messageC;

                     textBox1.Font = new Font(textBox1.Font, FontStyle.Regular); // Réinitialisation du texte de bold à régulier

                     switch (double.Parse(textBox1.Text))
                     {
                         case double n when (n >= 100):
                             messageC = "L'eau entre en ébullition";
                             textBox1.ForeColor = Color.Red;
                             break;
                         case double n when (n >= 40):
                             messageC = "Bain chaud";
                             textBox1.ForeColor = Color.Red;
                             break;
                         case double n when (n >= 37):
                             messageC = "Température du corps";
                             textBox1.ForeColor = Color.Red;
                             break;
                         case double n when (n >= 30):
                             messageC = "Température de plage";
                             textBox1.ForeColor = Color.Green;
                             break;
                         case double n when (n >= 21):
                             messageC = "Température ambiante";
                             textBox1.ForeColor = Color.Green;
                             break;
                         case double n when (n >= 10):
                             messageC = "Journée fraîche";
                             textBox1.ForeColor = Color.Blue;
                             break;
                         case double n when (n >= 0):
                             messageC = "Point de congélation de l'eau";
                             textBox1.ForeColor = Color.Blue;
                             break;
                         case double n when (n >= -18):
                             messageC = "Journée très froide";
                             textBox1.ForeColor = Color.Black;
                             break;
                         default:
                             messageC = "Journée extrêmement froide (et le même numéro !)";
                             textBox1.Font = new Font(textBox1.Font, FontStyle.Bold);
                             break;
                     }


                     //Affichage dans le textbox 3 (Le textbox multiline)
                     textBox3.Text += string.Concat(double.Parse(textBox1.Text).ToString() + " C, " + result.ToString() + " F, " + messageC) + "\r\n";


                     // Création des documents XML
                     string dateHeure = DateTime.Now.ToString("G");
                     string path = @".\Files\ConversionsTemperatures.xml";

                     if (!Directory.Exists(Path.GetDirectoryName(path)))
                     {
                         Directory.CreateDirectory(Path.GetDirectoryName(path));
                     }

                     try
                     {
                         XDocument document;
                         XElement conversionTemp;

                         if (File.Exists(path))
                         {
                             document = XDocument.Load(path);
                             conversionTemp = new XElement("Conversion",
                                                       new XElement("Celsius", double.Parse(textBox1.Text).ToString()),
                                                       new XElement("Fahrenheit", result.ToString()),
                                                       new XElement("DateHeure", dateHeure));
                             document.Element("Conversions").Add(conversionTemp);
                         }
                         else
                         {
                             conversionTemp = new XElement("Conversion",
                                                       new XElement("Celsius", double.Parse(textBox1.Text).ToString()),
                                                       new XElement("Fahrenheit", result.ToString()),
                                                       new XElement("DateHeure", dateHeure));
                             document = new XDocument(new XElement("Conversions", conversionTemp));
                         }

                         document.Save(path);
                         MessageBox.Show("Le fichier XML a été sauvegardé avec succèes!", "Fichier sauvegardé");
                     }
                     catch (IOException ex)
                     {
                         MessageBox.Show(ex.Message, "IOException");
                     }
                     finally
                     {
                       
                     }

                 }


             }

             // Conversion de F à C
             else if (radioButton2.Checked)
             {
                 // Regex assure que la valeur entrée sont des chiffres.
                 Regex obj = new Regex(@"^-?[0-9]+(?:\\\\\\\\.[0-9]+)?$");
                 if (!obj.IsMatch(textBox1.Text))
                 {
                     MessageBox.Show("Veuillez entrer une température valide");
                 }
                 else
                 {
                     conversion.Fahrenheit = double.Parse(textBox1.Text);
                     double result = conversion.FahrenheitToCelsius();
                     textBox2.Text = result.ToString();

                     string messageF;

                     textBox1.Font = new Font(textBox1.Font, FontStyle.Regular); // Réinitialisation du texte de bold à régulier

                     switch (double.Parse(textBox1.Text))
                     {
                         case double n when (n >= 212):
                             messageF = "L'eau entre en ébullition";
                             textBox1.ForeColor = Color.Red;
                             break;
                         case double n when (n >= 104):
                             messageF = "Bain chaud";
                             textBox1.ForeColor = Color.Red;
                             break;
                         case double n when (n >= 98.6):
                             messageF = "Température du corps";
                             textBox1.ForeColor = Color.Red;
                             break;
                         case double n when (n >= 86):
                             messageF = "Température de plage";
                             textBox1.ForeColor = Color.Green;
                             break;
                         case double n when (n >= 70):
                             messageF = "Température ambiante";
                             textBox1.ForeColor = Color.Green;
                             break;
                         case double n when (n >= 50):
                             messageF = "Journée fraîche";
                             textBox1.ForeColor = Color.Blue;
                             break;
                         case double n when (n >= 32):
                             messageF = "Point de congélation de l'eau";
                             textBox1.ForeColor = Color.Blue;
                             break;
                         case double n when (n >= 0):
                             messageF = "Journée très froide";
                             textBox1.ForeColor = Color.Black;
                             break;
                         default:
                             messageF = "Journée extrêmement froide (et le même numéro !)";
                             textBox1.Font = new Font(textBox2.Font, FontStyle.Bold);
                             break;
                     }

                     //Affichage dans le textbox 3 (Le textbox multiline)
                     textBox3.Text += double.Parse(textBox1.Text).ToString() + " F, " + string.Concat(result.ToString() + " C, " + messageF) + "\r\n";


                     // Création des documents XML
                     string dateHeure = DateTime.Now.ToString("G");
                     string path = @".\Files\ConversionsTemperatures.xml";

                     if (!Directory.Exists(Path.GetDirectoryName(path)))
                     {
                         Directory.CreateDirectory(Path.GetDirectoryName(path));
                     }

                     try
                     {
                         XDocument document;
                         XElement conversionTemp;

                         if (File.Exists(path))
                         {
                             document = XDocument.Load(path);
                             conversionTemp = new XElement("Conversion",
                                                         new XElement("Farenheit", double.Parse(textBox1.Text).ToString()),
                                                         new XElement("Celsius", result.ToString()),
                                                         new XElement("DateHeure", dateHeure));
                             document.Element("Conversions").Add(conversionTemp);
                         }
                         else
                         {
                             conversionTemp = new XElement("Conversion",
                                                         new XElement("Farenheit", double.Parse(textBox1.Text).ToString()),
                                                         new XElement("Celsius", result.ToString()),
                                                         new XElement("DateHeure", dateHeure));
                             document = new XDocument(new XElement("Conversions", conversionTemp));
                         }

                         document.Save(path);
                         MessageBox.Show("Le fichier XML a été sauvegardé avec succès!", "Fichier sauvegardé");
                     }
                     catch (IOException ex)
                     {
                         MessageBox.Show(ex.Message, "IOException");
                     }
                     finally
                     {
                       
                     }
                 }
             }
        }




        //Lire le fichier texte
        private void button2_Click_1(object sender, EventArgs e)
         {
            
                 string path = @".\Files\ConversionsTemperatures.xml";

                 try
                 {
                     XDocument doc = XDocument.Load(path);
                     MessageBox.Show(doc.ToString(), "Contenu du fichier de températures XML");


                 }
                 catch (FileNotFoundException)
                 {
                     MessageBox.Show("Le chemin " + path + " n'a pas été trouvé.", "Fichier introuvable");
                 }
                 catch (DirectoryNotFoundException)
                 {
                     MessageBox.Show(path + "n'a pas été trouvé", "Dossier introuvable");
                 }
                 catch (IOException ex)
                 {
                     MessageBox.Show(ex.Message, "IOException");
                 }   
        }
               string dir = @".\Files\";

        //Supprimer tous les fichier
        private void button3_Click_1(object sender, EventArgs e)
        {
            string path = @".\TempFiles\ConversionsTemperatures.xml";

              try
              {
                  if (
                  MessageBox.Show("Êtes vous sûr de vouloir supprimer tous les fichiers de résultats?", "Supprimer tous les fichiers",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Question).ToString() == "Yes")
                  {
                      Directory.Delete(dir, true);
                      MessageBox.Show(@"Tous les fichiers ont été supprimés avec succès", "Dossier et fichiers supprimés");
                  }
              }
              catch (DirectoryNotFoundException)
              {
                  MessageBox.Show("Le dossier " + path + " n'a pas été trouvé", "Erreur de suppression");
              }
              catch (IOException ex)
              {
                  throw new Exception(ex.Message);
              }
        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
                label1.Text = "C";
                label2.Text = "F";
        }

        private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
        {
                label1.Text = "F";
                label2.Text = "C";
        }
    }
}
