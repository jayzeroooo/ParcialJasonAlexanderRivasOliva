using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Parcial1Programacion1G2
{
    public class Carro : Vehiculo
    {
        public int NumeroPuertas { get; set; }

        public Carro(string marca, string modelo, int anio, int numeroPuertas)
            : base(marca, modelo, anio)
        {
            NumeroPuertas = numeroPuertas;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("Carro:");
            Console.WriteLine("Marca: " + Marca);
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Año: " + Anio);
            Console.WriteLine("Número de Puertas: " + NumeroPuertas);
        }

        public override void Encender()
        {
            Console.WriteLine("El carro " + Marca + " " + Modelo + " enciende con llave.");
        }
    }
}