using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaPablinTienda
{
    internal class Productos
    {
        public string nombreDelJuego;
        public int Cantidad;
        public float Precio;
        public string Descripcion;

        public Productos(string nombre, int cantidad, float precio, string descripcion)
        {
            nombreDelJuego = nombre;
            Cantidad = cantidad;
            Precio = precio;
            Descripcion = descripcion;
        }
    }

    public class Tienda
    {
        public float Dinero;
        private List<Productos> inventario = new List<Productos>();
        private List<Productos> carrito = new List<Productos>();

        public Tienda(float dineroInicial)
        {
            Dinero = dineroInicial;

           
            inventario.Add(new Productos("Lynx Of The Wild West", 5, 9.5f, "(Acompaña a un lince sherif en una aventura donde lo mas entretenido es cerrar el juego)"));
            inventario.Add(new Productos("Echoes Of The Classroom", 10, 1.5f , "(O un sol por que no se puede acabar)"));
            inventario.Add(new Productos("We Will Not Be", 3, 12, "(El nomidado a los premios GOTY en 1991, el que rompio todos los records interplanetarios)"));

        }

        public void ComprarJuego()
        {
            Console.WriteLine("Juegos disponibles:");
            for (int i = 0; i < inventario.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {inventario[i].nombreDelJuego} - Stock: {inventario[i].Cantidad} - Precio: {inventario[i].Precio} - Descripcion: {inventario[i].Descripcion}");
            }

            Console.Write("Selecciona el juego que desees (*Cerraba el programa :'v*): ");
            int indice = int.Parse(Console.ReadLine()) - 1;

            if (indice >= 0 && indice < inventario.Count)
            {
                Productos seleccionado = inventario[indice];
                if (seleccionado.Cantidad > 0)
                {
                    if (Dinero >= seleccionado.Precio)
                    {
                        Dinero -= seleccionado.Precio;
                        seleccionado.Cantidad--;

                        carrito.Add(new Productos(seleccionado.nombreDelJuego, 1, seleccionado.Precio, (" ")));

                        Console.WriteLine($"Agregaste {seleccionado.nombreDelJuego} al carrito.");
                    }
                    else
                    {
                        Console.WriteLine("No tienes el suficiente dinero para este juego.");
                    }
                }
                else
                {
                    Console.WriteLine("Ya no hay stock de este juego (Mentira).");
                }
            }
            else
            {
                Console.WriteLine("Opcion invalida.");
            }
            Console.ReadLine();
        }

        public void FinalizarCompra()
        {
            Console.WriteLine("Compra finalizada.");
            float total = 0;
            Console.WriteLine("Los juegos que compraste:");
            foreach (var juego in carrito)
            {
                Console.WriteLine($"- {juego.nombreDelJuego} ({juego.Precio})");
                total += juego.Precio;
            }
            Console.WriteLine($"Total gastado: {total}");
            Console.WriteLine($"Tu dinero restante: {Dinero}");
            Console.WriteLine("Tus productos que van a llegar el 32 de septiembre, recuerda poner bien tus datos aqui:");
            Console.WriteLine("https://www.PaginaFalsaPaestafaryrobardatos.com");
            Console.ReadLine();
        }
    }
}
    

