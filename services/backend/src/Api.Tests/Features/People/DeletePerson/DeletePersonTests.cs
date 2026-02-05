using Api.Domain.Entities;
using Api.Features.People.DeletePerson;
using Xunit;

namespace Api.Tests.Features.People.DeletePerson;

public class DeletePersonTests
{
    [Fact]
    public async Task Should_Remove_Person()
    {
        // Arrange
        var person = new Person("John", 30);
        var people = new List<Person> { person };
        var handler = new DeletePersonHandler(people);

        // Act
        await handler.Handle(new DeletePersonCommand(person.Id), CancellationToken.None);

        // Assert
        Assert.Empty(people);
    }

    [Fact]
    public async Task Should_Throw_NotFound()
    {
        // Arrange
        var people = new List<Person>();
        var handler = new DeletePersonHandler(people);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            handler.Handle(new DeletePersonCommand(Guid.NewGuid()), CancellationToken.None));
    }
}
