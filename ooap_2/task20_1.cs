// Наследование вариацией
public class NPC
{
    public virtual void Work()
    {
        Console.WriteLine("NPC working.");
    }
}

public class Dwarf : NPC
{
    public override void Work()
    {
        Console.WriteLine("Dwarf digging a mountain.");
    }
}

// Наследование с конкретизацией
public abstract class Triangle
{
    public abstract double GetHipotenuze();
}

public class RightTriangle : Triangle
{
    private readonly double _katet_a;
    private readonly double _katet_b;

    public RightTriangle(double katet_a, double katet_b)
    {
        _katet_a = katet_a;
        _katet_b = katet_b;
    }

    public override double GetHipotenuze()
    {
        return Math.Sqrt(_katet_a * _katet_a + _katet_b * _katet_b);
    }
}

// Структурное наследование
public class Apple
{
    public int Size { get; set; }
}

public class Tree;

public class AppleTree : Tree, IEnumerable<Apple>
{
    private readonly List<Apple> _apples = new List<Apple>();

    public AppleTree(List<Apple> apples)
    {
        _apples = apples;
    }

    public IEnumerator<Apple> GetEnumerator()
    {
        return _apples.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}