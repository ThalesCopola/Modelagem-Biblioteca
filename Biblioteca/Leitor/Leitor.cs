using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca;

namespace Biblioteca
{
    public class Leitor
    {  
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        public List<Livro> Livros { get; set; } = new List<Livro>();
    }
}
