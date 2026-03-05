public class UniversityMember
{
    private string _name;
    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrEmpty(value) ?
            throw new Exception("Invalid name"): value;
    }

    public string MemberId { get; }
    protected List<string> ActionLog = new();

    public UniversityMember(string name, string memberId)
    {
        Name = name;
        MemberId = memberId;
    }
    
    public virtual void PerformDuties()
    {
        if (ActionLog.Count >= 5)
        {
            throw new Exception("Too many actions");
        }
    }
}