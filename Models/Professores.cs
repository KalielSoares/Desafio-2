namespace Pessoa.Models;

public class Professores : Pessoas
{
    
    private string _Disciplina { get; set; }
    
    public Professores(string Nome, string disciplina) : base(Nome)
    {
        _Disciplina = disciplina;
    }
    
    public override string Apresentacao()
    {
        return $"Sou: {Nome}, professor de {_Disciplina}";
    }
    
}