using System;
using System.Collections.Generic;
using System.Text;

namespace assiment1Advanced
{
    internal class Container<T>
    {
        public T _item;
        #region Q2
        public void Add(T item)
        {
            _item = item;
        }

        public T Get()
        {
            return _item;
        }
        #endregion
    }


}
