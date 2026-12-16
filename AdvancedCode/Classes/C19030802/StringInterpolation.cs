using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C19030802
{
    public class StringInterpolation : IClassRoom
    {
        public void RunTest()
        {
            string customerName = "Mauricio Marcos";

            string description = $"Customer name: {customerName}. He is a customer since {DateTime.Now:dd-MM-yyyy}";

            string anotherDescription = $"Customer name: {customerName}. He is a customer since {DateTime.Now.ToString("yyyy-MM-dd")}";

            Console.WriteLine(description);
            Console.WriteLine(anotherDescription);

            string aligmentText = $"Customer name (left): {customerName, -20}";
            Console.WriteLine(aligmentText);

            aligmentText = $"Customer name (right): {customerName, 20}";
            Console.WriteLine(aligmentText);

            // Another example 29800.99

            decimal orderValue = 29800.899m;
            string customerOrder = $"This customer purchased: {orderValue, 20:F2}";
            Console.WriteLine(customerOrder);

            orderValue = 350.50m;
            customerOrder = $"This customer purchased: {orderValue, 20:F2}";
            Console.WriteLine(customerOrder);
        }
    }
}
