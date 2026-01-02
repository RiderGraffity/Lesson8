using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal interface ICommand
    {
        void Execute();
        void Undo();
    }
}
