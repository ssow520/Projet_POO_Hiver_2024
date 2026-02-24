using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Souleymane Sow, Projet sur lotto Max section 1

namespace Projet_POO
{
    internal class GenererNombre
    {
        private Random random = new Random();
        private List<int> nombresGenerer = new List<int>();
        public string NombresUniques()
        {
            while (nombresGenerer.Count < 8)
            {
                int nombre;
                {
                    nombre = random.Next(1, 51);
                    if (nombresGenerer.Contains(nombre) == false)
                    {
                        nombresGenerer.Add(nombre);
                    }
                }
            }
            string result = string.Join(", ", nombresGenerer.Take(7)) + 
                ", Complémentaire " + nombresGenerer.Last();
            return result;
        }
    }
}
