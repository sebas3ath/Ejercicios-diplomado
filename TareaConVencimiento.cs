using System;

public class TareaConVencimiento : Tarea
{
    public DateTime FechaVencimiento { get; set; }

    public int DiasRestantes
    {
        get { return (FechaVencimiento - DateTime.Now).Days; }
    }

    public TareaConVencimiento(string titulo, string descripcion, Prioridad prioridad, string categoria, DateTime fechaVencimiento)
        : base(titulo, descripcion, prioridad, categoria)
    {
        FechaVencimiento = fechaVencimiento;
    }

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Vence: {FechaVencimiento.ToString("dd-MM-yyyy")} - Días restantes: {DiasRestantes}");
    }

}
