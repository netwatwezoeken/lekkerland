abstract class Vehicle(string brand, string model)
{
    public abstract void Alert();
}
 
class Bicycle(string brand, string model) : Vehicle(brand, model)
{
    public override void Alert()
    {
        Console.WriteLine("tuut tuut");
    }
}
 
class Program
{
    static void Main()
    {
        Vehicle vehicle = new Bicycle("Specialized", "Diverge");
        vehicle.Alert(); // Calls the Bicycle implementation
    }
}