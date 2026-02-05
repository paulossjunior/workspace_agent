using Api.Domain.Entities;
using MediatR;

namespace Api.Features.People.GetPerson;

public record GetPersonQuery(Guid Id) : IRequest<GetPersonResponse>;

public record GetPersonResponse(Guid Id, string Name, int Age, string Status);

public class GetPersonHandler : IRequestHandler<GetPersonQuery, GetPersonResponse>
{
    private readonly List<Person> _people;

    public GetPersonHandler(List<Person> people)
    {
        _people = people;
    }

    public Task<GetPersonResponse> Handle(GetPersonQuery request, CancellationToken cancellationToken)
    {
        var person = _people.FirstOrDefault(p => p.Id == request.Id);
        
        if (person == null)
            return Task.FromResult<GetPersonResponse>(null);

        return Task.FromResult(new GetPersonResponse(
            person.Id,
            person.Name,
            person.Age,
            person.Status.ToString()
        ));
    }
}
