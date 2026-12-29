using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.Test
{
    public class YearCalculate : IClassRoom
    {
        public void RunTest()
        {
            int numero = int.Parse(Console.ReadLine());

            int ano = numero / 365;

            int meses = (numero % 365) / 30;
            
            int dias = (numero % 365) % 30;

            Console.WriteLine($"{ano} ano(s)");
            Console.WriteLine($"{meses} mes(es)");
            Console.WriteLine($"{dias} dia(s)");
        }
    }
}
