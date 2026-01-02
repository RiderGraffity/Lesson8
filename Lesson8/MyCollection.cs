using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal class MyCollection
    {
        public List<string> Items { get; } = new();
        public void Print()
        {
            Console.WriteLine(string.Join(", ", Items));
        }
    }
}
