using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Parcial1Programacion1G2
{
    public class Moto : Vehiculo
    {
        // Atributo adicional propio de Moto
        public int Cilindraje { get; set; }

        public Moto(string marca, string modelo, int anio, int cilindraje)
            : base(marca, modelo, anio)
        {
            Cilindraje = cilindraje;
        }

        // Sobrescritura de MostrarInformacion()
        public override void MostrarInformacion()
        {
            Console.WriteLine("  Moto:");
            Console.WriteLine("  Marca:      " + Marca);
            Console.WriteLine("  Modelo:     " + Modelo);
            Console.WriteLine("  Año:        " + Anio);
            Console.WriteLine("  Cilindraje: " + Cilindraje + " cc");
        }

        // Sobrescritura de Encender()
        public override void Encender()
        {
            Console.WriteLine(" La moto " + Marca + " " + Modelo + " enciende con arranque eléctrico.");
        }
    }
}
