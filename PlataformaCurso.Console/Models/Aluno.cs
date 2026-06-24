using System;

namespace PlataformaCursos.Models;

public class Aluno : Pessoa
{
    public string NumMatricula {  get; set; }
    public List<Curso> Cursos { get; set; }

    public Aluno(string nome, string? email, DateTime dataCadastro, 
        DateTime dataNascimento, string numeroTelefone, string numMatricula) : base(nome, email, dataCadastro, dataNascimento, numeroTelefone)
    {
        NumMatricula = numMatricula;
        Cursos = new List<Curso>();
    }

    public override void ListarCompleto()
    {
        base.ListarCompleto();
        Console.WriteLine($"Número de matrícula*: {NumMatricula}");
    }

    public override void ListarAbreviado()
    {
        base.ListarAbreviado();
        Console.WriteLine($"Número de Matrícula: {NumMatricula}");
    }

    public void AdicionarCurso(Curso c)
    {
        if (Cursos.Count == 3)
        {
            Console.WriteLine("Limite de cursos atingido.");
            return;
        }

        bool encontrouCurso = false;

        // Aqui ocorre a validação se o curso já foi adicionado
        // Depois ajustar a lógica para sair pela validação e não pelo break
        foreach (Curso curso in Cursos)
        {
            if (c.NomeCurso.Equals(curso.NomeCurso))
            {
                encontrouCurso = true;
                break;
            }
        }

        if (encontrouCurso)
        {
            Console.WriteLine("Aluno já está vinculado ao curso.");
            return;
        }
        else
        {
            Cursos.Add(c);
            Console.WriteLine($"{c.NomeCurso} adicionado ao Aluno(a) {Nome} com sucesso.");
        }
    }

    public void ListarCursos()
    {
        if (Cursos.Count == 0)
        {
            Console.WriteLine("Nenhum curso cadastrado no sistema.");
            return;
        }

        foreach (Curso curso in Cursos)
        {
            Console.WriteLine("========== CURSO ==========");
            Console.WriteLine($"Nome do Curso: {curso.NomeCurso}");
            Console.WriteLine($"Carga Horária: {curso.CargaHoraria}");
        }
    }

    public void ListarCursosAbreviado()
    {
        if (Cursos.Count == 0)
        {
            Console.WriteLine("Nenhum curso cadastrado no sistema.");
            return;
        }

        foreach(Curso curso in Cursos)
        {
            Console.WriteLine($"Curso: {curso.NomeCurso}");
        }
    }

    public bool LimiteCursos()
    {
        return Cursos.Count == 3;
    }

}
