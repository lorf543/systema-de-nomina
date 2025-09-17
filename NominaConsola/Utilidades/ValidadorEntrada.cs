using System;

namespace SistemaNomina.Utilidades
{
    public static class ValidadorEntrada
    {
        public static decimal LeerDecimal(string mensaje = "Ingrese un valor numérico: ")
        {
            Console.Write(mensaje);
            decimal valor;
            while (!decimal.TryParse(Console.ReadLine(), out valor) || valor < 0)
            {
                Console.Write("Por favor, ingrese un valor numérico válido (mayor o igual a 0): ");
            }
            return valor;
        }

        public static string LeerCadenaNoVacia(string mensaje)
        {
            Console.Write(mensaje);
            string entrada;
            do
            {
                entrada = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(entrada))
                {
                    Console.Write("Este campo es obligatorio. Intente nuevamente: ");
                }
            } while (string.IsNullOrEmpty(entrada));
            
            return entrada;
        }

        public static int LeerEntero(string mensaje, int min = 1, int max = int.MaxValue)
        {
            Console.Write(mensaje);
            int valor;
            while (!int.TryParse(Console.ReadLine(), out valor) || valor < min || valor > max)
            {
                Console.Write($"Por favor, ingrese un número entero válido entre {min} y {max}: ");
            }
            return valor;
        }
    }
}