using Api.Domain.Entities;
using Api.Features.People.RegisterPerson;
using Xunit;

namespace Api.Tests.Features.People.RegisterPerson;

public class RegisterPersonTests
{
    [Fact]
    public async Task Should_Create_Person_And_Return_Id()
    {
        // Arrange
        var people = new List<Person>();
        var handler = new RegisterPersonHandler(people);
        var command = new RegisterPersonCommand("John Doe", 30);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        Assert.Single(people);
        Assert.Equal("John Doe", people[0].Name);
    }

    [Fact]
    public void Should_Validate_Command()
    {
        // Arrange
        var validator = new RegisterPersonValidator();

        // Act & Assert
        var emptyName = new RegisterPersonCommand("", 30);
        Assert.False(validator.Validate(emptyName).IsValid);

        var invalidAge = new RegisterPersonCommand("John", 0);
        Assert.False(validator.Validate(invalidAge).IsValid);

        var valid = new RegisterPersonCommand("John", 1);
        Assert.True(validator.Validate(valid).IsValid);
    }
}
