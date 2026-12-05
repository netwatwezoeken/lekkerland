namespace ConsoleApp;

public class Car(string brand, string model) : Vehicle(brand, model)
{
    public override void WarnOthers()
    {
        Console.WriteLine("Tuut, tuut!");
    }
}