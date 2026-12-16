using AdvancedCode.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCode.Classes.C19030806
{
    public class MethodsWithParams : IClassRoom
    {
        public void RunTest()
        {
            DeleteCustomerId(1);
            DeleteCustomerIdWithParams(1);
            DeleteCustomerIdWithParams(12, 13, 14, 15, 16, 17, 18, 19, 20);
            DeleteCustomerIdWithParams("Numbers deleted", 1, 2, 3, 4, 5, 6, 7, 8, 9);
            WriteSomething("Hello", "World", 1, 2, 3);
        }

        private void DeleteCustomerId(int id)
        {
            Console.WriteLine($"Customer with id {id} has been deleted");
        }

        // Não se pode criar lista, somente arrays nos params
        public void DeleteCustomerIdWithParams(params int[] ids)
        {
            foreach(var id in ids)
            {
                Console.WriteLine($"Customer with id {id} has been deleted");
            }
        }

        // Params dever ser único ou o último parâmetro do método
        public void DeleteCustomerIdWithParams(string description, params int[] ids)
        {
            foreach (var id in ids)
            {
                Console.WriteLine($"{description} - {id}");
            }
        }

        public void WriteSomething(params object[] somethings)
        {
            foreach (var something in somethings)
            {
                Console.WriteLine(something);
            }
        }
    }
}
