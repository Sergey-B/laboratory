class General : Object
{
    public virtual General? Add(General another)
    {
        throw new NotSupportedException("General doesn't support method Add.");
    }
}

// Tип (класс) Vector<T> (линейный массив значений типа T, наследуемый от General)
class Vector<T> : General where T : General
{
    private T[] _items;
    private int _count;
    private const int DefaultCapacity = 4;

    public Vector(int capacity = DefaultCapacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);

        _items = new T[capacity];
        _count = 0;
    }

    public void Append(T newItem)
    {
        if (_count == _items.Length)
        {
            Array.Resize(ref _items, _items.Length * 2);
        }

        _items[_count++] = newItem;
    }

    // предусловие: длины векторов равны
    // постусловие: возвращается новый вектор элементы которого состоят из обьединенных соответствующих элементов исходных векторов
    public Vector<T>? Add(Vector<T> anotherVector)
    {
        if (Length() != anotherVector.Length())
        {
            return null;
        }

        var result = new Vector<T>(_count > 0 ? _count : DefaultCapacity);
        for(var i = 0; i < _count; i++)
        {
            var sum = _items[i].Add(anotherVector._items[i]);
            if (sum is T tItem)
            {
                result.Append(tItem);
            }
            else
            {
                return null;
            }
        }

        return result;
    }

    public int Length()
    {
        return _count;
    }

    public override General? Add(General other)
    {
        if (other is Vector<T> otherVector)
        {
            return this.Add(otherVector);
        }

        return null;
    }
}