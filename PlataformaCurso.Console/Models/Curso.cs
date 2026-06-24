namespace PlataformaCursos.Models;

public class Curso
{
    public string NomeCurso {  get; set; }
    public int CargaHoraria {  get; set; }

    public Curso(string nomeCurso, int cargaHoraria)
    {
        NomeCurso = nomeCurso;
        CargaHoraria = cargaHoraria;
    }

    /*public void ListarCursos()
    {
        Console.WriteLine($"Nome do Curso: {NomeCurso}");
        Console.WriteLine($"Carga Horária: {CargaHoraria}");
    }*/

}