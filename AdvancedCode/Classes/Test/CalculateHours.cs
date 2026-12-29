using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.Test
{
    public class CalculateHours : IClassRoom
    {
        public void RunTest()
        {
            int tempo = int.Parse(Console.ReadLine());

            decimal horas = Math.Floor((decimal)tempo) / 3600;

            decimal minutos = Math.Floor((decimal)tempo % 3600) / 60;

            decimal segundos = tempo % 60;

            Console.WriteLine($"{Math.Floor(horas)}:{Math.Floor(minutos)}:{Math.Floor(segundos)}");
        }
    }
}
