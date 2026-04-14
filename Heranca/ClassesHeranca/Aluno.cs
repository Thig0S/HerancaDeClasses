class Aluno : Pessoa
{
    public string Matricula;
    public Curso CursoAluno;

    public Aluno(string nome = "", string cpf = "", string rg = "", Logradouro? endereco = null, string numero = "", string complemento = "", string matricula = "", Curso curso = null) : base(nome, cpf, rg, endereco, numero, complemento)
    {
        Matricula = matricula;
        CursoAluno = curso;
    }
}