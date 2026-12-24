namespace MVCProject.Entities;

public class User
{
    public long Id { get; set; }
    public string Username { get; set; }
    public int Age { get; set; }
    public string PhoneNumber { get; set; }

    public ICollection<Advertisement> Advertisements { get; set; }
        = new List<Advertisement>();
}