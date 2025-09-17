using System;
using SistemaNomina.Modelos;

namespace SistemaNomina.Modelos
{
    public class EmpleadoAsalariadoPorComision : Empleado
    {
        public decimal VentasBrutas { get; set; }
        public decimal TarifaComision { get; set; }
        public decimal SalarioBase { get; set; }

        public EmpleadoAsalariadoPorComision(string primerNombre, string apellidoPaterno, string numeroSeguroSocial, 
                                           decimal ventasBrutas, decimal tarifaComision, decimal salarioBase)
            : base(primerNombre, apellidoPaterno, numeroSeguroSocial)
        {
            VentasBrutas = ventasBrutas;
            TarifaComision = tarifaComision;
            SalarioBase = salarioBase;
        }

        public override decimal CalcularPagoSemanal()
        {
            return SalarioBase + (VentasBrutas * TarifaComision);
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== EMPLEADO ASALARIADO POR COMISIÓN ===");
            base.MostrarInformacion();
            Console.WriteLine($"Salario Base: ${SalarioBase:F2}");
            Console.WriteLine($"Ventas Brutas: ${VentasBrutas:F2}");
            Console.WriteLine($"Tarifa Comisión: {TarifaComision:P2}");
            Console.WriteLine($"Pago Semanal: ${CalcularPagoSemanal():F2}");
        }
    }
}