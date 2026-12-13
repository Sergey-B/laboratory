public abstract class User
{
    public virtual int GetDiscount()
    {
        return 0;
    }
}

public class Customer : User
{
    public void Buy()
    {
        Console.WriteLine("Buying goods.");
    }

    public override int GetDiscount()
    {
        return 10;
    }
}

public class GuestUser : User
{
}

public class Admin : User
{
    public void ModerateOrders()
    {
        Console.WriteLine("Edit orders.");
    }
}

public class Program
{
    public static void Main()
    {
        var buyer = new Customer();
        var admin = new Admin();
        var guest = new GuestUser();

        User[] users = [buyer, admin, guest];

        foreach(var user in users)
        {
            Console.WriteLine($"User discount: {user.GetDiscount()}");
        }

        admin.ModerateOrders();
        buyer.Buy();
    }
}