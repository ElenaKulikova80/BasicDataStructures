namespace BasicDataStructures;

public class Array<T>
{
    protected int Count { get; set; } // текущее количество элементов
    protected T[] Values{get;set;}
    public int realloc { get; set; } = 0; //количество выделенной памяти
    public string Name { get; set; } = "Фиксированный массив";

    public Array(int count = 1)
    {
        Count = 0;
        Values = new T[count];
    }

    virtual public void Add(T item)
    {
        Values[Count] = item;
        Count++;
    }

    virtual public T this[int index]
    {
        get { return Values[index]; }
        set { Values[index] = value; }
    }
}
