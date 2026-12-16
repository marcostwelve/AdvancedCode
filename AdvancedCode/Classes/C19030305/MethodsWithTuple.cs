using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C19030305
{
    public class MethodsWithTuple : IClassRoom
    {
        public void RunTest()
        {
            var customerTotalValue = GetCustomerTotalValue();
            Console.WriteLine(customerTotalValue.Item1 + " Purchased " + customerTotalValue.Item2.ToString("C"));

            var customerTotalValueWithNames = GetCustomerTotalValueWithName();
            Console.WriteLine(customerTotalValueWithNames.CustomerName + " Purchased "
                + customerTotalValueWithNames.TotalValue.ToString("C"));

            var customerTotalValues = GetCustomerTotalValues();

            foreach (var customer in customerTotalValues)
            {
                Console.WriteLine(customer.CustomerName + " Purchased " + customer.TotalValue.ToString("C"));
            }
        }

        // Tuples
        private (string, decimal) GetCustomerTotalValue()
        {
            return ("John", 1500m);
        }

        private (string CustomerName, decimal TotalValue) GetCustomerTotalValueWithName()
        {
            return (CustomerName: "John", TotalValue: 1500m);
        }


        private IEnumerable<(string CustomerName, decimal TotalValue)> GetCustomerTotalValues()
        {
            var customers = new List<(string CustomerName, decimal TotalValue)>();
            customers.Add(("John", 1500m));
            customers.Add(("Mary", 2500m));
            customers.Add(("Peter", 3500m));
            customers.Add(("Fred", 1500m));

            return customers;
        }

    }
}
