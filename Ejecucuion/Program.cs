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
            
            pila.Insertar(1);
            pila.Insertar(2);
            pila.Insertar(3);

            //1. ejecucion
            int valor = pila.Desapilar();
            Console.WriteLine(valor);
            //2. ejecucion
            Console.WriteLine(pila.Desapilar());
            //3. ejecucion
            Console.WriteLine(pila.Desapilar());
            //4. ejecucion
            Console.WriteLine(pila.Desapilar());


        }
    }
}
