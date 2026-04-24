using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace doga_Csizmadia_adam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var auto1 = new Auto ("Toyota","Corolla",2015, 6.5, 152000);
            auto1.osszes_adat();

            Console.ReadKey();
        }
    }
}
