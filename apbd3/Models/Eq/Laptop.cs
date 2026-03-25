namespace apbd3.Models.Eq;

public class Laptop : Eq
{
    public string Processor { get; private set; }
    public int RamAmount { get; private set; }

    public Laptop(string name, string processor, int RamAmount) : base(name)
    {
        Processor = processor;
        RamAmount = RamAmount;
    }
}