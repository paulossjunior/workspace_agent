using Api.Domain.Entities;
using FluentValidation;
using MediatR;

namespace Api.Features.People.RegisterPerson;

public record RegisterPersonCommand(string Name, int Age) : IRequest<Guid>;

public class RegisterPersonValidator : AbstractValidator<RegisterPersonCommand>
{
    public RegisterPersonValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Age).GreaterThan(0);
    }
}

public class RegisterPersonHandler : IRequestHandler<RegisterPersonCommand, Guid>
{
    private readonly List<Person> _people; // Simulating DB for prototype

    public RegisterPersonHandler(List<Person> people)
    {
        _people = people;
    }

    public Task<Guid> Handle(RegisterPersonCommand request, CancellationToken cancellationToken)
    {
        var person = new Person(request.Name, request.Age);
        _people.Add(person);
        return Task.FromResult(person.Id);
    }
}
