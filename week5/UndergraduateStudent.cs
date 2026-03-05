public class UndergraduateStudent : UniversityMember
{
    public  UndergraduateStudent(string name, string memberId) : base(name, memberId) {}

    public override void PerformDuties()
    {
        base .PerformDuties();
        ActionLog.Add("Lab is completed");
        Console.WriteLine($"{Name} has done the lab");
    }
}