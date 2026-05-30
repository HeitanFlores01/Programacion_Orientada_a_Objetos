namespace IntroduccionCSharp.Variables

/**
VARIABLE: es un espacio en la memoria RAM con un nombre que almacena un valor

para definir una variable en c#

tipoDEDato nombreVariable = valor opcional
string nombre = "Juan Perez";
int edad = 20;

Tipo         Descripción       Tamaño 
int          Entero            32 bits
Long         Entero grande     64 bits
float        Decimal simple    32 bits
double       Decimal doble     64 bits
decimal      Decimal exacto    128 bits
bool         Booleano          8 bits  => 1 byte
char         Carácter          16 bits
string       texto             Variable


*/
{
    public class Eje01
    {
       public Eje01()  // método constructor => se llamara igual a las clases, no puede retornar nada, tiene que ser publico y se ejecutara cuando tengamos el código en un lado.
       {
          float f = 0.1f;
          double d = 0.1;
          decimal m = 0.1m;

          Console.WriteLine(f + f + f + f + f); // 0.5
          Console.WriteLine(d + d + d + d + d); // 0.5
          Console.WriteLine(m + m + m + m + m); // 0.5
       }
   }
}
