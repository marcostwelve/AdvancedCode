using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C20041302
{
    public class UsingLambda : IClassRoom
    {
       // delegate int CalculateAndWrite();
        // delegate int CalculateAndWriteNumber(int numberA, int numberB);
        public void RunTest()
        {
            //CalculateAndWrite calculateAndWrite = () =>
            //{
            //    return 10 + 5;
            //};

            //var result = calculateAndWrite();
            //Console.WriteLine(result);

            //CalculateAndWriteNumber calculateAndWriteNumber = (a, b) =>
            //{
            //    return a + b;
            //};

            //result = calculateAndWriteNumber(10, 10);
            //Console.WriteLine(result);

            Func<int> calculateAndWrite = () =>
            {
                return 10 + 20;
            };

            var result = calculateAndWrite();
            Console.WriteLine(result);

            Func<int, int, int> calculateNumbers = (a, b) =>
            {
                var result = a + b;
                return result;
            };

            result = calculateNumbers(10, 10);
            Console.WriteLine(result);

            result = calculateNumbers(50, 10);
            Console.WriteLine(result);

            Func<int, int, string> calculateAndWriteNumbers = (a, b) =>
            {
                var result = a + b;
                return $"this is a result of {a} + {b} = {result}";
            };

            var message = calculateAndWriteNumbers(500, 1250);
            Console.WriteLine(message);

            CalculateAndWriteNumbers(calculateAndWriteNumbers);

            var multiplyFunc = GetMultiplyFunc();
            result = multiplyFunc(10, 5);

            Console.WriteLine($"this is a result of multiply = {result}");
        }

        private void CalculateAndWriteNumbers(Func<int, int, string> calculateAndWriteNumbers)
        {
            var message = calculateAndWriteNumbers(570, 110);
            Console.WriteLine(message);

             message = calculateAndWriteNumbers(10, 12);
            Console.WriteLine(message);
        }


        private Func<int, int, int> GetMultiplyFunc()
        {
            Func<int, int, int> multiply = (a, b) =>
            {
                return a * b;
            };

            return multiply;
        }
    }
}
