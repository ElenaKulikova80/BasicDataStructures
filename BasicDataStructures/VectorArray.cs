namespace BasicDataStructures;

internal class VectorArray<T> : Array<T>
{
    public VectorArray(int count = 1) : base(count) { Name = "Динамический массив + 100"; }
    public override void Add(T item)
    {
        if (Count < Values.Length)
        {
            Values[Count] = item;
            Count++;
        }
        else
        {
            realloc++;
            T[] array = new T[Count + 100];
            Array.Copy(Values, array, Count);
            array[Count] = item;
            Count++;
            Values = array;
        }
    }
}