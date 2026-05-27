namespace green_interfaces;

public class Pumpkin : Plants, ICookable
{
    public Pumpkin(string name, int age) : base(name, age) { }

    public void Cook()
    {
        Console.WriteLine("yummy");
    }

    public string GetCookingSuggestion()
    {
        return "Hmh lecker kürbissuppi";
    }
}
