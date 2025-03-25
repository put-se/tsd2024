using System;
using System.Collections.Generic;

namespace GoldSavings.App.Services
{
    // generic collection provides randomized operations on a list.
    public class RandomList<T>
    {
        private readonly List<T> _items = new List<T>();
        private readonly Random _random = new Random();

        // adds element to the list at a random position (either beginning or end)
        public void Add(T item)
        {
            // 50% chance to add at beginning or end
            if (_random.Next(2) == 0)
            {
                _items.Insert(0, item); //beginning
            }
            else
            {
                _items.Add(item); //end
            }
        }

        // Gets an element from random position up to the specified index
        public T Get(int index)
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Cannot get items from empty collection");
            }

            // so we don't exceed the list bounds:
            int maxIndex = Math.Min(index, _items.Count - 1);
            int randomIndex = _random.Next(maxIndex + 1);
            
            return _items[randomIndex];
        }

        public bool IsEmpty => _items.Count == 0; // sees whether the collection contains any elements


        public int Count => _items.Count; // gets the total number of elements in the collection

    }
}