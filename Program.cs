using Pessoa.Models;

class Program
{
    static void Main(string[] args)
    {
        var sofia = new Pessoas("Sofia");
        var professor = new Professores("John Doe", "Matematica");

        Console.WriteLine(sofia.Apresentacao());
        Console.WriteLine(professor.Apresentacao());
    }
}