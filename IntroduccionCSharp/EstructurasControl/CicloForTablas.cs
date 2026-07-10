namespace IntroduccionCSharp.EstructurasControl

{
    public class CicloForTablas
    {
        public CicloForTablas(int tabla, int limite)
        {
            for (int i = 1; i <= limite; i++)
            {
                Console.WriteLine($"{tabla} x {i} = {tabla * i}");
            }
        }
    }
}