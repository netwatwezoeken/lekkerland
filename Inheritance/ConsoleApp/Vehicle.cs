namespace ConsoleApp;


class Vehicle(string brandName, string modelName)
{
    public string Brand = brandName;
    public string ModelName = modelName;

    public virtual void Alert()
    {
        throw new NotImplementedException();
    }
}

class Car(string brandName, string modelName) : Vehicle(brandName, modelName)
{
    public void Alert()
    {
        Console.WriteLine("Tuut, tuut!");
    }
}

class Bicycle(string brandName, string modelName) : Vehicle(brandName, modelName)
{
    public void Alert()
    {
        Console.WriteLine("Tring tring!");
    }
}

class DeLorean() : Vehicle("DMC", "DeLorean")
{
    public void Alert()
    {
        Console.WriteLine("Tring tring!");
    }

    public void TravelTo(DateTime dateTime)
    {

    }
}