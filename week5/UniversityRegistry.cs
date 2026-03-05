public class UniversityRegistry
{
    private List<UniversityMember> _members = new();
    public void AddMember(UniversityMember m) => _members.Add(m);

    public void ExecuteAllDuties()
    {
        foreach (var member in _members)
        {
            member.PerformDuties();
        }
    }

    public void GetMemberStatistics()
    {
        int totalActions = _members.Count;
        Console.WriteLine($"Total actions: {totalActions}");
    }
}