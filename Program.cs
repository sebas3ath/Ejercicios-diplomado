using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static int totalValidas = 0;
    static int totalInvalidas = 0;
    static Dictionary<string, int> marcas = new Dictionary<string, int>();

    static void Main()
    {
        int opcion;
        do
        {
            Console.WriteLine("=== VALIDADOR DE TARJETAS ===");
            Console.WriteLine("1. Validar una tarjeta");
            Console.WriteLine("2. Validar desde archivo");
            Console.WriteLine("3. Generar número válido (Visa)");
            Console.WriteLine("4. Estadísticas");
            Console.WriteLine("5. Salir");
            Console.Write("Selecciona una opción: ");

            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out opcion))
            {
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa el número de tarjeta: ");
                        string numero = Console.ReadLine();
                        bool valida = ValidarTarjeta(numero);
                        string marca = IdentificarMarca(numero);
                        Console.WriteLine($"Número: {numero}");
                        Console.WriteLine($"Marca: {marca}");
                        Console.WriteLine($"Estado: {(valida ? "VÁLIDA" : "INVÁLIDA")}");
                        ActualizarEstadisticas(valida, marca);
                        break;

                    case 2:
                        Console.Write("Ruta del archivo: ");
                        string ruta = Console.ReadLine();
                        ValidarDesdeArchivo(ruta);
                        break;

                    case 3:
                        string generado = GenerarNumeroValidoVisa();
                        Console.WriteLine($"Número generado: {generado}");
                        Console.WriteLine($"Marca: {IdentificarMarca(generado)}");
                        Console.WriteLine($"Estado: {(ValidarTarjeta(generado) ? "VÁLIDA" : "INVÁLIDA")}");
                        break;

                    case 4:
                        MostrarEstadisticas();
                        break;

                    case 5:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida, ingresa un número.");
            }

        } while (opcion != 5);
    }

    static bool ValidarTarjeta(string numero)
    {
        int suma = 0;
        bool alternar = false;

        for (int i = numero.Length - 1; i >= 0; i--)
        {
            int digito = (int)char.GetNumericValue(numero[i]);

            if (alternar)
            {
                digito *= 2;
                if (digito > 9)
                    digito -= 9;
            }

            suma += digito;
            alternar = !alternar;
        }

        return (suma % 10 == 0);
    }

    static string IdentificarMarca(string numero)
    {
        if (numero.StartsWith("4") && (numero.Length == 13 || numero.Length == 16))
            return "Visa";

        if ((numero.StartsWith("34") || numero.StartsWith("37")) && numero.Length == 15)
            return "American Express";

        if (numero.Length == 16)
        {
            int prefijo2 = int.Parse(numero.Substring(0, 2));
            if (prefijo2 >= 51 && prefijo2 <= 55)
                return "Mastercard";

            int prefijo4 = int.Parse(numero.Substring(0, 4));
            if (prefijo4 == 6011)
                return "Discover";

            int prefijo3 = int.Parse(numero.Substring(0, 3));
            if (prefijo3 >= 644 && prefijo3 <= 649)
                return "Discover";

            int prefijo2b = int.Parse(numero.Substring(0, 2));
            if (prefijo2b == 65)
                return "Discover";

            int prefijo6 = int.Parse(numero.Substring(0, 6));
            if (prefijo6 >= 622126 && prefijo6 <= 622925)
                return "Discover";
        }

        return "Desconocida";
    }

    static void ValidarDesdeArchivo(string ruta)
    {
        try
        {
            string[] lineas = File.ReadAllLines(ruta);
            foreach (string linea in lineas)
            {
                bool valida = ValidarTarjeta(linea);
                string marca = IdentificarMarca(linea);
                Console.WriteLine($"Número: {linea} | Marca: {marca} | Estado: {(valida ? "VÁLIDA" : "INVÁLIDA")}");
                ActualizarEstadisticas(valida, marca);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al leer archivo: " + ex.Message);
        }
    }

    static string GenerarNumeroValidoVisa()
    {
        Random rnd = new Random();
        string numeroBase = "4"; // prefijo Visa

        // Generar 15 dígitos más (total 16)
        for (int i = 0; i < 15; i++)
        {
            numeroBase += rnd.Next(0, 10).ToString();
        }

        // Calcular dígito de control con Luhn
        int suma = 0;
        bool alternar = false;

        for (int i = numeroBase.Length - 1; i >= 0; i--)
        {
            int digito = (int)char.GetNumericValue(numeroBase[i]);

            if (alternar)
            {
                digito *= 2;
                if (digito > 9)
                    digito -= 9;
            }

            suma += digito;
            alternar = !alternar;
        }

        int digitoControl = (10 - (suma % 10)) % 10;

        // Reemplazar el último dígito con el dígito de control
        string numeroFinal = numeroBase.Substring(0, numeroBase.Length - 1) + digitoControl.ToString();

        return numeroFinal;
    }

    static void ActualizarEstadisticas(bool valida, string marca)
    {
        if (valida) totalValidas++;
        else totalInvalidas++;

        if (!marcas.ContainsKey(marca))
            marcas[marca] = 0;
        marcas[marca]++;
    }

    static void MostrarEstadisticas()
    {
        Console.WriteLine($"Total válidas: {totalValidas}");
        Console.WriteLine($"Total inválidas: {totalInvalidas}");
        Console.WriteLine("Por marca:");
        foreach (var kv in marcas)
        {
            Console.WriteLine($"{kv.Key}: {kv.Value}");
        }
    }
}
