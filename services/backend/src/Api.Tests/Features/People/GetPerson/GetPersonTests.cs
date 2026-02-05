using Api.Domain.Entities;
using Api.Features.People.GetPerson;
using Xunit;

namespace Api.Tests.Features.People.GetPerson;

public class GetPersonTests
{
    [Fact]
    public async Task Should_Return_Dto_When_Found()
    {
        // Arrange
        var person = new Person("John", 30);
        var people = new List<Person> { person };
        var handler = new GetPersonHandler(people);

        // Act
        var result = await handler.Handle(new GetPersonQuery(person.Id), CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(person.Id, result.Id);
        Assert.Equal("John", result.Name);
    }

    [Fact]
    public async Task Should_Return_Null_When_Missing()
    {
        // Arrange
        var people = new List<Person>();
        var handler = new GetPersonHandler(people);

        // Act
        var result = await handler.Handle(new GetPersonQuery(Guid.NewGuid()), CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
}
