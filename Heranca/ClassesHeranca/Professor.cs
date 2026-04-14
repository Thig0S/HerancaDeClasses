class Professor : Funcionario
{
    public string AreaAtuacao;
    public string Titulacao;

    public Professor(string nome = "", string cpf = "", string rg = "", string nascimento = "", Logradouro endereco = null, string numero = "", string complemento = "", string matricula = "", decimal salario = 0, string areaAtuacao = "", string titulacao = "") : base(nome, cpf, rg, nascimento, endereco, numero, complemento, matricula, salario)
    {
        AreaAtuacao = areaAtuacao;
        Titulacao = titulacao;
    }
}