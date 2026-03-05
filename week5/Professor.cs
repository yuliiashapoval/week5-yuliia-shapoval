public class Professor : UniversityMember
{
    public  Professor(string name, string memberId) : base(name, memberId) {}

    public override void PerformDuties()
    {
        base .PerformDuties();
        ActionLog.Add("Lecture delivered");
        Console.WriteLine($"{Name} started lecture");
    }

    public void ConductResearch(string topic)
    {
        Console.WriteLine($"{Name} making research for {topic}");
    }
}