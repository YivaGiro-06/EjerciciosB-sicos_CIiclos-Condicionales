using System;

class ControlTemperaturas
{
    static void Main(string[] args)
    {
        int dias, calurosos = 0, frios = 0, i = 1;
        double temp, total = 0, promedio;

        Console.Write("¿Cuántos días quieres registrar? ");
        while (!int.TryParse(Console.ReadLine(), out dias) || dias <= 0)
        {
            Console.Write("Pero ingresa un número entero mayor a 0: ");
        }

        while (i <= dias)
        {
            Console.WriteLine($"\nDía {i}:");
            Console.Write("¿Cuánto marcó el termómetro hoy? (-10 a 50 grados): ");

            while (!double.TryParse(Console.ReadLine(), out temp) || temp < -10 || temp > 50)
            {
                Console.Write("Ese valor no es válido. Intenta con algo entre -10 y 50: ");
            }

            total += temp;

            if (temp > 30)
                calurosos++;
            else if (temp < 15)
                frios++;

            i++;
        }

        promedio = total / dias;

        Console.WriteLine("\n======== RESULTADOS ========");
        Console.WriteLine($" Días registrados:      {dias}");
        Console.WriteLine($" Días calurosos (>30°): {calurosos}");
        Console.WriteLine($" Días fríos (<15°):     {frios}");
        Console.WriteLine($" Promedio:              {promedio:F2}°");
        Console.WriteLine("============================");

        Console.ReadKey();
    }
}