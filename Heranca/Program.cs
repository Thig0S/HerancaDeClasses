using System.Runtime.InteropServices;

namespace Heranca;

class Program
{
    static void Main(string[] args)
    {
        List<Pessoa> pessoas = new List<Pessoa>();

        //curso para os alunos
        Curso SistemasdaInformacao = new Curso("Sistemas da Informacao", "123456", 70, "Curso de desenvolvimento");

        Logradouro endereco = new Logradouro("Rua seu ze", "quebrada", "quebadra02", "LAges", "SC", "88900-090");
        //pessoa 
        Pessoa pessoa = new Pessoa("Nome", "09909900990", "123456789", endereco, "499999999", "perto da uniplac");

        Funcionario funcionario = new Funcionario("Robert Johnson");

        Aluno aluno1 = new Aluno("Thiago kovalski", "123123123", "123123", endereco, "499999999", "perto uniplac", "150780", SistemasdaInformacao);
        Aluno aluno2 = new Aluno("Samuel braz", "123123123", "123123", endereco, "499999999", "perto uniplac", "150780", SistemasdaInformacao);
        Aluno aluno3 = new Aluno("Pedro Correia", "123123123", "123123", endereco, "499999999", "perto uniplac", "150780", SistemasdaInformacao);

        Professor professor01 = new Professor(nome: "Luciano", areaAtuacao: "Tecnologia");
        Professor professor02 = new Professor(nome: "Sabrina", areaAtuacao: "Tecnologia");

        Coordenador coordenador = new Coordenador(senhaAlarme: "abcBolinhas");

        TecnicoAdiministrativo tec01 = new TecnicoAdiministrativo();
        TecnicoAdiministrativo tec02 = new TecnicoAdiministrativo(funcao: "Desenvolvedor");

        pessoas.Add(pessoa);
        pessoas.Add(aluno1);
        pessoas.Add(aluno2);
        pessoas.Add(aluno3);
        pessoas.Add(professor01);
        pessoas.Add(professor02);
        pessoas.Add(coordenador);
        pessoas.Add(tec01);
        pessoas.Add(tec02);

        foreach (Pessoa p in pessoas)
        {
            if (p is Pessoa)
                System.Console.WriteLine("Nome:" + p.Nome + p.Cpf + p.Endereco + p.Complemento + p.Nascimento);
            if (p is Aluno)
            {
                Aluno aluno = new Aluno();
                System.Console.WriteLine("Nome: " + aluno.Nome + "" + aluno.CursoAluno.Nome);
            }
            if (p is Professor)
            {
                Professor professor = new Professor();
                System.Console.WriteLine("Nome: " + professor.Nome + "" + professor.AreaAtuacao);
            }
            if (p is Coordenador)
            {
                Coordenador c = new Coordenador();
                System.Console.WriteLine("Nome: " + c.Nome + "" + c.SenhaAlarme);
            }
            if (p is TecnicoAdiministrativo)
            {
                TecnicoAdiministrativo t = new TecnicoAdiministrativo();
                System.Console.WriteLine("Nome: " + t.Nome + "" + t.Funcao);
            }
        }
        Console.ReadLine();
    }
}
