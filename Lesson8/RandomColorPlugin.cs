using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal class RandomColorPlugin : IPlugin
    {
        private static readonly Random random = new Random();

        public string Process(string input)
        {
            var colors = Enum.GetValues(typeof(ConsoleColor));
            Console.ForegroundColor =
                (ConsoleColor)colors.GetValue(random.Next(colors.Length));
            return input;
        }
    }
}
