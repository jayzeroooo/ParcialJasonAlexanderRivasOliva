using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Parcial1Programacion1G2
{
    public class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }

        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine("Vehículo:");
            Console.WriteLine("Marca: " + Marca);
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Año: " + Anio);
        }

        public virtual void Encender()
        {
            Console.WriteLine("El vehículo se está encendiendo...");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   SISTEMA DE VEHICULOS - PARCIAL   ");
            Console.WriteLine("====================================");
            Console.WriteLine();

            // Crear una lista de tipo Vehiculo
            List<Vehiculo> vehiculos = new List<Vehiculo>();

            // Crear objetos de las clases hijas
            Carro carro1 = new Carro("Mustang", "Shellby", 2002, 2);
            Carro carro2 = new Carro("Nissan", "370Z", 2006, 2);
            Moto moto1 = new Moto("Hero", "160R", 2021, 600);
            Moto moto2 = new Moto("honda", "Navi", 2023, 700);

            // Agregar los objetos a la lista
            vehiculos.Add(carro1);
            vehiculos.Add(carro2);
            vehiculos.Add(moto1);
            vehiculos.Add(moto2);

            // Recorrer la lista usando foreach
            foreach (Vehiculo v in vehiculos)
            {
                v.MostrarInformacion();
                v.Encender();
                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("Programa finalizado.");
            Console.ReadKey();
        }
    }
}