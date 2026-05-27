using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace green_interfaces
{
    public abstract class Plants
    {
        public string? Name{get; set;}
        public int ageInYears{get; set;}
        
        public string GetDescription()
        {
            return $"Pflanze: {Name}, Alter: {ageInYears} Jahre";
        }
    }

    public interface ICookable
    {
        // void Cook();
        public string GetCookingSuggestion()
        {
            return "Dieses Gemüse eignet sich gut zum Kochen!";
        }
    }

    public interface IWoodProducer
    {
        // void ProduceWood();
        public string GetWoodUsage()
        {
            return "Dieses Holz eignet sich gut für Möbel!";
        }
    }

    public class AppleTree : Plants, IWoodProducer
    {
        public AppleTree(string name, int ageInYears) 
        {
            Name = name;
            this.ageInYears = ageInYears;
        }
    }
    public class Pumpkin : Plants, ICookable
    {
        public Pumpkin(string name, int ageInYears) 
        {
            Name = name;
            this.ageInYears = ageInYears;
        }
        
    }
    
    public class ChestnutTree : Plants, IWoodProducer, ICookable
    {
        public ChestnutTree(string name, int ageInYears) 
        {
            Name = name;
            this.ageInYears = ageInYears;
        }
    }

}