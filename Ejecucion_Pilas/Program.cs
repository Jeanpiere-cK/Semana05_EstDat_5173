using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion_Pilas
{
    public class Program
    {
        static void Main(string[] args)
        {
            Pila pl = new Pila();
            pl.Apilar(3);
            pl.Apilar(7);
            pl.Apilar(42);

            //1.Ejecución
            int valor = pl.Desapilar();
            Console.WriteLine(valor);
            //2.Ejecución
            Console.WriteLine(pl.Desapilar());
            //3.Ejecución
            Console.WriteLine(pl.Desapilar());
            //4,Ejecuciones
            Console.WriteLine(pl.Desapilar());
        }
    }
}
