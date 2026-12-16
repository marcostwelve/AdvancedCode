using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C20031103
{
    public class UsingDelegate : IClassRoom
    {
        delegate double MathOperation(double a, double b);
        private double Sum(double a,  double b)
        {
            return a + b;
        }

        private double Divide(double a, double b)
        {
            return a / b;
        }

        private double Multiply(double a, double b)
        {
            return a * b;
        }


        private void DoOperation(MathOperation operation, double a, double b)
        {
            Console.WriteLine($"This is an operation: {operation.Method.Name}");
            Console.WriteLine("Number A: {0}", a);
            Console.WriteLine("Number B: {0}", b);
            var result = operation(a, b);
            Console.WriteLine("Result: {0}", result);
        }
        public void RunTest()
        {
            //MathOperation operation = Sum;
            //var result = operation(10, 20);
            //Console.WriteLine($"Result: {result}");

            //operation = Multiply;

            //result = operation(2, 4);
            //Console.WriteLine($"Result: {result}");

            MathOperation operation = Sum;
            DoOperation(operation, 50, 20);

            operation = Divide;
            DoOperation(operation, 50, 2);

            DoOperation(Multiply, 40, 3);

            DoOperation(Divide, 40, 3);

            DoOperation(Sum, 40, 3);

        }
    }
}
