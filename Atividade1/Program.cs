using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Atividade1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador comp = new Computador();
            
            comp.LigarComputador();
        }
        public class Computador
        {
            public Processador processador;

            public void LigarComputador()
            {
                Console.WriteLine("O Computador está funcionando");
                processador = new Processador();
                processador.Iniciar();

            }
        }
        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador iniciado");
            } 
        }
    }
}
