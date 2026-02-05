using Api.Domain.Entities;
using FluentValidation;
using MediatR;

namespace Api.Features.People.UpdatePerson;

public record UpdatePersonCommand(Guid Id, string Name, int Age) : IRequest;

public class UpdatePersonValidator : AbstractValidator<UpdatePersonCommand>
{
    public UpdatePersonValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Age).GreaterThan(0);
    }
}

public class UpdatePersonHandler : IRequestHandler<UpdatePersonCommand>
{
    private readonly List<Person> _people;

    public UpdatePersonHandler(List<Person> people)
    {
        _people = people;
    }

    public Task Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
    {
        var person = _people.FirstOrDefault(p => p.Id == request.Id);
        
        if (person == null)
            throw new KeyNotFoundException($"Person with ID {request.Id} not found.");

        person.Update(request.Name, request.Age);
        return Task.CompletedTask;
    }
}
