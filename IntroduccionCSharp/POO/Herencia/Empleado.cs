namespace IntroduccionCSharp.POO.Herencia
{
    public class Empleado : Persona
    {
        public decimal Salario { get; set; }
        public string Departamento { get; set; }
        public DateTime FechaIngreso { get; set; }

        public Empleado(string nombre, string apellidos, decimal salario)
            : base(nombre, apellidos)
        {
           Salario = salario;
        }

        public int GetYearOfService()
        {
            return(int)(DateTime.Now - FechaIngreso).TotalDays / 365;
        }
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Salario: {Salario:C2}");
        }
    }
}