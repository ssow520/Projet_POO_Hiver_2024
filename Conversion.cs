using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Souleymane Sow Section 2 du projet

namespace Projet_POO
{

    //La classe Qui nous permet de convertir les températures 
     internal class Conversion
      {
          private double celsius;
          private double fahrenheit;

          public double Celsius
          {
              get { return celsius; } set { celsius = value; }
          }

          public double Fahrenheit
          {
              get { return fahrenheit; } set { fahrenheit = value; }
          }

          public double CelsiusToFahrenheit()
          {
              return (celsius * 9 / 5) + 32;
          }
          public double FahrenheitToCelsius()
          {
              return (fahrenheit - 32) * 5 / 9;
          }
      }
}
