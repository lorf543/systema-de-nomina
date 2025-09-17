using System;
using SistemaNomina.Modelos;

namespace SistemaNomina.Modelos
{
    public class EmpleadoPorComision : Empleado
    {
        public decimal VentasBrutas { get; set; }
        public decimal TarifaComision { get; set; }

        public EmpleadoPorComision(string primerNombre, string apellidoPaterno, string numeroSeguroSocial, decimal ventasBrutas, decimal tarifaComision)
            : base(primerNombre, apellidoPaterno, numeroSeguroSocial)
        {
            VentasBrutas = ventasBrutas;
            TarifaComision = tarifaComision;
        }

        public override decimal CalcularPagoSemanal()
        {
            return VentasBrutas * TarifaComision;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== EMPLEADO POR COMISIÓN ===");
            base.MostrarInformacion();
            Console.WriteLine($"Ventas Brutas: ${VentasBrutas:F2}");
            Console.WriteLine($"Tarifa Comisión: {TarifaComision:P2}");
            Console.WriteLine($"Pago Semanal: ${CalcularPagoSemanal():F2}");
        }
    }
}