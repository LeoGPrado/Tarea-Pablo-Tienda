using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaPablinTienda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Analizando datos de tu tarjeta...");
            Console.ReadLine();
            Console.Write("Cantidad de dinero disponible: ");
            float dineroInicial = float.Parse(Console.ReadLine());

            Tienda tienda = new Tienda(dineroInicial);

            int opcion = 0;
            while (opcion != 2)
            {
                Console.Clear();
                Console.WriteLine("Bienvenido a nuestra tienda de juegos de Itch.io (Ahora en formato fisico :3), Agradecemos su visita.");
                Console.WriteLine($"Tu cantidad de dinero disponible: {tienda.Dinero}");
                Console.WriteLine("1.- Poner en el carrito");
                Console.WriteLine("2.- Finalizar compra");
                Console.Write("Opcion: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        tienda.ComprarJuego();
                        break;

                    case 2:
                        tienda.FinalizarCompra();
                        break;

                    default:
                        Console.WriteLine("Opcion invalida.");
                         break;
            
                }

            }
        }
    }
}


