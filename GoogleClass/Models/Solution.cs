namespace GoogleClass.Models;

public class Solution : Commentable
{
    public String Text { get; set; } = null!;
    public uint Score { get; set; }
    
    public SolutionStatus Status { get; set; }
    
    public ICollection<FileSolution> FileSolutions { get; set; } = new List<FileSolution>();
    
    public Guid? TaskId { get; set; }
    public Task? Task { get; set; }
}

public enum SolutionStatus
{
    PendingCheck, 
    Checked,
    Returned
}