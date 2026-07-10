namespace IntroduccionCSharp.EstructurasControl

{
    public class CicloForEach
    {
        public CicloForEach()
        {
            // El ciclo for each itera sobre elementos de una colección sin necesidad de el indice

            string[] productos = {"Laptop", "Mouse", "Teclado", "Monitor"};

            int indice = 1;

            foreach(string producto in productos)
            {
                Console.WriteLine($"{indice} - {producto}");
                indice++;
            } 
        }
    }
}