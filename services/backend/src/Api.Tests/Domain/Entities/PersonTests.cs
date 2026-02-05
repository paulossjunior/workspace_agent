using Api.Domain.Entities;
using Xunit;

namespace Api.Tests.Domain.Entities;

public class PersonTests
{
    [Fact]
    public void Should_Register_With_InApproval_Status()
    {
        // Arrange & Act
        var person = new Person("John Doe", 30);

        // Assert
        Assert.NotEqual(Guid.Empty, person.Id);
        Assert.Equal("John Doe", person.Name);
        Assert.Equal(30, person.Age);
        Assert.Equal(PersonStatus.InApproval, person.Status);
    }

    [Fact]
    public void Should_Update_Details()
    {
        // Arrange
        var person = new Person("John Doe", 30);

        // Act
        person.Update("Jane Doe", 31);

        // Assert
        Assert.Equal("Jane Doe", person.Name);
        Assert.Equal(31, person.Age);
    }

    [Fact]
    public void Should_Approve_When_InApproval()
    {
        // Arrange
        var person = new Person("John Doe", 30);

        // Act
        person.Approve();

        // Assert
        Assert.Equal(PersonStatus.Approved, person.Status);
    }

    [Fact]
    public void Should_Throw_When_Approving_AlreadyApproved()
    {
        // Arrange
        var person = new Person("John Doe", 30);
        person.Approve();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => person.Approve());
    }
}
