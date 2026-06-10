
using System;

class ConversorUnidades
{
    static void Main()
    {
        int opcion;
        double valor, resultado;

        // Bucle principal que se repite hasta que el usuario elija Salir
        do
        {
            // Mostrar menú
            Console.WriteLine("");
            Console.WriteLine("=== CONVERSOR DE UNIDADES ===");
            Console.WriteLine("1. Kilómetros a millas");
            Console.WriteLine("2. Celsius a Fahrenheit");
            Console.WriteLine("3. Kilogramos a libras");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            // Validar que la opción sea un número
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("ERROR: Debe ingresar un número válido.");
                continue;
            }

            // Procesar la opción seleccionada
            switch (opcion)
            {
                case 1: // Kilómetros a millas
                    Console.Write("Ingrese la cantidad de kilómetros: ");
                    valor = double.Parse(Console.ReadLine());
                    resultado = valor * 0.621371;
                    Console.WriteLine(valor + " km = " + Math.Round(resultado, 2) + " millas");
                    break;

                case 2: // Celsius a Fahrenheit
                    Console.Write("Ingrese la temperatura en Celsius: ");
                    valor = double.Parse(Console.ReadLine());
                    resultado = (valor * 9 / 5) + 32;
                    Console.WriteLine(valor + "°C = " + Math.Round(resultado, 2) + "°F");
                    break;

                case 3: // Kilogramos a libras
                    Console.Write("Ingrese el peso en kilogramos: ");
                    valor = double.Parse(Console.ReadLine());
                    resultado = valor * 2.20462;
                    Console.WriteLine(valor + " kg = " + Math.Round(resultado, 2) + " libras");
                    break;

                case 4: // Salir
                    Console.WriteLine("¡Gracias por usar el conversor!");
                    break;

                default:
                    Console.WriteLine("ERROR: Opción inválida. Intente nuevamente.");
                    break;
            }
        } while (opcion != 4); // El bucle se repite hasta que opcion sea 4
    }
}