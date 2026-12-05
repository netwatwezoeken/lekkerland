namespace ConsoleApp;

public class Vehicle(string brand, string model)
{
    protected string Brand = brand;
    protected string Model = model;

    public virtual void WarnOthers()
    {
        throw new NotImplementedException();
    }
}