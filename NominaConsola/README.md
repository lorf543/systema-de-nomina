# Sistema de Nómina

Un sistema de gestión de nómina desarrollado en C# para el manejo de diferentes tipos de empleados y cálculo automático de pagos semanales.

## Características

- Gestión de 4 tipos de empleados
- Cálculo automático de pagos semanales
- Validación robusta de datos
- Interfaz de consola intuitiva
- Arquitectura modular y escalable

##  Tipos de Empleados

### 1. Empleado Asalariado
- **Datos**: Primer nombre, apellido paterno, NSS, salario semanal
- **Cálculo**: Pago = salario semanal

### 2. Empleado por Horas
- **Datos**: Apellido paterno, NSS, sueldo por hora, horas trabajadas
- **Cálculo**: 
  - ≤ 40 horas: pago normal
  - > 40 horas: pago normal + 50% extra por horas adicionales

### 3. Empleado por Comisión
- **Datos**: Primer nombre, apellido paterno, NSS, ventas brutas, tarifa comisión
- **Cálculo**: Pago = ventas brutas × tarifa comisión

### 4. Empleado Asalariado + Comisión
- **Datos**: Primer nombre, apellido paterno, NSS, ventas brutas, tarifa comisión, salario base
- **Cálculo**: Pago = salario base + (ventas brutas × tarifa comisión)

##  Instalación y Uso

### Requisitos
- .NET Core 3.1 o superior
- Visual Studio / Visual Studio Code (opcional)

### Compilar y Ejecutar

#### Opción 1: Línea de comandos
```bash
# Crear nuevo proyecto
dotnet new console -n SistemaNomina
cd SistemaNomina

# Copiar el código al archivo Program.cs

# Compilar y ejecutar
dotnet run
```

#### Opción 2: Visual Studio
1. Crear nuevo proyecto de consola en C#
2. Copiar el código completo
3. Compilar con `Ctrl + F5`

## Uso del Sistema

1. **Ejecutar la aplicación**
2. **Seleccionar tipo de empleado** del menú (1-4)
3. **Ingresar los datos** solicitados
4. **Ver el cálculo automático** del pago
5. **Consultar todos los empleados** (opción 5)
6. **Salir** (opción 6)

### Ejemplo de Uso
```
╔══════════════════════════════════╗
║        SISTEMA DE NÓMINA         ║
╠══════════════════════════════════╣
║ 1. Empleado Asalariado           ║
║ 2. Empleado por Horas            ║
║ 3. Empleado por Comisión         ║
║ 4. Empleado Asalariado+Comisión  ║
║ 5. Mostrar Todos los Empleados   ║
║ 6. Salir                         ║
╚══════════════════════════════════╝
```

## Funcionalidades Principales

- **Validación de Entrada**: Verifica tipos de datos y campos obligatorios
- **Cálculo Automático**: Aplica las reglas de negocio según el tipo de empleado
- **Gestión de Empleados**: Almacena y gestiona múltiples empleados
- **Reportes**: Muestra resumen con total de empleados y pagos
- **Búsqueda**: Localiza empleados por número de seguro social

## Extensibilidad

El sistema está diseñado para ser fácilmente extensible:

- **Agregar nuevos tipos de empleados**: Heredar de la clase `Empleado`
- **Nuevas funcionalidades**: Agregar métodos al `GestorEmpleados`
- **Diferentes interfaces**: Reemplazar el módulo de `Interfaz`
- **Persistencia de datos**: Integrar base de datos o archivos

