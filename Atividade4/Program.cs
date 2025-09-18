using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Atividade4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario f = new Funcionario();
            Engenheiro e = new Engenheiro();
            Professor p = new Professor();
            f.Trabalhar();
            e.Trabalhar();
            p.Trabalhar();
        }
        public class Funcionario
        {
           public virtual void Trabalhar()
            {
                Console.WriteLine("O funcionario esta trabalhando");
            }   
        } 
        public class Engenheiro : Funcionario
         {
            public override void Trabalhar()
            {
                Console.WriteLine("O engenheiro esta fazendo um projeto");
            }

         }
       public class Professor : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O prefessor esta dando aula");
            }
        }
    }
}
