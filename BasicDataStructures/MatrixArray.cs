namespace BasicDataStructures
{
    internal class MatrixArray<T>
    {
        const int size = 10;
        protected int Count { get; set; } // текущее количество элементов
        protected T[][] Values { get; set; }
        public int realloc { get; set; } = 0; //количество выделенной памяти
        public string Name { get; set; } = "Свободный массив";

        public MatrixArray()
        {
            Count = 0;
            Values = new T[1][];
            Values[0] = new T[size];
        }

        public T this[int index]
        {
            get { return Values[index / size][index % size]; }
            set { Values[index / size][index % size] = value; }
        }

        public void Add(T item)
        {
            int row = Count / size;
            int col = Count % size;
            if (row < Values.Length)
            {
                Values[row][col] = item;
                Count++;
            }
            else
            {
                realloc++;
                T[][] array = new T[row + 1][];
                Array.Copy(Values, array, row);
                Values = array;
                Values[row] = new T[size];
                Values[row][col] = item;
                Count++;
            }
        }
    }
}
