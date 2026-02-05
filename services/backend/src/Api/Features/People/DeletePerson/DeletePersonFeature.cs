using Api.Domain.Entities;
using MediatR;

namespace Api.Features.People.DeletePerson;

public record DeletePersonCommand(Guid Id) : IRequest;

public class DeletePersonHandler : IRequestHandler<DeletePersonCommand>
{
    private readonly List<Person> _people;

    public DeletePersonHandler(List<Person> people)
    {
        _people = people;
    }

    public Task Handle(DeletePersonCommand request, CancellationToken cancellationToken)
    {
        var person = _people.FirstOrDefault(p => p.Id == request.Id);
        
        if (person == null)
            throw new KeyNotFoundException($"Person with ID {request.Id} not found.");

        _people.Remove(person);
        return Task.CompletedTask;
    }
}
