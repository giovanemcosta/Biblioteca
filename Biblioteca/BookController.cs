using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class BookController
    {
        private int _column, _row, _width, _height;
        private string _title;
        private List<string> _fields;

        //atributo que representa um registo de livro
         private BookModel _model;
        //atributo que representa a tabela com todos os livros 
        private List<BookModel> _books;
        



        public BookController(int column, int row)
        {
            this._column = column;
            this._row = row;

            this._model = new BookModel();
            this._books = new List<BookModel>();
            //preencher _books com todos os livros do banco de dados 

            this._fields = new List<string>();
            this._fields.Add("ISBN           :");
            this._fields.Add("Título         :");
            this._fields.Add("Autor          :");
            this._fields.Add("Nº de página    :");
            this._fields.Add("Gênero         :");
            this._fields.Add("Emprestado     :");

            this._width = this._fields[0].Length + 2 + 30;
            this._height = this._fields.Count + 2 + 1;
        }
        public void EnterData(string which)
        {
            if (which == "PK")
            {

                //solicita a entrada da chave primaria ISBN
                int col, row;
                col = this._column + 1 + this._fields[0].Length;
                row = this._row + 2;
                Console.SetCursorPosition(col, row);  
                this._model.isbn = Console.ReadLine();
            }
            else
            {

                //solicita a entrada dos outros dados

            }
        }

        private bool FindBook()
        {
            bool found = false;

            for (int i = 0;  i < this._books.Count; i++)
            {
                if (this._books[i].isbn == this._model.isbn)
                {
                    found = true;
                    break;
                }
            }


            return found;
        }
        public void CRUD()
        {
            bool found;

            //preparar a tela de Livro
            this.ShowForm();
            this.EnterData("PK");
            found = FindBook();
            if (found)
            {
                Console.SetCursorPosition(20, 20);
                Console.WriteLine("Achei o livro");
            }
            else
            {
                Console.SetCursorPosition(20, 20);
                Console.WriteLine("Não achei o livro");
            }
            Console.ReadKey();
        }
        private void ShowForm()
        {
            Tela tela = new Tela();
            tela.MontarMoldura(this._column,this._row, 
                this._column + this._width,this._row + _height );

            int row = this._row + 1;
            tela.Centralizar(this._column, this._column + this._width, 
                this._row, "Cadastro de Livros");

            row++;
            for (int i = 0; i < this._fields.Count; i++)
            {
                Console.SetCursorPosition(this._column, row);
                Console.Write(this._fields[i]);
                row++;
            }
        }
    }
    
}
