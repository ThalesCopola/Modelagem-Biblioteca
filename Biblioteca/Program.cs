using Biblioteca;

namespace Biblioteca
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Biblioteca biblioteca = new Biblioteca();

            Livro livro1 = new Livro { Titulo = "Joaquim", Autor = "Machado de Assis" };
            Livro livro2 = new Livro { Titulo = "1984", Autor = "George Orwell" };

            Leitor leitor1 = new Leitor { Nome = "João", Sobrenome = "Silva" };
            Leitor leitor2 = new Leitor { Nome = "Maria", Sobrenome = "Souza" };

            biblioteca.Livros.Add(livro1);
            biblioteca.Livros.Add(livro2);

            biblioteca.Leitores.Add(leitor1);
            biblioteca.Leitores.Add(leitor2);

            Console.WriteLine("Voce deseja emprestar o livro Joaquim para João? (S/N)");
            string? resposta1 = Console.ReadLine();

            if  (resposta1?.ToUpper().Trim() == "S")
                {
                biblioteca.EmprestarLivro(livro1, leitor1);
            }

            Console.WriteLine("Voce deseja emprestar o livro 1984 para Maria? (S/N)");
            string? resposta2 = Console.ReadLine();

            if (resposta2?.ToUpper().Trim() == "S")
                {
                biblioteca.EmprestarLivro(livro2, leitor2);
            }

            biblioteca.ListarLivrosDisponiveis();
            biblioteca.ListarLivrosEmprestados();

            Console.WriteLine("Voce deseja devolver o livro Joaquim? (S/N)");
            string? resposta3 = Console.ReadLine();

            if(resposta3?.ToUpper().Trim() == "S")
                {
                biblioteca.DevolverLivro(livro1, leitor1);
            }

            biblioteca.ListarLivrosDisponiveis();

            Console.ReadLine(); 
        }
    }
}