using System.Security.Cryptography.X509Certificates;

class Pessoa
{
    public string Nome;
    public string Cpf;
    public string Rg;
    public DateTime Nascimento;
    public Logradouro Endereco;
    public string Numero;
    public string Complemento;

    public Pessoa(string nome = "", string cpf = "",
     string rg = "", Logradouro? endereco = null, string numero = "",
      string complemento = "")
    {
        Nome = nome;
        Cpf = cpf;
        Rg = rg;
        Nascimento = new DateTime();
        Endereco = endereco;
        Numero = numero;
        Complemento = complemento;
    }

}