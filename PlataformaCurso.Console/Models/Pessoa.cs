using System;

namespace PlataformaCursos.Models;

public abstract class Pessoa
{
    public string Nome { get; set; }
    public string? Email { get; set; } // Email é tratado como opcional pelo sistema
    public DateTime DataCadastro { get; set; }
    public DateTime DataNascimento { get; set; }
    public string NumeroTelefone { get; set; }
    public Endereco? Endereco {  get; set; }

    public Pessoa(string nome, string? email, DateTime dataCadastro, DateTime dataNascimento, string numeroTelefone)
    {
        Nome = nome;
        if (string.IsNullOrWhiteSpace(email))
        {
            Email = null;
        } 
        else
        {
            Email = email;
        }
        DataCadastro = dataCadastro; // .Now
        DataNascimento = dataNascimento;  // Aqui a data já vem válida (foi tratada no Program.cs)
        // Posteriormente validar a string dada pelo usuário
        NumeroTelefone = numeroTelefone;
    }
    public virtual void ListarCompleto()
    {
        Console.WriteLine($"Nome*: {Nome}");

        if (Email == null)
        {
            Console.WriteLine("Email não cadastrado.");
        }
        else
        {
            Console.WriteLine($"Email: {Email}");
        }

        Console.WriteLine($"Data de Cadastro: {DataCadastro}");
        Console.WriteLine($"Data de Nascimento*: {DataNascimento}"); 
        Console.WriteLine($"Número de Telefone*: {NumeroTelefone}");

        if (Endereco != null)
        {
            Endereco.MostrarDados();
        }
        else
        {
            Console.WriteLine("Aluno com nenhum endereço cadastrado.");
        }
        
    }

    public virtual void ListarAbreviado()
    {
        Console.WriteLine($"Nome: {Nome}");
    }

    public void AdicionarEndereco(Endereco? endereco)
    {
        Endereco = endereco;
    }
}
