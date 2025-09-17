using System;
using SistemaNomina.Interfaz;

namespace SistemaNomina
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                var menu = new MenuPrincipal();
                menu.Ejecutar();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
            }
        }
    }
}