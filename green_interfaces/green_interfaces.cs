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
       public string GetCookingSuggestion();
    }

    public interface IWoodProducer
    {

        public string GetWoodUsage();
    }

    public class AppleTree : Plants, IWoodProducer
    {
        public AppleTree(string name, int ageInYears) 
        {
            Name = name;
            this.ageInYears = ageInYears;
        }
        public string GetWoodUsage()
        {
            return "Das Holz eignet sich gut für Möbel und Brennholz.";
        }
    }
    public class Pumpkin : Plants, ICookable
    {
        public Pumpkin(string name, int ageInYears) 
        {
            Name = name;
            this.ageInYears = ageInYears;
        }
        public string GetCookingSuggestion()
        {
            return "Ideal für Kürbissuppe oder Kürbisbrot!";
        }
        
    }
    
    public class ChestnutTree : Plants, IWoodProducer, ICookable
    {
        public ChestnutTree(string name, int ageInYears) 
        {
            Name = name;
            this.ageInYears = ageInYears;
        }
        public string GetWoodUsage()
        {
            return "Das Holz eignet sich gut für Möbel und Brennholz.";
        }
        public string GetCookingSuggestion()
        {
            return "Chestnuts sind ideal für Kekse und andere Backwaren!";
        }
    }

}