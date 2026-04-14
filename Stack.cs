using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260414_BoxUnboxGenericsDemo
{
    internal class Stack
    {
        private object[] _items;
        private int _top;

        public Stack(int capacity)
        {
            _items = new object[capacity];
            _top = -1;
        }

        public bool Empty => _top == -1;

        public void Push(object item)
        {
            // validation
            if (_top >= _items.Length - 1)
            {
                throw new InvalidOperationException("Stack is full.");
            }

            _items[++_top] = item;    // Boxing occurs here if item is a value type
        }

        public object Pop()
        {
            if (_top < 0)
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            return _items[_top--];    // Unboxing occurs here if the returned object is a value type
        }
    }
}
