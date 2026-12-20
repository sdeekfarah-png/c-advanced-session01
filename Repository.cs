using System;
using System.Collections.Generic;
using System.Text;

namespace assiment1Advanced
{
    internal interface Repository<T>
    {
        void Add(T item);

        T Get(int id);
    }
}
