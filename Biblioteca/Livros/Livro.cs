using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca;

namespace Biblioteca
{
    public class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponivel { get; set; } = true;
        public List<Leitor> Leitores { get; set; } = new List<Leitor>();
    }
}
