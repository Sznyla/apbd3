namespace apbd3.Models.Eq;

public abstract class Eq
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public bool IsAvailable { get; private set; }

    protected Eq(string name)
    {
        Id = Guid.NewGuid(); 
        Name = name;
        IsAvailable = true;  
    }

  
    public void Unavailable() => IsAvailable = false;
    public void Available() => IsAvailable = true;
}