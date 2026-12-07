namespace ConsoleApp;

public class Bicycle(string brand, string model) : Vehicle(brand, model)
{
    public override void WarnOthers()
    {
        Console.WriteLine("Tring tring!");
    }
}