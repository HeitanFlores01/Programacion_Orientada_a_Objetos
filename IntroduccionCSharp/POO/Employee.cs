namespace IntroduccionCSharp.POO
{
    public class Employee
    {
        // campo privado
        private decimal salary;

        // propiedad publica con control de acceso 
        public decimal Salary
        {
            get
            {
                return salary;
            }
            set
            {
                // Validar que el salario no sea negativo
                if(value < 0)
                {
                    throw new ArgumentException ("El salario no puede ser negativo");
                }
                salary = value; 
            }
        }

        public int Id { get; set; }
        public string Name { get; set; }
    }
}