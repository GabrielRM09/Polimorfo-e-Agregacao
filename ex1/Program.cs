using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo_overload
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculo calculo = new Calculo();
            calculo.Somar(2, 2, 2, 2);
            calculo.Somar(10, 5);
            calculo.Somar(10, 5, 2);
            calculo.Somar(10, 5, 2, 10);
        }
        public class Calculo
        {
            public void Somar(int a, int b)
            {
                Console.WriteLine(a + b);
            }
            public void Somar(int a, int b, int c)
            {
                Console.WriteLine(a + b + c);
            }
            public void Somar(int a, int b, int c, int d)
            {
                Console.WriteLine(a + b + c + d);
            }
        }
    }
}