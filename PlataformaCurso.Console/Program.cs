using System;
using System.Globalization; // Para usar um dos parâmetros do TryParseExact
using PlataformaCursos.Models;

public class Program
{
    public static void Main(String[] args)
    {
        // List<Pessoa> Pessoas = new List<Pessoa>();
        // Se o projeto comportar mais de um tipo de Pessoa, a lista de Pessoas é implementada ao invés da lista de Alunos
        List<Aluno> Alunos = new List<Aluno>(); 
        List<Curso> Cursos = new List<Curso>();

        // Cursos pré-definidos já no sistema (Hard Code)
        Cursos.Add(new Curso("Curso de C#", 20));
        Cursos.Add(new Curso("Curso de Angular", 50));
        Cursos.Add(new Curso("Curso de Banco de Dados", 25));
        Cursos.Add(new Curso("Curso de Git", 15));
        Cursos.Add(new Curso("Curso de HMTL/CSS/JS", 50));

        int op;
        do
        {
            Console.WriteLine("========== MENU ==========");
            Console.WriteLine("1. Adicionar Aluno");
            Console.WriteLine("2. Listar Alunos");
            Console.WriteLine("3. Listar Cursos Disponíveis");
            Console.WriteLine("4. Associar um Aluno a um Curso");
            Console.WriteLine("5. Listar Aluno - Cursos");
            // Console.WriteLine("6. Listar Curso - Alunos"); A ser feito
            Console.WriteLine("9. Encerrar Programa");
            Console.Write("Opção: ");

            // int.TryParse(Console.ReadLine(), out op); // Ocorre a entrada com validação
            // O retorno dessa função é um bool indicando se obteve sucesso (true) na conversão ou não (false)

            if (!int.TryParse(Console.ReadLine(), out op))
            {
                Console.WriteLine("Digite apenas números.");
            }
            
            switch (op)
            {
                case 1:
                    AdicionarAluno(Alunos);
                    break;
                case 2:
                    ListarAlunos(Alunos);
                    break;
                case 3:
                    foreach(Curso curso in Cursos)
                    {
                        Console.WriteLine($"========== CURSO ==========");
                        Console.WriteLine($"Nome do Curso: {curso.NomeCurso}");
                        Console.WriteLine($"Carga Horária: {curso.CargaHoraria}");
                        // curso.ListarCursos();
                    }
                    break;
                case 4:
                    AssociarAlunoCurso(Alunos, Cursos);
                    break;
                case 5:
                    ListarAlunoCurso(Alunos);
                    break;
                    // Aplicar uma lógica para associar alunos e cursos
                case 9:
                    Console.WriteLine("Encerrando o Programa.");
                    break;
                default:
                    Console.WriteLine("Opção inválida. Digite novamente.");
                    break;
            }
        } while (op != 9);

    }

    public static void AdicionarAluno(List<Aluno> Alunos)
    {
        Console.Write("\nDigite o Nome*: ");
        string Nome = Console.ReadLine();

        Console.Write("Digite o Email (opcional): ");
        string Email = Console.ReadLine();

        Console.Write("Digite a Data de Nascimento*: ");
        // string DataNascimento = Console.ReadLine(); Sem validação (Programa pode quebrar)

        DateTime DataNascimento;
        
        while(!DateTime.TryParseExact(Console.ReadLine(),"dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DataNascimento)){
            Console.WriteLine("Data inválida (Formato: dd/mm/aaaa).");
            Console.Write("Digite a Data de Nascimento*: ");
        }

        /*Sintaxe do TryParseExact(
         * texto,
         * formato,
         * cultura,
         * estilo,
         * out resultado)
         */

        Console.Write("Digite o Número de Telefone*: ");
        string NumeroTelefone = Console.ReadLine();

        Console.Write("Digite o Número de Matrícula*: ");
        string NumeroMatricula = Console.ReadLine();

        DateTime DataCadastro = DateTime.Now;

        Aluno a = new Aluno(Nome, Email, DataCadastro, DataNascimento, NumeroTelefone, NumeroMatricula);
        Alunos.Add(a);

        Console.Write("Deseja cadastrar endereço? (S/N): ");

        char Opcao;
        while(!char.TryParse(Console.ReadLine(), out Opcao) || (char.ToUpper(Opcao) != 'S' && char.ToUpper(Opcao) != 'N')){
            Console.WriteLine("Escreva um caractere válido");
            Console.Write("Deseja cadastrar endereço? (S/N):");
        }

        if (char.ToUpper(Opcao) == 'S')
        {
            AdicionarEndereco(a);
            Console.WriteLine("\nAluno cadastrado com endereço.\n");
        } else
        {
            Console.WriteLine("\nAluno cadastrado sem endereço.\n");
        }
    }

    public static void ListarAlunos(List<Aluno> Alunos)
    {
        if (Alunos.Count == 0)
        {
            Console.WriteLine("\nNenhum aluno cadastrado no sistema.\n");
            return;
        }

        Console.WriteLine("\n1. Listagem Completa (LC)");
        Console.WriteLine("2. Listagem Abreviada (LA)");
        Console.Write("Opção: ");

        string Opcao = Console.ReadLine();

        int quantidadeAlunos = Alunos.Count;

        if (string.Equals(Opcao, "LC", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"\nQuantidade de alunos cadastrados: {quantidadeAlunos}");
            int count = 1;
            foreach (Aluno aluno in Alunos)
            {
                Console.WriteLine($"=============== ALUNO {count} ===============");
                aluno.ListarCompleto();
                Console.WriteLine();
                count++;
            }
        }
        else if (string.Equals(Opcao, "LA", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"\nQuantidade de alunos cadastrados: {quantidadeAlunos}");
            int count = 1;
            foreach(Aluno aluno in Alunos)
            {
                Console.WriteLine($"=============== ALUNO {count} ===============");
                aluno.ListarAbreviado();
                Console.WriteLine();
                count++;
            }
        }
        else
        {
            Console.WriteLine("Opção Inválida. Voltando.");
        }
    }

    public static void AdicionarEndereco(Aluno a)
    {
        Console.Write("Digite o Logradouro*: ");
        string Logradouro = Console.ReadLine();

        Console.Write("Digite o Número (opcional): ");
        string Numero = Console.ReadLine();

        Console.Write("Digite o Complemento (opcional): ");
        string Complemento = Console.ReadLine();

        Console.Write("Digite o Bairro*: ");
        string Bairro = Console.ReadLine();

        Console.Write("Digite a Cidade*: ");
        string Cidade = Console.ReadLine();

        Console.Write("Digite o Estado*: ");
        string Estado = Console.ReadLine();

        Console.Write("Digite o CEP*: ");
        string CEP = Console.ReadLine();

        a.AdicionarEndereco(new Endereco(Logradouro, Numero, Complemento, Bairro, Cidade, Estado, CEP));

    }

    public static void AssociarAlunoCurso(List<Aluno> Alunos, List<Curso> Cursos)
    {
        if (Alunos.Count == 0) {
            Console.WriteLine("Nenhum aluno cadastrado no sistema.");
            return;
        }

        int indice = 0;
        foreach (Aluno a in Alunos)
        {
            Console.WriteLine($"Índice[{indice}] | Nome: {a.Nome} | Matrícula: {a.NumMatricula}");
            indice++;
        }

        int quantidadeAlunos = Alunos.Count;

        Console.Write("Digite o índice que deseja acessar: ");

        int opcaoIndice;

        while (true) {
            int.TryParse(Console.ReadLine(), out opcaoIndice);

            if (opcaoIndice >= 0 && opcaoIndice < quantidadeAlunos)
            {
                break;
            }
            else
            {
                Console.WriteLine("Índice inválido. ");
                Console.Write("Digite o índice que deseja acessar: ");
            }
        }

        if (Alunos[opcaoIndice].LimiteCursos())
        {
            Console.WriteLine("Aluno já atingiu o limite de cursos.");
            Alunos[opcaoIndice].ListarCursos();
            return;
        }

        Console.WriteLine("Qual curso deseja adicionar?\n1. Curso de C# (20h)\n2. Curso de Angular (50h)\n3. Curso de Banco de Dados (25h)\n" +
            "4. Curso de Git (15h)\n5. Curso de HTML/CSS/JS (50h)");

        Console.Write("Opção: ");
        int op;
        int.TryParse(Console.ReadLine(), out op);

        switch (op)
        {
            case 1: // Curso de C#
                Alunos[opcaoIndice].AdicionarCurso(Cursos[0]);
                break;
            case 2: // Curso de Angular
                Alunos[opcaoIndice].AdicionarCurso(Cursos[1]);
                break;
            case 3: // Curso de BD
                Alunos[opcaoIndice].AdicionarCurso(Cursos[2]);
                break;
            case 4: // Curso de Git
                Alunos[opcaoIndice].AdicionarCurso(Cursos[3]);
                break;
            case 5: // Curso de HTML/CSS/JS
                Alunos[opcaoIndice].AdicionarCurso(Cursos[4]);
                break;
            default:
                Console.WriteLine("Opção Inválida.");
                break;
        }

    }

    public static void ListarAlunoCurso(List<Aluno> Alunos)
    {
        foreach (Aluno a in Alunos)
        {
            Console.WriteLine($"\nNome: {a.Nome}");
            a.ListarCursosAbreviado();
            Console.WriteLine();
        }
    }
}