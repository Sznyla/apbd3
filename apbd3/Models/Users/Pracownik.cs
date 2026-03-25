namespace apbd3.Models.Users;

public class Pracownik : User
{
    public override int MaxActiveRentals => 5; 

    public Pracownik(string firstName, string lastName) 
        : base(firstName, lastName)
    {
    }
}