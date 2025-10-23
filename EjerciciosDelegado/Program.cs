using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosDelegado
{
    internal class Program
    {
        public delegate void ValidarNumero(int x);

        public static void MayorACero(int a)
        {
            Console.WriteLine(a > 0);
        }

        private static void EsPar(int n)
        {
            if (n % 2 == 0)
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }
                ;
        }
        static void Main(string[] args)
        {
            ValidarNumero validate = MayorACero;

            //asociar el nuevo metodo 
            validate = EsPar;
            validate += MayorACero;

            //se ejecuta el delegado
            validate(3);
        }

       
    }
}
