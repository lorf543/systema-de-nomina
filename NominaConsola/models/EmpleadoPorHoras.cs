using System;
using SistemaNomina.Modelos;

namespace SistemaNomina.Modelos
{
    public class EmpleadoPorHoras : Empleado
    {
        public decimal SueldoPorHora { get; set; }
        public decimal HorasTrabajadas { get; set; }

        public EmpleadoPorHoras(string apellidoPaterno, string numeroSeguroSocial, decimal sueldoPorHora, decimal horasTrabajadas)
            : base("", apellidoPaterno, numeroSeguroSocial)
        {
            SueldoPorHora = sueldoPorHora;
            HorasTrabajadas = horasTrabajadas;
        }

        public override decimal CalcularPagoSemanal()
        {
            if (HorasTrabajadas <= 40)
            {
                return SueldoPorHora * HorasTrabajadas;
            }
            else
            {
                decimal pagoRegular = SueldoPorHora * 40;
                decimal pagoExtraordinario = SueldoPorHora * 1.5m * (HorasTrabajadas - 40);
                return pagoRegular + pagoExtraordinario;
            }
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== EMPLEADO POR HORAS ===");
            Console.WriteLine($"Apellido Paterno: {ApellidoPaterno}");
            Console.WriteLine($"NSS: {NumeroSeguroSocial}");
            Console.WriteLine($"Sueldo por Hora: ${SueldoPorHora:F2}");
            Console.WriteLine($"Horas Trabajadas: {HorasTrabajadas}");
            Console.WriteLine($"Pago Semanal: ${CalcularPagoSemanal():F2}");
        }
    }
}