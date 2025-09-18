using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade3
{
    internal class Program
    {
        static void Main(string[] args)
        {
             Contador contador = new Contador();
            contador.Mul(1, 2);
            contador.Mul(1, 2, 3);
            contador.Mul(1, 2, 3, 4);
        }
        public class Contador
        {
            
            public void Mul(int a, int b)
            {
                Console.WriteLine(a * b);
            }
            public void Mul(int a, int b, int c)
            {
                Console.WriteLine(a * b * c);
            }
            public void Mul(int a, int b, int c, int d)
            {
                Console.WriteLine(a * b * c * d);
            }
        }
    }
}
