using System;
using System.Collections.Generic;
using System.Text;

namespace assiment1Advanced
{
    internal class Pair<TKey ,TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
}
