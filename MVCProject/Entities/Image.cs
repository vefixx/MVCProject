namespace MVCProject.Entities;

public class Image
{
    public long Id { get; set; }
    public string Url { get; set; }
    public string Title { get; set; }

    public long AdvertisementId { get; set; }
    public Advertisement Advertisement { get; set; }
}