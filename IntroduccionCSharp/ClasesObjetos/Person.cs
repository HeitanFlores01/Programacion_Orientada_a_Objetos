namespace IntroduccionCSharp.ClasesObjetos

{
    // Public : define que la clase es accesible desde otros archivos 
    public class Person
    {
       // Atributos o propiedades 

       public string Name;
       public string LastName;
       public int Age;

       public Person(string name, string lastName, int age)
        {
            Name = name;
            LastName = lastName;
            Age = age;
        }

        public string GetFullName()
        {
            return $"{Name} {LastName}";
        }

        public bool IsAdult()
        {
            return Age >= 18;
        }

        public string GetInfo()
        {
            return $"{GetFullName()}, {Age} años";
        }
    }
}