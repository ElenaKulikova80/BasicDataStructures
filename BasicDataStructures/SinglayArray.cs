namespace BasicDataStructures;

internal class SinglayArray<T>:Array<T>
{
    public SinglayArray(int count = 1) : base(count) { Name = "Динамический массив + 1"; }
    public override void Add (T item)
    {
        if (Count < Values.Length)
        {
            Values[Count] = item;
            Count++;
        }
        else
        {
            realloc++;
            T[] array = new T[Count + 1];
            Array.Copy(Values, array, Count);
            array[Count] = item;
            Count++;
            Values = array;
        }
    }
}