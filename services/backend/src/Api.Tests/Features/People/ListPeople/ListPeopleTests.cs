using Api.Domain.Entities;
using Api.Features.People.ListPeople;
using Xunit;

namespace Api.Tests.Features.People.ListPeople;

public class ListPeopleTests
{
    [Fact]
    public async Task Should_Return_List()
    {
        // Arrange
        var people = new List<Person> 
        { 
            new Person("John", 30),
            new Person("Jane", 25)
        };
        var handler = new ListPeopleHandler(people);

        // Act
        var result = await handler.Handle(new ListPeopleQuery(), CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
    }
}
