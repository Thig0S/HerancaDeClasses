class Funcionario : Pessoa
{
    public string Matricula;
    public decimal Salario;

    public Funcionario(string nome = "", string cpf = "", string rg = "", Logradouro endereco = null, string numero = "", string complemento = "", string matricula = "", decimal salario = 0) : base(nome, cpf, rg, endereco, numero, complemento)
    {
        Matricula = matricula;
        Salario = salario;
    }
}