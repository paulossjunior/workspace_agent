using Api.Domain.Entities;
using MediatR;

namespace Api.Features.People.ApprovePerson;

public record ApprovePersonCommand(Guid Id) : IRequest;

public class ApprovePersonHandler : IRequestHandler<ApprovePersonCommand>
{
    private readonly List<Person> _people; // Simulating DB for prototype

    public ApprovePersonHandler(List<Person> people)
    {
        _people = people;
    }

    public Task Handle(ApprovePersonCommand request, CancellationToken cancellationToken)
    {
        var person = _people.FirstOrDefault(p => p.Id == request.Id);
        if (person == null)
        {
            throw new KeyNotFoundException($"Person with ID {request.Id} not found.");
        }

        person.Approve();
        return Task.CompletedTask;
    }
}
