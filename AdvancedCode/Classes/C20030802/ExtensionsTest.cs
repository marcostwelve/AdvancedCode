using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C20030802
{
    public class ExtensionsTest : IClassRoom
    {
        public void RunTest()
        {
            string customerName = "Mauricio Marcos"; 
            customerName.WriteInConsole(); // Chamando o método de extensão

            string test = "This is a test";

            test.WriteInConsole();

            int myNumber = 12;
            myNumber.WriteInConsole();

            decimal myMoney = 1000m;
            Console.WriteLine(myMoney.WriteInReals());
        }


    }

    // Criando métodos de extensão
    public static class Extensions
    {
        // Referência para o tipo ser extensível e válido. Ele extenderá o tipo String, que é o tipo de dado que queremos estender.
        public static void WriteInConsole(this String text)
        {
            Console.WriteLine(text);
        }

        public static void WriteInConsole(this int number)
        {
            Console.WriteLine("This is the number {0}", number);
        }

        public static string WriteInReals(this decimal number)
        {
            return number.ToString("C2");
        }
    }
}
