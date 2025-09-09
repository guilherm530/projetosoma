using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_soma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1 passo- Declarar as variaveis
            float numero1, numero2, numero3, total;
            string nome;

            Console.WriteLine("Projeto soma");
            Console.WriteLine("Digite o seu nome: ");
            nome = Console.ReadLine();

            Console.WriteLine("Digite o primeiro numero");
            numero1 = float.Parse( Console.ReadLine());

            Console.WriteLine("Digite o segundo numero");
            numero2 = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite o Terceiro numero");
            numero3 = float.Parse(Console.ReadLine());

            // 2º Etapa - Processamento

            total = numero1 + numero2 * numero3;

            // 3º Etapa - saída
            Console.WriteLine("Olá " + nome + ", o resultado é " + total);



            Console.WriteLine("Pressione <ENTER> para continuar ");
            Console.ReadKey();
        }
    }
}
