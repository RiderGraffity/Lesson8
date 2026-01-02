using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal class ReversePlugin : IPlugin
    {
        public string Process(string input)
        {
            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
    }
}
