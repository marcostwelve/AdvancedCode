using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.Test
{
    public class CalculateMoneyAndCoins : IClassRoom
    {
        public void RunTest()
        {
            decimal[] notas = { 100m, 50m, 20m, 10m, 5m, 2m };
            decimal[] moedas = { 1m, 0.50m, 0.25m, 0.10m, 0.05m, 0.01m };

            decimal alvo = decimal.Parse(Console.ReadLine());

            int restante = (int)decimal.Round(alvo * 100m, 0, MidpointRounding.AwayFromZero);

            Console.WriteLine("NOTAS:");
            foreach (decimal nota in notas)
            {
                int denominacaoCentavos = (int)(nota * 100m);
                int quantidade = restante / denominacaoCentavos;

                restante %= denominacaoCentavos;

                Console.WriteLine($"{quantidade} nota(s) de R$ {nota:F2}");

            }

            Console.WriteLine("MOEDAS:");
            foreach (decimal moeda in moedas)
            {
                int denominacaoCentavos = (int)(moeda * 100m);
                int quantidade = restante / denominacaoCentavos;
                restante %= denominacaoCentavos;
                Console.WriteLine($"{quantidade} de moeda(s) de R$ {moeda:F2}");
            }
        }
    }
}
