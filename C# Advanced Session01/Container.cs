using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Container<T>
    {
        List<T> items = new List<T>();
        public void Add(T item)
        {
            items.Add(item);
            Console.WriteLine($"Adding item of type {typeof(T)}: {item}");
        }

        public T get(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }
            return items[index];
        }

        
     

    }
}
