interface IDriveable
{
    void Drive();
}

public class Horse() : IDriveable
{
    public void Drive()
    {
        Console.WriteLine("riding the horse");
    }
}

abstract class Vehicle(string brand, string model) : IDriveable
{
    public virtual void Drive()
    {
        throw new NotImplementedException();
    }
}
 
class Bicycle(string brand, string model) : Vehicle(brand, model)
{
    public override void Drive()
    {
        Console.WriteLine("riding the bike");
    }
}
 
class Program
{
    static void Main()
    {
        IDriveable thing = new Horse();
        thing.Drive(); // Calls the Bicycle implementation
    }
}