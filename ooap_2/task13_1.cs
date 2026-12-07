//В С# доступны следующие виды скрытия методов в иерархии наследования:

// 1. Публичный в родительском классе -> Публичный в наследнике
public class BaseAncestor1
{
    public void TestMethod()
    {
        Console.WriteLine("BaseAncestor1.TestMethod");
    }
}

public class Descendant1 : BaseAncestor1
{
    // TestMethod наследуется как public
}

//2. Скрыт в родительском классе -> Публичен в наследнике
public class BaseAncestor2
{
    protected void TestMethod()
    {
        Console.WriteLine("BaseAncestor2.TestMethod");
    }
}

public class Descendant2 : BaseAncestor2
{
    // определяем новый метод с помощью ключевого слова new и вызываем функционал родительского класса
    public new void TestMethod()
    {
        base.TestMethod();
    }
}

// 3. Скрыт в родительском классе -> скрыт в наследнике
public class BaseAncestor3
{
    protected void TestMethod()
    {
        Console.WriteLine("BaseAncestor3.TestMethod");
    }
}

public class Descendant3 : BaseAncestor3
{
    // TestMethod наследуется как protected, доступен внутри класса Descendant
}

// 4. Недоступен следующий вариант: Публичен в родительском классе -> Скрыт в наследнике