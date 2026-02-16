namespace GoogleClass.Models;

public abstract class GenericPost : Post
{
    public ICollection<FilePost> Posts { get; set; } = new List<FilePost>();
}