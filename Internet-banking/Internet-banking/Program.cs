using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace Internet_banking
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Trnanslation("+79365378130", 1000);
        }

        static private void Trnanslation(string target, int count)
        {
            Console.WriteLine("Start Trnanslation");
            Console.WriteLine($"Перевод клиенту {target} на сумму {count} выполнен!");
            Console.WriteLine("End Trnanslation");
        }
    }
}
