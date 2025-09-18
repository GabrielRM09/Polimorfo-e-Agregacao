using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Casa casa = new Casa();
            casa.ECasa();
        }
        public class Casa
        {
            private Porta porta;
            public void ECasa()
            {
                porta = new Porta();
                porta.Abrir();
            }
        }
        public class Porta
        {
        public void Abrir()
            {
                Console.WriteLine("A porta abriu");
            }
        }
    }
}
