using AdvancedCode.Base;
using AdvancedCode.Classes.C19030305;
using AdvancedCode.Classes.C19030801;
using AdvancedCode.Classes.C19030802;
using AdvancedCode.Classes.C19030803;
using AdvancedCode.Classes.C19030806;
using AdvancedCode.Classes.C19030807;
using AdvancedCode.Classes.C20030801;
using AdvancedCode.Classes.C20030802;
using AdvancedCode.Classes.C20030803;
using AdvancedCode.Classes.C20031103;
using AdvancedCode.Classes.C20031104;
using AdvancedCode.Classes.C20041302;
using AdvancedCode.Classes.Test;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AdvancedCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IClassRoom classRoom = new UsingLambda();
            classRoom.RunTest();

            Console.ReadLine();

        }

    }
    
    
}
