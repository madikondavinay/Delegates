using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    class calculate
    {
        internal int Add(int a, int b)
        {
            return a + b;
        }
    }
    internal delegate int MyDelegate(int x, int y);
    internal class Program
    {
        static void Main(string[] args)
        {
            calculate obj = new calculate();
            MyDelegate objdel = new MyDelegate(obj.Add);
            int result = objdel(100, 200);
            Console.WriteLine(result);
        }
    }
}
