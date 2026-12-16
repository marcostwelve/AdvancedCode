using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C20030803
{
    public class YieldClassTests : IClassRoom
    {
        public void RunTest()
        {
            //var banks = new List<Banks>();

            //banks.Add(Banks.BancoDoBrasil);
            //banks.Add(Banks.Itau);
            //banks.Add(Banks.Bradesco);

            foreach (var bank in AllBanks())
            {
                Console.WriteLine($"Bank: {bank}");
            }

            foreach (var digit in GetSingleDigits())
            {
                Console.WriteLine($"Digit: {digit}");
            }
        }

        // Método que utiliza yield para retornar uma sequência de valores
        public IEnumerable<Banks> AllBanks()
        {
            yield return Banks.BancoDoBrasil;
            yield return Banks.Itau;
            yield return Banks.Bradesco;
        }

        public IEnumerable<int> GetSingleDigits()
        {
            Console.WriteLine("Before for...");

            for (int count = 0; count <= 9; count++)
            {
                Console.WriteLine("In the for...");

                yield return count;
            }

            Console.WriteLine("After for...");
        }
    }

    public enum Banks
    {
        Bradesco = 1,
        Itau = 2,
        BancoDoBrasil = 3,
    }
}
