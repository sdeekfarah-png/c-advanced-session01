using System;
using System.Collections.Generic;
using System.Text;

namespace assiment1Advanced
{
    internal class Cache<TKey, TValue>
    {
        private Dictionary<TKey, CacheItem<TValue>> items
     = new Dictionary<TKey, CacheItem<TValue>>();

        //add
        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            items[key] = new CacheItem<TValue>
            {
                Value = value,
                ExpirationTime = DateTime.Now.Add(duration)
            };
        }

        //get 
        public TValue Get(TKey key)
        {
            if (items.ContainsKey(key))
            {
                if (items[key].ExpirationTime > DateTime.Now)
                {
                    return items[key].Value;
                }

                items.Remove(key);
            }

            return default;
        }

        //remove 
        public void Remove(TKey key)
        {
            items.Remove(key);
        }

        //contain 
        public bool Contains(TKey key)
        {
            if (items.ContainsKey(key))
            {
                if (items[key].ExpirationTime > DateTime.Now)
                {
                    return true;
                }

                items.Remove(key);
            }

            return false;
        }


    }
}
