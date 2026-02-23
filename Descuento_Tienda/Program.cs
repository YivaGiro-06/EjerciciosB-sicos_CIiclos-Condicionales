using System;
class Program
{
    static void Main()
    {
        bool continuar = true;

        while (continuar)
        {
            double totalCompra = 0;
            int numProductos;
            int contador = 1;

            Console.WriteLine("¡Bienvenido a la ValeTienda!");
            Console.Write("¿Cuántos productos vas a comprar? ");

            if (!int.TryParse(Console.ReadLine(), out numProductos))
            {
                Console.WriteLine("Eso no es un número. Intenta de nuevo.");
                continue;
            }

            if (numProductos <= 0)
            {
                Console.WriteLine("No puedes comprar menos de 1 producto. Intenta de nuevo.");
                continue;
            }

            while (contador <= numProductos)
            {
                double precio;
                bool precioValido = false;

                while (!precioValido)
                {
                    Console.Write($"Precio del producto {contador}: $");
                    string input = Console.ReadLine();

                    if (!double.TryParse(input, out precio))
                    {
                        Console.WriteLine("Eso no es un precio válido. Intenta de nuevo.");
                        continue;
                    }

                    if (precio < 0)
                    {
                        Console.WriteLine("Los precios negativos solo existen en tus sueños. Intenta de nuevo.");
                        continue;
                    }

                    precioValido = true;
                    totalCompra += precio;
                    Console.WriteLine("¡Producto agregado!");
                }

                contador++;
            }

            Console.WriteLine("\nHablemos de precios...");
            Console.WriteLine($"Total sin descuento: ${totalCompra:F2}");

            double descuento = 0;

            if (totalCompra >= 500)
            {
                descuento = totalCompra * 0.20;
                Console.WriteLine("¡Máquina! Te ganaste el 20% de descuento.");
            }
            else if (totalCompra >= 200)
            {
                descuento = totalCompra * 0.10;
                Console.WriteLine("No está mal... 10% de descuento para ti.");
            }
            else
            {
                Console.WriteLine("Uy... compraste muy poco. Sin descuento para ti.");
            }

            if (descuento > 0)
                Console.WriteLine($"Te ahorraste: ${descuento:F2}");

            double totalFinal = totalCompra - descuento;
            Console.WriteLine($"\nTOTAL A PAGAR: ${totalFinal:F2}");
            Console.WriteLine("¡Gracias por su compra!");

            Console.Write("\n¿Deseas hacer otra compra? (si/no): ");
            string respuesta = Console.ReadLine()?.Trim().ToLower();
            continuar = (respuesta == "si");
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}