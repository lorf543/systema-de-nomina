using System;
using SistemaNomina.Servicios;
using SistemaNomina.Modelos;
using SistemaNomina.Utilidades;

namespace SistemaNomina.Interfaz
{
    public class MenuPrincipal
    {
        private GestorEmpleados gestorEmpleados;

        public MenuPrincipal()
        {
            gestorEmpleados = new GestorEmpleados();
        }

        public void Ejecutar()
        {
            bool continuar = true;
            
            while (continuar)
            {
                MostrarMenu();
                int opcion = ValidadorEntrada.LeerEntero("Seleccione una opción: ", 1, 6);
                
                switch (opcion)
                {
                    case 1:
                        CapturarEmpleadoAsalariado();
                        break;
                    case 2:
                        CapturarEmpleadoPorHoras();
                        break;
                    case 3:
                        CapturarEmpleadoPorComision();
                        break;
                    case 4:
                        CapturarEmpleadoAsalariadoPorComision();
                        break;
                    case 5:
                        MostrarTodosLosEmpleados();
                        break;
                    case 6:
                        continuar = false;
                        break;
                }
                
                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
            
            Console.WriteLine("¡Gracias por usar el Sistema de Nómina!");
        }

        private void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║        SISTEMA DE NÓMINA         ║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine("║ 1. Empleado Asalariado           ║");
            Console.WriteLine("║ 2. Empleado por Horas            ║");
            Console.WriteLine("║ 3. Empleado por Comisión         ║");
            Console.WriteLine("║ 4. Empleado Asalariado+Comisión  ║");
            Console.WriteLine("║ 5. Mostrar Todos los Empleados   ║");
            Console.WriteLine("║ 6. Salir                         ║");
            Console.WriteLine("╚══════════════════════════════════╝");
        }

        private void CapturarEmpleadoAsalariado()
        {
            Console.Clear();
            Console.WriteLine("=== CAPTURA EMPLEADO ASALARIADO ===");
            
            string primerNombre = ValidadorEntrada.LeerCadenaNoVacia("Primer Nombre: ");
            string apellidoPaterno = ValidadorEntrada.LeerCadenaNoVacia("Apellido Paterno: ");
            string nss = ValidadorEntrada.LeerCadenaNoVacia("Número de Seguro Social: ");
            decimal salarioSemanal = ValidadorEntrada.LeerDecimal("Salario Semanal: $");
            
            var empleado = new EmpleadoAsalariado(primerNombre, apellidoPaterno, nss, salarioSemanal);
            gestorEmpleados.AgregarEmpleado(empleado);
            
            Console.WriteLine("\n✓ Empleado agregado exitosamente!");
            empleado.MostrarInformacion();
        }

        private void CapturarEmpleadoPorHoras()
        {
            Console.Clear();
            Console.WriteLine("=== CAPTURA EMPLEADO POR HORAS ===");
            
            string apellidoPaterno = ValidadorEntrada.LeerCadenaNoVacia("Apellido Paterno: ");
            string nss = ValidadorEntrada.LeerCadenaNoVacia("Número de Seguro Social: ");
            decimal sueldoPorHora = ValidadorEntrada.LeerDecimal("Sueldo por Hora: $");
            decimal horasTrabajadas = ValidadorEntrada.LeerDecimal("Horas Trabajadas: ");
            
            var empleado = new EmpleadoPorHoras(apellidoPaterno, nss, sueldoPorHora, horasTrabajadas);
            gestorEmpleados.AgregarEmpleado(empleado);
            
            Console.WriteLine("\n✓ Empleado agregado exitosamente!");
            empleado.MostrarInformacion();
        }

        private void CapturarEmpleadoPorComision()
        {
            Console.Clear();
            Console.WriteLine("=== CAPTURA EMPLEADO POR COMISIÓN ===");
            
            string primerNombre = ValidadorEntrada.LeerCadenaNoVacia("Primer Nombre: ");
            string apellidoPaterno = ValidadorEntrada.LeerCadenaNoVacia("Apellido Paterno: ");
            string nss = ValidadorEntrada.LeerCadenaNoVacia("Número de Seguro Social: ");
            decimal ventasBrutas = ValidadorEntrada.LeerDecimal("Ventas Brutas: $");
            decimal tarifaComision = ValidadorEntrada.LeerDecimal("Tarifa de Comisión (decimal, ej: 0.10 para 10%): ");
            
            var empleado = new EmpleadoPorComision(primerNombre, apellidoPaterno, nss, ventasBrutas, tarifaComision);
            gestorEmpleados.AgregarEmpleado(empleado);
            
            Console.WriteLine("\n✓ Empleado agregado exitosamente!");
            empleado.MostrarInformacion();
        }

        private void CapturarEmpleadoAsalariadoPorComision()
        {
            Console.Clear();
            Console.WriteLine("=== CAPTURA EMPLEADO ASALARIADO POR COMISIÓN ===");
            
            string primerNombre = ValidadorEntrada.LeerCadenaNoVacia("Primer Nombre: ");
            string apellidoPaterno = ValidadorEntrada.LeerCadenaNoVacia("Apellido Paterno: ");
            string nss = ValidadorEntrada.LeerCadenaNoVacia("Número de Seguro Social: ");
            decimal ventasBrutas = ValidadorEntrada.LeerDecimal("Ventas Brutas: $");
            decimal tarifaComision = ValidadorEntrada.LeerDecimal("Tarifa de Comisión (decimal, ej: 0.10 para 10%): ");
            decimal salarioBase = ValidadorEntrada.LeerDecimal("Salario Base: $");
            
            var empleado = new EmpleadoAsalariadoPorComision(primerNombre, apellidoPaterno, nss, ventasBrutas, tarifaComision, salarioBase);
            gestorEmpleados.AgregarEmpleado(empleado);
            
            Console.WriteLine("\n✓ Empleado agregado exitosamente!");
            empleado.MostrarInformacion();
        }

        private void MostrarTodosLosEmpleados()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE EMPLEADOS ===");
            
            var empleados = gestorEmpleados.ObtenerTodosLosEmpleados();
            
            if (empleados.Count == 0)
            {
                Console.WriteLine("No hay empleados registrados.");
                return;
            }
            
            for (int i = 0; i < empleados.Count; i++)
            {
                Console.WriteLine($"\nEmpleado #{i + 1}:");
                empleados[i].MostrarInformacion();
                Console.WriteLine(new string('-', 40));
            }
            
            Console.WriteLine($"\n📊 RESUMEN:");
            Console.WriteLine($"   Total de empleados: {gestorEmpleados.ObtenerCantidadEmpleados()}");
            Console.WriteLine($"   Total pagos semanales: ${gestorEmpleados.CalcularTotalPagos():F2}");
        }
    }
}