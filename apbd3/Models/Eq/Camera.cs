namespace apbd3.Models.Eq;

public class Camera : Eq
{
    public double Mpix { get; private set; }
    public bool Lens { get; private set; }

    public Camera(string name, double mpix, bool lens) : base(name)
    {
        Mpix = mpix;
        Lens = lens;
    }
}