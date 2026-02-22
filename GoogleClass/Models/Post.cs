namespace GoogleClass.Models;

public abstract class Post : Commentable
{
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    // public DateTime CreatedTime { get; set; } есть же уже в BaseEntity зач тут??
    
    public Guid AuthorId { get; set; }
    public User Author { get; set; }
}