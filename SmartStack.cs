using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collection
{
public class SmartStack<T> : IEnumerable<T>
    {
        private T[] _items;          
        private int _count;         

        public SmartStack()
        {
            _items = new T[4];
            _count = 0;
        }

        public SmartStack(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость должна быть положительной.");

            _items = new T[capacity];
            _count = 0;
        }

        public SmartStack(IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            int size = 0;
            foreach (var item in collection)
            {
                size++;
            }

            _items = new T[size];
            _count = size;

            int index = size - 1;
            foreach (var item in collection)
            {
                _items[index--] = item;
            }
        }

        public void Push(T item)
        {
            if (_count == _items.Length)
            {
                // Увеличиваем ёмкость вдвое (если была 0, то станет 4)
                int newCapacity = _items.Length == 0 ? 4 : _items.Length * 2;
                Array.Resize(ref _items, newCapacity);
            }

            _items[_count++] = item;
        }

        public void PushRange(IEnumerable<T> items)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            foreach (T item in items)
            {
                Push(item);
            }
        }

        public T Pop()
        {
            if (_count == 0)
                throw new InvalidOperationException("Стек пуст.");

            T item = _items[--_count];
            _items[_count] = default!;
            return item;
        }

        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Стек пуст.");

            return _items[_count - 1];
        }

        public bool Contains(T item)
        {
            EqualityComparer<T> comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < _count; i++)
            {
                if (comparer.Equals(_items[i], item))
                    return true;
            }
            return false;
        }

        public int Count => _count;

        public int Capacity => _items.Length;

        public T this[int depth]
        {
            get
            {
                if (depth < 0 || depth >= _count)
                    throw new ArgumentOutOfRangeException(nameof(depth), "Индекс вне диапазона стека.");

                return _items[depth];
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
            {
                yield return _items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    }
}

