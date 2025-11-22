using System;
using System.Collections.Generic;

class Program
{
    class MaxHeap<T>
    {
        private T[] _array;
        private int _size;
        private Comparer<T> _comparer;

        public MaxHeap(T[] inputArray)
        {
            _array = new T[inputArray.Length];
            Array.Copy(inputArray, _array, inputArray.Length);
            _size = inputArray.Length;
            _comparer = Comparer<T>.Default;
            BuildHeap();
        }

        public MaxHeap(int capacity = 10)
        {
            _array = new T[capacity];
            _size = 0;
            _comparer = Comparer<T>.Default;
        }
        private void Heapify(int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < _size && _comparer.Compare(_array[left], _array[largest]) > 0)
                largest = left;

            if (right < _size && _comparer.Compare(_array[right], _array[largest]) > 0)
                largest = right;

            if (largest != i)
            {
                Swap(i, largest);
                Heapify(largest);
            }
        }

        private void ShiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (_comparer.Compare(_array[index], _array[parent]) <= 0)
                    break;

                Swap(index, parent);
                index = parent;
            }
        }

        public T Peek()
        {
            
            return _array[0];
        }

        public T ExtractMax()
        {
            

            T max = _array[0];
            _array[0] = _array[_size - 1];
            _size--;
            Heapify(0);
            return max;
        }

        public void Insert(T value)
        {
            if (_size >= _array.Length)
                ResizeArray();

            _array[_size] = value;
            ShiftUp(_size);
            _size++;
        }

        private void BuildHeap()
        {
            for (int i = (_size / 2) - 1; i >= 0; i--)
                Heapify(i);
        }

        private void Swap(int i, int j)
        {
            T temp = _array[i];
            _array[i] = _array[j];
            _array[j] = temp;
        }

        private void ResizeArray()
        {
            int newCapacity = _array.Length * 2;
            T[] newArray = new T[newCapacity];
            Array.Copy(_array, newArray, _size);
            _array = newArray;
        }

        public void Print()
        {
            Console.Write("Куча: ");
            for (int i = 0; i < _size; i++)
                Console.Write(_array[i] + " ");
            Console.WriteLine();
        }

        public int Count => _size;
    }

    static void Main()
    {
        int[] array = { 1, 5, 2, 7, 4, 3 };
        Console.WriteLine("Создание кучи ");
        MaxHeap<int> heap = new MaxHeap<int>(array);
        heap.Print();
        Console.WriteLine("Максимум: " + heap.Peek());
        Console.WriteLine("Удалённый максимум: " + heap.ExtractMax());
        heap.Print();
        Console.WriteLine("Добавление элемента: ");
        heap.Insert(8);
        heap.Print();
    }
}