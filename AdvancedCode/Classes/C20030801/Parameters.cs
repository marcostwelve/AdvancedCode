using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C20030801
{
    public class Parameters : IClassRoom
    {
        public void RunTest()
        {
            WriteDetails("John", "Last Avenue", "New York", 30, 1000m);
            WriteDetails("Jane", "First Street", "Los Angeles", 25);
            WriteDetails("Bob", "Second Avenue", "Chicago", totalPurchased: 500m); // Argumentos nomeados
            WriteDetails("Luke", "Last Av", "New York", totalPurchased: 150m); // Argumentos nomeados
        }

        // Parâmetros opcionais devem ser declarados no final da lista de parâmetros. Senão não será possível utilizar
        private void WriteDetails(string customerName, string adress, string city, int age = 0, decimal totalPurchased = 0m)
        {
            Console.WriteLine("Customer name: {0}", customerName);
            Console.WriteLine("Address: {0}", adress);
            Console.WriteLine("City: {0}", city);

            if (age > 0)
            {
                Console.WriteLine("Age: {0}", age);
            }

            if (totalPurchased > 0 )
            {
                Console.WriteLine("Total purchased: {0}", totalPurchased);
            }
        }
    }
}
