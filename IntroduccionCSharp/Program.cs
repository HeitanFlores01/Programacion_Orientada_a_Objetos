/**
*namespace => agrupas clases que tienen un dominio relacionado
*class => define una plantilla de objetos
*Main => punto de entrada del  programa
*console.WriteLine => imprime texto en la consola
*/

// using IntroduccionCSharp.ClasesObjetos;
using IntroduccionCSharp.POO;
using IntroduccionCSharp.Variables;
using IntroduccionCSharp.EstructurasControl;
using System.Runtime.CompilerServices;
using System.Text.Json;
using IntroduccionCSharp.Constructores;
using IntroduccionCSharp.POO.Herencia;

namespace IntroduccionCSharp.Variables
{
    class Program  // ✅ pascal case ClientDetail - snake case client_detail - camel case clientDetail
    {
        static void Main(string[] args)
        {
           // Console.WriteLine("¡Hola Mundo!");
           // Eje01 eje01 = new Eje01();
           // Eje03 eje03 = new Eje03();
           // Eje04 eje04 = new Eje04();
           // Condicional condicional = new Condicional();
           // Ternario ternario = new Ternario();
           // CondicionalSwitch condicionalSwitch = new CondicionalSwitch();
           // CicloFor cicloFor = new CicloFor();

           //    Console.WriteLine("Ingrese el numero de tabla que desea ver:");
           //    int.TryParse(Console.ReadLine(), out int n1);

           //    Console.WriteLine("Ingrese el limite de numeros a visualizar:");
           //    int.TryParse(Console.ReadLine(), out int n2) ;
 
           //     CicloForTablas cicloForTablas = new CicloForTablas(n1, n2);

           //    CicloForEach cicloForEach = new CicloForEach();

           //   CicloWhile cicloWhile = new CicloWhile();

            // Console.WriteLine("Ingrese el numero de tabla que desea ver:");
            // int.TryParse(Console.ReadLine(), out int n1);

            // Console.WriteLine("Ingrese el limite de números a visualizar:");
            // int.TryParse(Console.ReadLine(), out int n2) ;


            // CicloWhileTabla cicloWhileTabla = new CicloWhileTabla(n1, n2);

            // Person persona1 = new Person("Juan", "Perez", 19);
            // Console.WriteLine(persona1.GetFullName());
            // Console.WriteLine($"Es adulto: {persona1.IsAdult()}");
            // Console.WriteLine($"{persona1.GetInfo()}");

            // Person persona2 = new Person("Maria", "Mejia", 23);
            // Person persona3 = new Person("Pedro", "Lopez", 15);

            // Product product1 = new Product("Semita", 15.5m, 100);
            // Product product2 = new Product("Cafe", 60);

            // BankAccount bankAccount1 = new BankAccount();
            // bankAccount1.AccountNumber = "1001";
            // bankAccount1.HolderName = "Juan";
            // bankAccount1.Balance = 1000.50m;

            // string json = JsonSerializer.Serialize(bankAccount1);

            // Console.WriteLine(json);

            // Calculadora calculadora = new Calculadora();

            // Console.WriteLine($"Suma 2 + 2 = {calculadora.Suma(2,2)}");
            // Console.WriteLine($"Resta 2 - 2 = {calculadora.Resta(4,2)}");
            // Console.WriteLine($"Multiplicar 2 * 2 = {calculadora.Multiplicación(4,2)}");
            // Console.WriteLine($"Dividir 2 ÷ 2 = {calculadora.División(4,2)}");

            // Persona persona1 = new Persona("Juan Perez", 21);
            // Persona persona2 = new Persona();
            // Persona persona3 = new Persona("Juan Perez", 21, "M");
            // Persona persona4 = new Persona("Juan Perez", 21, "M", "MEX");

            // BankAccount cuenta = new BankAccount("1234");
            // cuenta.AccountNumber = "1001";
            // cuenta.Deposit(1000m);
            // Console.WriteLine(cuenta.GetBalance());

            // COSAS QUE NO SE PUEDEN HACER
            // cuenta.balance = 1500;
            // cuenta.pin = "1234";

            // cuenta.withdraw(1200m, "1234");
            // Console.WriteLine(cuenta.GetBalance());

            // Employee employee = new Employee();

            // employee.Salary = 12000m;
            // Console.WriteLine(employee.Salary);

            Empleado empleado1 = new Empleado("Juan", "Perez", 12000m);
            // empleado1.Nombre = "Juan";
            // empleado1.Apellidos = "Perez";
            empleado1.FechaNacimiento = DateTime.Parse("2000-07-15");
            empleado1.FechaIngreso = DateTime.Parse("2000-07-15");
            // empleado1.Salario = 12000m;
            empleado1.Departamento = "Ventas";

            empleado1.PrintInfo();

            // Console.WriteLine(empleado1.GetFullName());
            // Console.WriteLine(empleado1.GetAge());
            // Console.WriteLine(empleado1.GetYearOfService());


        }
    }
}
