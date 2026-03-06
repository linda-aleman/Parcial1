using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1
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
            base.MostrarInformacion();
            Console.WriteLine("Tipo: sedan");
            Console.WriteLine("Número de puertas: " + NumeroPuertas);
        }

        public override void Encender()
        {
            Console.WriteLine("El carro se enciende con llave o botón.");
        }
    }

    public class Moto : Vehiculo
    {
        public int Cilindraje { get; set; }

        public Moto(string marca, string modelo, int anio, int cilindraje)
            : base(marca, modelo, anio)
        {
            Cilindraje = cilindraje;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("Moto:");
            Console.WriteLine("Marca: " + Marca);
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Año: " + Anio);
            Console.WriteLine("Cilindraje: " + Cilindraje + " cc");
        }

        public override void Encender()
        {
            Console.WriteLine("La moto se enciende con arranque eléctrico o patada.");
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

            // TODO: Crear una lista de tipo Vehiculo
            // Ejemplo: List<Vehiculo> vehiculos = new List<Vehiculo>();
            List<Vehiculo> vehiculos = new List<Vehiculo>();

            // TODO: Crear al menos DOS objetos de clases hijas
            // Ejemplo: Carro, Moto
            Vehiculo carro1 = new Carro("Toyota", "Corolla", 2022, 4);
            Moto moto1 = new Moto("Honda", "navi", 2021, 125);

            // TODO: Agregar los objetos a la lista
            vehiculos.Add(carro1);
            vehiculos.Add(moto1);

            // TODO: Recorrer la lista usando foreach
            foreach (Vehiculo v in vehiculos)
            {
                v.MostrarInformacion();
                v.Encender();
                Console.WriteLine("----------------------------");
            }

            Console.WriteLine();
            Console.WriteLine("Programa finalizado.");
            Console.ReadKey();
        }
    }
}
