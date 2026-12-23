using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal interface IRepository<T>
    {
        void Add(T item);
        T Get(int index);
    }
}
