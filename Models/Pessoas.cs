namespace Pessoa.Models;

public class Pessoas
{
    public string Nome { get; set; }

    public Pessoas(string nome)
    {
        Nome = nome;
    }

    public virtual string Apresentacao()
    {
        return $"Sou: {Nome}";
    }
}