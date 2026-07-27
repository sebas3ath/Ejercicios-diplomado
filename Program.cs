using System;

class Program
{
    static void Main()
    {
        GestorTareas gestor = new GestorTareas();
        gestor.CargarDeJSON("tareas.json");

        int opcion;
        do
        {
            Console.WriteLine("=== GESTOR DE TAREAS ===");
            Console.WriteLine("1. Agregar tarea");
            Console.WriteLine("2. Listar todas");
            Console.WriteLine("3. Listar por categoría");
            Console.WriteLine("4. Listar por prioridad");
            Console.WriteLine("5. Marcar como completada");
            Console.WriteLine("6. Mostrar tareas vencidas");
            Console.WriteLine("7. Eliminar tarea");
            Console.WriteLine("8. Exportar a JSON");
            Console.WriteLine("9. Salir");
            Console.Write("Selecciona una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = 0;

            switch (opcion)
            {
                case 1:
                    Console.Write("Título: ");
                    string titulo = Console.ReadLine();
                    Console.Write("Descripción: ");
                    string desc = Console.ReadLine();
                    Console.Write("Categoría: ");
                    string cat = Console.ReadLine();
                    Console.Write("Prioridad (0=Baja,1=Media,2=Alta,3=Critica): ");
                    Prioridad pr = (Prioridad)int.Parse(Console.ReadLine());

                    Console.Write("¿Tiene vencimiento? (s/n): ");
                    string resp = Console.ReadLine();
                    if (resp.ToLower() == "s")
                    {
                        Console.Write("Fecha vencimiento (yyyy-mm-dd): ");
                        DateTime fv = DateTime.Parse(Console.ReadLine());
                        gestor.Agregar(new TareaConVencimiento(titulo, desc, pr, cat, fv));
                    }
                    else
                    {
                        gestor.Agregar(new Tarea(titulo, desc, pr, cat));
                    }
                    break;

                case 2:
                    gestor.MostrarTodas();
                    break;

                case 3:
                    Console.Write("Categoría: ");
                    string c = Console.ReadLine();
                    foreach (var t in gestor.ListarPorCategoria(c)) t.MostrarInfo();
                    break;

                case 4:
                    Console.Write("Prioridad (0=Baja,1=Media,2=Alta,3=Critica): ");
                    Prioridad p = (Prioridad)int.Parse(Console.ReadLine());
                    foreach (var t in gestor.ListarPorPrioridad(p)) t.MostrarInfo();
                    break;

                case 5:
                    Console.Write("ID de tarea: ");
                    int idC = int.Parse(Console.ReadLine());
                    gestor.Completar(idC);
                    break;

                case 6:
                    foreach (var t in gestor.ObtenerVencidas()) t.MostrarInfo();
                    break;

                case 7:
                    Console.Write("ID de tarea: ");
                    int idE = int.Parse(Console.ReadLine());
                    gestor.Eliminar(idE);
                    break;

                case 8:
                    gestor.GuardarEnJSON("tareas.json");
                    Console.WriteLine("Datos exportados.");
                    break;

                case 9:
                    gestor.GuardarEnJSON("tareas.json");
                    Console.WriteLine("Saliendo...");
                    break;
            }

        } while (opcion != 9);
    }
}
