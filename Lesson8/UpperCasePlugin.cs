using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal class UpperCasePlugin : IPlugin
    {
        public string Process(string input)
        {
            return input.ToUpper();
        }
    }
}
