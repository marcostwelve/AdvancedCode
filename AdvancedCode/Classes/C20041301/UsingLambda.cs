using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C20041301
{
    public class UsingLambda : IClassRoom
    {
         // delegate void WriteSomething();
        // delegate void CalculateAndWriteNumbers(int numberA, int numberB);
        public void RunTest()
        {
            //WriteSomething writeSomething = () =>
            //{
            //    Console.WriteLine("This is a message");
            //    Console.WriteLine("This is a message 2");
            //    Console.WriteLine("This is another message");
            //};

            //CalculateAndWriteNumbers calculateAndWriteNumbers = (numberA, numberB) =>
            //{
            //    var result = numberA + numberB;
            //    Console.WriteLine($"The sum operation result of {numberA} + {numberB} is {result}");
            //};

            /* Delegate Action */
            Action writeSomething = () =>
            {
                Console.WriteLine("This is a message!");
                Console.WriteLine("This is a message 2!");
                Console.WriteLine("This is another message!");
            };

            writeSomething();

            Action<int, int> calculateAndWriteNumbers = (numberA, numberB) =>
            {
                var result = numberA + numberB;
                Console.WriteLine($"The sum operation result of {numberA} + {numberB} is {result}");
            };

            //calculateAndWriteNumbers(10, 20);
            //calculateAndWriteNumbers(100, 200);
            CalculateNumbers(calculateAndWriteNumbers);
        }

        private void CalculateNumbers(Action<int, int> calculateAndWriteNumbers)
        {
            calculateAndWriteNumbers(150, 20);
            calculateAndWriteNumbers(1000, 200);
            calculateAndWriteNumbers(50, 20);
        }
    }
}
