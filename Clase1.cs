using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca1A
{
    public class Clase1
    {
        public static double VentaP()
        {
            string nombre, apellido;
            int contador = 0;
            string numero = "";
            Console.Write("Ingrese sus nombres: ");
            nombre = Console.ReadLine();
            Console.Write("Ingrese Apellido: ");
            apellido = Console.ReadLine();
            Console.WriteLine("Ingrese DNI");
            Console.WriteLine("Ingrese un número de 8 dígitos (uno por uno):");

            while (contador < 8)
            {
                Console.Write($"Digite el dígito {contador + 1}: ");
                char digito = Console.ReadKey().KeyChar;
                Console.WriteLine();
                if (digito >= '0' && digito <= '9')
                {
                    numero += digito;
                    contador++;
                }
                else
                {
                    Console.WriteLine(" Debe ingresar solo dígitos (0-9).");
                }
            }

            Console.WriteLine($" El número ingresado es: {numero}");
            int asiento = 0;
            double costo = 0;

            while (asiento < 1 || asiento > 30)
            {
                Console.Write("Ingrese número de asiento (1 - 30): ");
                asiento = int.Parse(Console.ReadLine());

                if (asiento < 1 || asiento > 30)
                {
                    Console.WriteLine(" Asiento no válido. Debe estar entre 1 y 30.");
                }
            }

            
            if (asiento >= 1 && asiento <= 10)
            {
                costo = 75.00;
                Console.WriteLine($"Asiento VIP - Costo: S/ {costo}");
            }
            else if (asiento >= 11 && asiento <= 20)
            {
                costo = 50.00;
                Console.WriteLine($"Asiento EJECUTIVO - Costo: S/ {costo}");
            }
            else
            {
                costo = 35.50;
                Console.WriteLine($"Asiento ECONÓMICO - Costo: S/ {costo}");
            }
            Console.WriteLine($"Nombre: {nombre} Apellidos: {apellido}");
            Console.WriteLine("DNI: " + numero);
            Console.WriteLine(" Compra realizada con éxito.");
            return costo;
        }
    }
}
