using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pila
    {
        public Nodo cima=null;

        //apilar(PUSH)
        public void Insertar(int d)
        {
            //1. crear nodo
            Nodo nuevo = new Nodo();
            nuevo.dato = d;

            /*reducir código
            nuevo.siguiente = cima;
            cima = nuevo;*/

            if (cima == null)
            {
                cima = nuevo;
            }
            else
            {
                nuevo.siguiente = cima;
                cima = nuevo;
            }
        }
        //Desapilar
        public int Desapilar()
        {
            int dato = 0;
            if (cima !=null)
            {
                dato = cima.dato;
                cima = cima.siguiente;
            }

            return dato;
            
        }

    }
}
