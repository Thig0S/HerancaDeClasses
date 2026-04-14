class TecnicoAdiministrativo : Funcionario
{
    public string Funcao;

    public TecnicoAdiministrativo(string nome = "", string cpf = "", string rg = "", string nascimento = "", Logradouro endereco = null, string numero = "", string complemento = "", string matricula = "", decimal salario = 0, string funcao = "") : base(nome, cpf, rg, nascimento, endereco, numero, complemento, matricula, salario)
    {
        Funcao = funcao;
    }
}