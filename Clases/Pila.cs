using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pila
    {
        Nodo cima = null;
        //Apilar(Push o insertar)
        //Desapilar()
        public void Apilar(int d)
        {

            //1.Crear Nodo
            Nodo nuevo = new Nodo();
            nuevo.dato = d;
            if(cima == null)
            {
                cima = nuevo;
            }
            else
            {
                nuevo.sig = cima;
                cima = nuevo;
            }
        }
        public int Desapilar()
        {
            int dato= 0;
            if(cima != null)
            {
                dato = cima.dato;

                cima = cima.sig;
            }

            return dato;
        }
    }
}
