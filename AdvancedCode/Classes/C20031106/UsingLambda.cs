using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C20031106
{
    public class UsingLambda : IClassRoom
    {
        delegate void WriteMessageInConsole(string message);
        delegate void CalculateAndWrite(int a, int b);
        public void RunTest()
        {
            //FirstSimple();
            //SecondSample();
            SumNumbers();
            MultiplyNumbers();
        }

        private void FirstSimple()
        {
            WriteMessageInConsole writeMessageInConsole = (message) => Console.WriteLine(message);
            writeMessageInConsole("Hello, World!");
            writeMessageInConsole("This is a message for you!");
        }

        private void SecondSample()
        {
            WriteMessageInConsole writeMessageInConsole = (string message) =>
            {
                Console.WriteLine("Message: ");
                Console.WriteLine(message);
                Console.WriteLine("End of message.");
            };

            writeMessageInConsole("This is a message for you");
            writeMessageInConsole("This is our class");
            writeMessageInConsole("I'm a student");
        }

        private void SumNumbers()
        {
            CalculateAndWrite writeSumResult = (numberA, numberB) =>
            {
                var result = numberA + numberB;
                Console.WriteLine($"The sum of {numberA} and {numberB} is: {result}");
            };

            //writeSumResult(10, 20);
            //writeSumResult(100, 200);
            //writeSumResult(10, 10);
            //writeSumResult(20, 30);

           CalculateNumbers(writeSumResult);
        }

        private void CalculateNumbers(CalculateAndWrite writeSumResult)
        {
            for (int count = 0; count <= 10; count++)
            {
                writeSumResult(count, count + 1);
            }
           
        }

        private void MultiplyNumbers()
        {
            CalculateAndWrite writeSumResult = (numberA, numberB) =>
            {
                var result = numberA * numberB;
                Console.WriteLine($"The result of {numberA} and {numberB} is: {result}");
            };

            CalculateNumbers(writeSumResult);
        }
    }
}
