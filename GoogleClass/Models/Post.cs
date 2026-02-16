namespace GoogleClass.Models;

public abstract class Post : BaseEntityWithId
{
    public String Title { get; set; } = string.Empty;
    public String Text { get; set; } = string.Empty;
    public DateTime CreatedTime { get; set; }
}