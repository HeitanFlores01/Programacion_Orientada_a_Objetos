namespace IntroduccionCSharp.ClasesObjetos

{
    public class Client
    {
        // Sintaxis corta para propiedades cuando no se necesita lógica 
        // Al leer o establecer el valor de la propiedad o campo
        public int Id {get; set;} 
        public string Name {get; set;}
        public string Email {get; set;}
        public bool IsActive {get; set;} = true;
    }
}