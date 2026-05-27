namespace green_interfaces;

public class AppleTree : Plants, ICookable, IWoodProducer
{
    public AppleTree(string name, int age) : base(name, age) { }

    public void Cook()
    {
        Console.WriteLine("lol");
    }

    public void ProduceWood()
    {
        Console.WriteLine("chop chop");
    }
}
