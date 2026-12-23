using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal static class Swap
    {
        public static void swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }
}
