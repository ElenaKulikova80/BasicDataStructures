namespace BasicDataStructures;

internal class FactorArray<T> : Array<T>
{
    public FactorArray(int count = 1) : base(count) { Name = "Динамический массив * 2"; }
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
            T[] array = new T[Count * 2];
            Array.Copy(Values, array, Count);
            array[Count] = item;
            Count++;
            Values = array;
        }
    }
}