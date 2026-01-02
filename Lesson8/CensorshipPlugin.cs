using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal class CensorshipPlugin : IPlugin
    {
        public string Process(string input)
        {
            var censoredWords = new List<string> { "pizza", "banana", "orange" };
            string output = input;
            foreach (var word in censoredWords)
            {
                string replacement = new string('*', word.Length);
                output = output.Replace(word, replacement, StringComparison.OrdinalIgnoreCase);
            }

            return output;
        }
    }
}
