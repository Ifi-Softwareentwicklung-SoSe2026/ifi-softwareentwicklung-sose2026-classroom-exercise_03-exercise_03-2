using System.Dynamic;
using System.Reflection.Metadata.Ecma335;
//using green_interfaces;

interface ICookable
{
    bool GetCookingSuggestion();
}

interface IWoodProducer
{
    bool GetWoodUsage();
}

public class AppleTree : Plants
{
    public AppleTree(string name, uint ageInYears): base(name, ageInYears){}
    public override string GetDescription()
    {
        return $"Name: {Name} (Appletree); Alter: {ageInYears}";
    }
     public override bool GetCookingSuggestion()
    {
        return true;
    }
    public override bool GetWoodUsage()
    {
        return true;
    }

}
public class Pumpkin : Plants
{
    public Pumpkin(string name, uint ageInYears): base(name, ageInYears){}
    public override string GetDescription()
    {
        return $"Name: {Name} (Pumpkin); Alter: {ageInYears}";
    }
         public override bool GetCookingSuggestion()
    {
        return true;
    }
    public override  bool GetWoodUsage()
    {
        return false;
    }
}
public class ChestnutTree : Plants
{
    public ChestnutTree(string name, uint ageInYears): base(name, ageInYears){}
    public override string GetDescription()    
    {
        return $"Name: {Name} (Chestnuttree); Alter: {ageInYears}";
    }    
     public override bool GetCookingSuggestion()
    {
        return true;
    }
    public override bool GetWoodUsage()
    {
        return false;
    }
}
public abstract class Plants: ICookable, IWoodProducer
{
    public string Name {get;protected set;}
    public uint ageInYears {get; protected set;}
    public Plants(string name, uint ageInYears)
    {
        this.Name = name;
        this.ageInYears = ageInYears;
    }
    public abstract string GetDescription();
    public abstract bool GetCookingSuggestion();
    public abstract bool GetWoodUsage();

}
public class Program
{
    static void Main(string[]args)
    {
        
var plants = new List<Plants>
{
    new AppleTree("Boskoop", ageInYears: 5),
    new Pumpkin("Hokkaido", ageInYears: 1),
    new ChestnutTree("Maroni", ageInYears: 12)
};

foreach (var plant in plants)
{
    Console.WriteLine(plant.GetDescription());

    if (plant is ICookable cookable)
    {
        Console.WriteLine($"  -> Kochbar: {cookable.GetCookingSuggestion()}");
    }

    if (plant is IWoodProducer woodProducer)
    {
        Console.WriteLine($"  -> Holz nutzbar: {woodProducer.GetWoodUsage()}");
    }
}
}
}