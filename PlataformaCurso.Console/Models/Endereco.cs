namespace PlataformaCursos.Models;

public class Endereco
{
    public string Logradouro {  get; set; }
    public string? Numero {  get; set; } // Número é opcional
    public string? Complemento { get; set; } // Complemento é opcional
    public string Bairro {  get; set; }
    public string Cidade {  get; set; }
    public string Estado {  get; set; }
    public string CEP {  get; set; }

    public Endereco(string logradouro, string? numero, string? complemento, string bairro, string cidade, string estado, string cep){
        Logradouro = logradouro;
        if (string.IsNullOrWhiteSpace(numero))
        {
            Numero = null;
        }
        else
        {
            Numero = numero;
        }

        if (string.IsNullOrWhiteSpace(complemento))
        {
            Complemento = null;
        }
        else
        {
            Complemento = complemento;
        }

        Bairro = bairro;
        Cidade = cidade;
        Estado = estado;
        CEP = cep;
    }

    public void MostrarDados()
    {
        Console.WriteLine($"Logradouro*: {Logradouro}");
        Console.WriteLine($"Número: {Numero}");
        Console.WriteLine($"Complemento: {Complemento}");
        Console.WriteLine($"Bairro*: {Bairro}");
        Console.WriteLine($"Cidade*: {Cidade}");
        Console.WriteLine($"Estado*: {Estado}");
        Console.WriteLine($"CEP*: {CEP}");
    }
}