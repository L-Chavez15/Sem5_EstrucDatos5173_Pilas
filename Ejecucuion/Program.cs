using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecucuion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pila pila = new Pila();

            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("-------------MENU-------------");
                Console.WriteLine("1.APILAR LIBRO");
                Console.WriteLine("2.DESAPILAR LIBRO");
                Console.WriteLine("hola");
                Console.WriteLine("0.SALIR");
                Console.WriteLine("------------------------------");
                Console.Write("Seleccione una opción: ");

                op = int.Parse(Console.ReadLine());
                Console.WriteLine("\n");
                switch (op)
                { 
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    case 1:
                        Libro l = new Libro();
                        Console.Write("INGRESE NOMBRE DEL LIBRO: ");
                        l.titulo = Console.ReadLine();
                        Console.Write("INGRESE NOMBRE DEL AUTOR: ");
                        l.autor = Console.ReadLine();
                        Console.Write("INGRESE AÑO DE PUBLICACION: ");
                        l.anio = int.Parse(Console.ReadLine());
                        Console.Write("INGRESE CANTIDAD DE PAGINAS: ");
                        l.paginas = int.Parse(Console.ReadLine());
                        pila.Apilar(l);
                        Console.WriteLine("LIBRO REGISTRADO CORRECTAMENTE");
                        break;
                    case 2:
                        Libro l2 =pila.Desapilar();
                        if (l2!=null)
                        {
                            Console.WriteLine(pila.Desapilar());
                        }
                        else
                        {
                            Console.WriteLine("LA PILA ESTA VACIA");
                        }
                        break;
                    default:
                        break;
                }

                Console.ReadKey();
            }
            while (op!=0);
            


        }
    }
}
