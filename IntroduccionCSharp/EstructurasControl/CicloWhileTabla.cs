namespace IntroduccionCSharp.EstructurasControl

{
    public class CicloWhileTabla
    {
        public CicloWhileTabla(int n1, int n2)
        {
            int contador = 1;

            while(contador <= n2)
            {
                Console.WriteLine($"{n1} x {contador} = {n1 * contador}");
                contador++;
            }
        }
    }
}