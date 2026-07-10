using System.Diagnostics.Metrics;
using System.Security.Cryptography.X509Certificates;

namespace IntroduccionCSharp.POO

{
    public class BankAccount
    {
        /**
        Encapsulamiento
        - Es el principio de ocultar los detalles internos de un objeto y exponer 
        solo lo necesario

        * Proteger los datos de accesos indebidos
        * Validar los cambios antes de aplicarlos 
        * Mantener la consistencia del estado interno

        Modificadores de acceso
        - Public - se puede acceder desde cualquier lugar
        - Private - solo se puede acceder desde la misma clase 
        - Protected - la clase y sus subclases 
        - Internal - Cualquier lugar dentro del mismo proyecto
        - Protected internal - la clase, subclase o cualquier clase del mismo proyecto 
        - Private protected - la clase o subclases dentro del mismo proyecto 
        */

        public BankAccount(string pin)
        {
            this.pin = pin;
        }

        private decimal balance;
        public string pin;
        public string AccountNumber;
        public string HolderName;
        public void Deposit(decimal amount)
        {
            if(amount > 0)
            {
                balance  += amount;
            }
        }

        public bool withdraw(decimal amount, string enteredPin)
        {
            if(enteredPin != pin) return false;
            if(amount > balance) return false;

            balance -= amount;

            return true;    
        }

        public decimal GetBalance()
        {
            return balance;
        }
    }
}