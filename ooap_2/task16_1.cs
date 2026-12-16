class User
{}

class Admin : User
{ }

class GuestUser : User
{ }

class OrderProcessor
{
    public void CheckUserOrders(User user)
    {
        Console.WriteLine("Checking user orders");
    }
}

public class Program
{
    public static void Main()
    {
        User user = new GuestUser(); // полиморфное присваивание
        var processor = new OrderProcessor();

        // полиморфный вызов
        processor.CheckUserOrders(user);
    }
} 