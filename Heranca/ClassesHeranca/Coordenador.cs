class Coordenador : Funcionario
{
    public string SenhaAlarme;

    public Coordenador(string nome = "", string cpf = "", string rg = "", string nascimento = "", Logradouro endereco = null, string numero = "", string complemento = "", string matricula = "", decimal salario = 0, string senhaAlarme = "") : base(nome, cpf, rg, nascimento, endereco, numero, complemento, matricula, salario)
    {
        SenhaAlarme = senhaAlarme;
    }
}