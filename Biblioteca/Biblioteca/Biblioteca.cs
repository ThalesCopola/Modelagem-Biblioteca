using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca;

namespace Biblioteca
{
    public class Biblioteca
    {
        public List<Livro> Livros { get; set; } = new();
        public List<Leitor> Leitores { get; set; } = new();

        public void EmprestarLivro(Livro livro, Leitor leitor)
        {
            if (livro.Disponivel)
            {
                livro.Disponivel = false;

                livro.Leitores.Add(leitor);
                leitor.Livros.Add(livro);

                Console.WriteLine($"Livro '{livro.Titulo}' emprestado para {leitor.Nome}");
            }
            else
            {
                Console.WriteLine("Livro já está emprestado.");
            }
        }


        public void DevolverLivro(Livro livro, Leitor leitor)
        {
            if (livro.Leitores.Contains(leitor))
            {
                livro.Disponivel = true;

                livro.Leitores.Remove(leitor);
                leitor.Livros.Remove(livro);

                Console.WriteLine($"Livro '{livro.Titulo}' devolvido por {leitor.Nome}");
            }
            else
            {
                Console.WriteLine("Este leitor não possui este livro.");
            }
        }
        public void ListarLivrosDisponiveis()
        {
            Console.WriteLine("\nLivros disponíveis:");

            foreach (var livro in Livros)
            {
                if (livro.Disponivel)
                {
                    Console.WriteLine($"{livro.Titulo} - {livro.Autor}");
                }
            }
        }
        public void ListarLivrosEmprestados()
        {
            Console.WriteLine("\nLivros emprestados:");

            foreach (var livro in Livros)
            {
                if (!livro.Disponivel)
                {
                    foreach (var leitor in livro.Leitores)
                    {
                        Console.WriteLine($"{livro.Titulo} → {leitor.Nome} {leitor.Sobrenome}");
                    }
                }
            }
        }
    }
}

