using Api.Domain.Entities;
using Api.Features.People.ApprovePerson;
using Xunit;

namespace Api.Tests.Features.People.ApprovePerson;

public class ApprovePersonTests
{
    [Fact]
    public async Task Should_Approve_Existing_Person()
    {
        // Arrange
        var person = new Person("John", 30);
        var people = new List<Person> { person };
        var handler = new ApprovePersonHandler(people);

        // Act
        await handler.Handle(new ApprovePersonCommand(person.Id), CancellationToken.None);

        // Assert
        Assert.Equal(PersonStatus.Approved, person.Status);
    }

    [Fact]
    public async Task Should_Throw_NotFound_If_Missing()
    {
        // Arrange
        var people = new List<Person>();
        var handler = new ApprovePersonHandler(people);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            handler.Handle(new ApprovePersonCommand(Guid.NewGuid()), CancellationToken.None));
    }
}
