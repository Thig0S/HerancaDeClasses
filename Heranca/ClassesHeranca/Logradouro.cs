class Logradouro
{
    public string Nome;
    public string Tipo;
    public string Bairro;
    public string Cidade;
    public string Estado;
    public string Cep;

    public Logradouro(string nome, string tipo, string bairro, string cidade, string estado, string cep)
    {
        Nome = nome;
        Tipo = tipo;
        Bairro = bairro;
        Cidade = cidade;
        Estado = estado;
        Cep = cep;
    }
}