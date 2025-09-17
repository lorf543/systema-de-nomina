using System;
using SistemaNomina.Modelos;

namespace SistemaNomina.Modelos
{
    public class EmpleadoAsalariado : Empleado
    {
        public decimal SalarioSemanal { get; set; }

        public EmpleadoAsalariado(string primerNombre, string apellidoPaterno, string numeroSeguroSocial, decimal salarioSemanal)
            : base(primerNombre, apellidoPaterno, numeroSeguroSocial)
        {
            SalarioSemanal = salarioSemanal;
        }

        public override decimal CalcularPagoSemanal()
        {
            return SalarioSemanal;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== EMPLEADO ASALARIADO ===");
            base.MostrarInformacion();
            Console.WriteLine($"Salario Semanal: ${SalarioSemanal:F2}");
            Console.WriteLine($"Pago Semanal: ${CalcularPagoSemanal():F2}");
        }
    }
}