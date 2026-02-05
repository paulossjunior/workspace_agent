namespace Api.Domain.Entities;

public enum PersonStatus
{
    InApproval,
    Approved
}

public class Person
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public int Age { get; private set; }
    public PersonStatus Status { get; private set; }

    public Person(string name, int age)
    {
        Id = Guid.NewGuid();
        Name = name;
        Age = age;
        Status = PersonStatus.InApproval;
    }

    public void Update(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void Approve()
    {
        if (Status == PersonStatus.Approved)
            throw new InvalidOperationException("Person is already approved.");
            
        Status = PersonStatus.Approved;
    }
}
