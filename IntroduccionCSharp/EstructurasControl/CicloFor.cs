namespace IntroduccionCSharp.EstructurasControl

{
    public class CicloFor
    {
        public CicloFor()
        {
            // for (inicialización; condición; incremento/decremento)
            // { 
            // código...
            // }

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"{i}");
            }

            Console.WriteLine("Ciclo For inverso de 5 a 1:");
            for (int i = 5; i >= 0; i--)
            {
                Console.WriteLine($"{i}");
            }

            
        }
    }
}