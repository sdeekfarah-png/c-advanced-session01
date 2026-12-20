using System;
using System.Collections.Generic;
using System.Text;

namespace assiment1Advanced
{
    internal class CacheItem<TValue>
    {
        public TValue Value { get; set; }

        public DateTime ExpirationTime { get; set; }
    }
}
