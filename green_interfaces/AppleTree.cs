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

    public string GetCookingSuggestion()
    {

        return "hm lecker apfelmuuuuus";
    }


    public string GetWoodUsage()
    {
        return "hacki hacki und dann machen wir was tolles draus";
    }
}
