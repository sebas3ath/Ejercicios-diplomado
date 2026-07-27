using System;

public class Tarea : IExportable
{
    private static int contador = 1;

    public int Id { get; private set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public Prioridad Prioridad { get; set; }
    public string Categoria { get; set; }
    public bool Completada { get; private set; }
    public DateTime FechaCreacion { get; private set; }

    public Tarea(string titulo, string descripcion, Prioridad prioridad, string categoria)
    {
        Id = contador++;
        Titulo = titulo;
        Descripcion = descripcion;
        Prioridad = prioridad;
        Categoria = categoria;
        Completada = false;
        FechaCreacion = DateTime.Now;
    }

    public virtual void MostrarInfo()
    {
        Console.WriteLine($"[{Id}] {Titulo} - {Prioridad} - {(Completada ? "✔" : "✘")}");
    }

    public void Completar()
    {
        Completada = true;
    }

    public string Exportar()
    {
        return $"{Id}|{Titulo}|{Prioridad}|{Completada}";
    }
}
