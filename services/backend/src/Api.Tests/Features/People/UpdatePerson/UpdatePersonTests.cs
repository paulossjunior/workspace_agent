using Api.Domain.Entities;
using Api.Features.People.UpdatePerson;
using Xunit;

namespace Api.Tests.Features.People.UpdatePerson;

public class UpdatePersonTests
{
    [Fact]
    public async Task Should_Update_Properties()
    {
        // Arrange
        var person = new Person("John", 30);
        var people = new List<Person> { person };
        var handler = new UpdatePersonHandler(people);

        // Act
        await handler.Handle(new UpdatePersonCommand(person.Id, "Jane", 31), CancellationToken.None);

        // Assert
        Assert.Equal("Jane", person.Name);
        Assert.Equal(31, person.Age);
    }

    [Fact]
    public async Task Should_Throw_NotFound()
    {
        // Arrange
        var people = new List<Person>();
        var handler = new UpdatePersonHandler(people);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            handler.Handle(new UpdatePersonCommand(Guid.NewGuid(), "Jane", 31), CancellationToken.None));
    }
    
    [Fact]
    public void Should_Validate_Command()
    {
        // Arrange
        var validator = new UpdatePersonValidator();

        // Act & Assert
        Assert.False(validator.Validate(new UpdatePersonCommand(Guid.NewGuid(), "", 30)).IsValid);
        Assert.False(validator.Validate(new UpdatePersonCommand(Guid.NewGuid(), "John", 0)).IsValid);
        Assert.True(validator.Validate(new UpdatePersonCommand(Guid.NewGuid(), "John", 30)).IsValid);
    }
}
