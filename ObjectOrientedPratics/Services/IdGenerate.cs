using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPratics.Services
{
    internal class IdGenerate
    {
        private static int _current = 0;

        public static int GetNextId()
        {
            return ++_current;
        }
    }
}
