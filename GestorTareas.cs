using System;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;

public class GestorTareas
{
    private List<Tarea> tareas = new List<Tarea>();

    public void Agregar(Tarea tarea) => tareas.Add(tarea);

    public void Completar(int id)
    {
        var tarea = tareas.FirstOrDefault(t => t.Id == id);
        if (tarea != null) tarea.Completar();
    }

    public List<Tarea> ListarPorCategoria(string categoria) =>
        tareas.Where(t => t.Categoria == categoria).ToList();

    public List<Tarea> ListarPorPrioridad(Prioridad prioridad) =>
        tareas.Where(t => t.Prioridad == prioridad).ToList();

    public List<TareaConVencimiento> ObtenerVencidas()
{
    return tareas.OfType<TareaConVencimiento>()
                 .Where(t => t.FechaVencimiento < DateTime.Now)
                 .ToList();
}


    public void Eliminar(int id) =>
        tareas.RemoveAll(t => t.Id == id);

    public void GuardarEnJSON(string archivo)
    {
        string json = JsonSerializer.Serialize(tareas);
        File.WriteAllText(archivo, json);
    }

    public void CargarDeJSON(string archivo)
    {
        try
        {
            if (File.Exists(archivo))
            {
                string json = File.ReadAllText(archivo);
                tareas = JsonSerializer.Deserialize<List<Tarea>>(json) ?? new List<Tarea>();
            }
        }
        catch
        {
            tareas = new List<Tarea>();
        }
    }

    public void MostrarTodas()
    {
        foreach (var tarea in tareas)
            tarea.MostrarInfo();
    }
}
