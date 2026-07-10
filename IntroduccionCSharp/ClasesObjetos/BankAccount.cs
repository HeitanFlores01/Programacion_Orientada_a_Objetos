namespace IntroduccionCSharp.ClasesObjetos

{
    public class BankAccount
    {
        // Campo privado 
        private decimal balance;

        // Propiedad de clase
        public decimal Balance
        {
            get {return balance;} // Leer el valor del balance que esta privado
            set {balance = value;} // Escribir o asignar un valor a balance que se encuentra derivado 
        }

        public string AccountNumber {get; set;}
        public string HolderName 
        {
            get{ return field.ToUpper();}
            set;
        }
    }
}

/**
Saldo neto o bruto = 1000.00
Saldo disponible = 100.00
Saldo flotante = 500.00
Saldo pignorado = 200.00 
Saldo congelado = 200.00
*/