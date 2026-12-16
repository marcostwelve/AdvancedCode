using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C19030807
{
    public class LocalFunctions : IClassRoom
    {
        public void RunTest()
        {
            var totalValueCalculated = CalculateTax(1000);
            var totalValueCalculated2 = CalculateTax(500);
            var totalValueCalculated3 = CalculateTax(100);


            Console.WriteLine("Local value with Tax is: {0}", totalValueCalculated.ToString("C2"));
            Console.WriteLine("Local value with Tax is: {0}", totalValueCalculated2.ToString("C2"));
            Console.WriteLine("Local value with Tax is: {0}", totalValueCalculated3.ToString("C2"));
            decimal CalculateTax(decimal totalValue)
            {
                if (totalValue < 1000)
                {
                    return totalValue + 5;
                }
                else
                {
                    return totalValue + 10;
                }
            }
        }

    }
}
