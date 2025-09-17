using System;
using System.Collections.Generic;
using SistemaNomina.Modelos;

namespace SistemaNomina.Servicios
{
    public class GestorEmpleados
    {
        private List<Empleado> empleados;

        public GestorEmpleados()
        {
            empleados = new List<Empleado>();
        }

        public void AgregarEmpleado(Empleado empleado)
        {
            if (empleado == null)
                throw new ArgumentNullException(nameof(empleado), "El empleado no puede ser nulo");
            
            empleados.Add(empleado);
        }

        public List<Empleado> ObtenerTodosLosEmpleados()
        {
            return new List<Empleado>(empleados); // Retorna una copia para encapsulación
        }

        public int ObtenerCantidadEmpleados()
        {
            return empleados.Count;
        }

        public decimal CalcularTotalPagos()
        {
            decimal total = 0;
            foreach (var empleado in empleados)
            {
                total += empleado.CalcularPagoSemanal();
            }
            return total;
        }

        public Empleado BuscarPorNSS(string nss)
        {
            return empleados.Find(e => e.NumeroSeguroSocial == nss);
        }
    }
}