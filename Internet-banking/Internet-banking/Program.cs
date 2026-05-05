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
            Trnanslation("+79365378130");
        }

        static private void Trnanslation(string target)
        {
            Console.WriteLine($"Перевод клиенту {target} выполнен!");
        }
    }
}
