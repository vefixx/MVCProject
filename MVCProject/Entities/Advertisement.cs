namespace MVCProject.Entities;

public class Advertisement
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }

    public long UserId { get; set; }
    public User User { get; set; }

    public ICollection<Image> Images { get; set; }
        = new List<Image>();
}