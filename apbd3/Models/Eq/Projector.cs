namespace apbd3.Models.Eq;

public class Projector : Eq
{
    public string Res { get; private set; }
    public int LampH { get; private set; }

    public Projector(string name, string res, int lampH) : base(name)
    {
        Res = res;
        LampH = lampH;
    }
}