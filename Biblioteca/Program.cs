using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BookController bookController = new BookController(18, 5);

            string opcao = "";
            List<string> opcoesMenu = new List<string>();
            opcoesMenu.Add("1 - Livros     ");
            opcoesMenu.Add("2 - Alunos     ");
            opcoesMenu.Add("3 - Emprestimo ");
            opcoesMenu.Add("4 - Relatórios ");
            opcoesMenu.Add("0 - Sair       ");

            Tela minhaTela = new Tela(ConsoleColor.Yellow, ConsoleColor.DarkGreen);

            while (true)
            {

                minhaTela.PrepararTela("Sistema de Biblioteca");
                opcao = minhaTela.MostrarMenu(2, 2, opcoesMenu);

                if (opcao == "0")
                {
                    //sai do sistema
                    Console.Clear();
                    Console.WriteLine("Adeus, e obrigado pelos peixes");
                    break;
                }
                if (opcao == "1")
                {

                    bookController.CRUD();

                }
            }
        }
    }
}