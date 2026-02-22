namespace GoogleClass.Models;

public class User : BaseEntityWithId
{
    public string Credentials { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public ICollection<CourseRole> CourseRoles { get; set; } = new List<CourseRole>();
    public ICollection<Solution> Solutions { get; set; } = new List<Solution>();
}