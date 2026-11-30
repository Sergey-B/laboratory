class General : Object
{
    public static void AssignmentAttempt<T>(out T target, General source) where T : General
    {
        if (source is T typed)
        {
            target = typed;
        }
        else
        {
            target = default(T);
        }
    }

    public Type GetInstanceType()
    {
        return GetType();
    }
}

class Any : General
{
}

class CustomKlass : Any
{
}

class Program
{
    public static void Main()
    {
        var rawInstance = new CustomKlass();
        Any.AssignmentAttempt(out Any targetAnyInstance, rawInstance);
        Console.WriteLine($"Target instance variable type is Any: {targetAnyInstance is Any}");
        Console.WriteLine($"Target instance type is CustomKlass: {targetAnyInstance?.GetInstanceType() == typeof(CustomKlass)}");


        var anotherRawInstance = new CustomKlass();
        if (anotherRawInstance is Any anotherTargetAnyInstance)
        {
            Console.WriteLine($"Another target instance variable type is Any");
            Console.WriteLine($"Another target instance type is CustomKlass: {anotherTargetAnyInstance.GetInstanceType() == typeof(CustomKlass)}");
        }
    }
}