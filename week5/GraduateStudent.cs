public class GraduateStudent : UniversityMember
{
    public  GraduateStudent(string name, string memberId) : base(name, memberId) {}

    public override void PerformDuties()
    {
        base .PerformDuties();
        ActionLog.Add("Thesis research update");
        Console.WriteLine($"{Name} updated thesis research");
    }
}