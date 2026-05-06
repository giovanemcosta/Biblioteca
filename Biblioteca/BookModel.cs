using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class BookModel
    {
        //
        //atríbutos
        //
        private string _isbn;
        private string _title;
        private string _author;
        private int _pages;
        private string _genre;
        private bool _borrowed;

        //
        //propriedades
        //
        public string Isbn
        {
            get
            {
                return _isbn;
            }
            set
            {
                _isbn = value;
            }
        }
        public string Title
        {
            get { return _title; }
            set { _title = value;}
        }

        //
        //métodos
        //
        public BookModel(string isbn, string title, string author, int pages, string genre)
        {
            this._isbn = isbn;
            this._title = title;    
            this._author = author;
            this._pages = pages;
            this._genre = genre;
            this._borrowed = false;  
        }
        
        public BookModel()
        {
            this._isbn = "";
            this._title = "";  
            this._author = "";
            this._pages = 0;
            this._genre = "";
            this._borrowed = false;
        }


    }
}
