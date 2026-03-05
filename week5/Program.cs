UniversityRegistry registry = new UniversityRegistry();

registry.AddMember(new Professor("Prof Eric", "P001"));
registry.AddMember(new UndergraduateStudent("Student Ira", "S105"));
registry.AddMember(new GraduateStudent("Magistr Oleksii", "G202"));

registry.ExecuteAllDuties();

registry.GetMemberStatistics();