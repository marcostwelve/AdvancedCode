using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.Test
{
    public class LogicTest : IClassRoom
    {
        public void RunTest()
        {
            int[] notas = { 100, 50, 20, 10, 5, 2, 1 };
            int valor = 11257;
            DecomporValor(valor, notas);
        }

        static void DecomporValor(int alvo, int[] opcoes)
        {
            int[] dp = new int[alvo + 1];
            int[] ultimoNumero = new int[alvo + 1];

            Array.Fill(dp, int.MaxValue);
            dp[0] = 0;

            for (int i = 1; i <= alvo; i++)
            {
                foreach (int num in opcoes)
                {
                    if (i - num >= 0 && dp[i - num] != int.MaxValue && dp[i - num] + 1 < dp[i])
                    {
                        dp[i] = dp[i - num] + 1;
                        ultimoNumero[i] = num;
                    }
                }
            }

            if (dp[alvo] == int.MaxValue)
            {
                Console.WriteLine("Não é possível formar esse valor.");
                return;
            }

            //var contagem = new Dictionary<int, int>();
            var contagem = opcoes.ToDictionary(x => x, x => 0);
            int atual = alvo;

            while (atual > 0)
            {
                int usado = ultimoNumero[atual];
                contagem[usado]++;
                atual -= usado;
            }

            var partes = contagem.OrderByDescending(x => x.Key)
                                    .Select(x => $"{x.Key} x {x.Value} {(x.Value == 1 ? "nota" : "notas")}");

            var partesNotas = contagem.OrderByDescending(x => x.Key)
                               .Select(x => $"{x.Value} nota(s) de R$ {x.Key},00");

            // Console.WriteLine(string.Join("\n", partesNotas));

            Console.WriteLine(alvo);
            foreach (var parte in partesNotas)
            {
                Console.WriteLine(parte);
            }
        }
    }
}
