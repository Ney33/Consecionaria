using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consecionaria._1
{
    internal class Auto
    {
        public Auto(string iD, string modelo, string marca, string color, string precio)
        {
            ID = iD;
            Modelo = modelo;
            Marca = marca;
            Color = color;
            Precio = precio;
        }

        public string ID { get; set; }
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public string Color { get; set; }
        public string Precio { get; set; }

    }
}
