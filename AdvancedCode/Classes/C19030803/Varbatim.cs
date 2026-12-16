using AdvancedCode.Base;
using System;

namespace AdvancedCode.Classes.C19030803
{
    public class Varbatim : IClassRoom
    {
        public void RunTest()
        {

            string sql = "select * from Customers c " +
                "inner join Orders o on o.CustomerId = c.CustomerId " +
                " where c.CustomerId = 15 " +
                "order bt c.CustomerName ";

            string newSql = @"select * from Customers c
                                inner join Orders o on o.CustomerId = c.CustomerId
                                where c.CustomerId = 15
                                order by c.CustomerName";

            Console.WriteLine(sql);
            Console.WriteLine(newSql);

            // Another example
            string file = "c:\\Documents\\files\\myfile.txt";
            string newFile = @"c:\Documents\files\myfile.txt";

            Console.WriteLine(file);
            Console.WriteLine(newFile);

            // Another example
            string[] @for = new[] {"John", "Mark"};
            int @class = 0;

            foreach(string @string in @for)
            {
                Console.WriteLine(@string);
            }

            Console.WriteLine(@class);
        }
    }
}
