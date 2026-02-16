namespace GoogleClass.Models;

public class Solution : BaseEntityWithId
{
    public String? Text { get; set; }
    public uint? Score { get; set; }
    public SolutionStatus Status { get; set; }
    public ICollection<FileSolution> FileSolutions { get; set; } = new List<FileSolution>();
}

public enum SolutionStatus
{
    PendingCheck, 
    Checked,
    Returned
}