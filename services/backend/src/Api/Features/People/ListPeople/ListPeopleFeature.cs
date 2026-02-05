using Api.Domain.Entities;
using Api.Features.People.GetPerson;
using MediatR;

namespace Api.Features.People.ListPeople;

public record ListPeopleQuery : IRequest<List<GetPersonResponse>>;
// Reusing GetPersonResponse for simplicity in this prototype

public class ListPeopleHandler : IRequestHandler<ListPeopleQuery, List<GetPersonResponse>>
{
    private readonly List<Person> _people;

    public ListPeopleHandler(List<Person> people)
    {
        _people = people;
    }

    public Task<List<GetPersonResponse>> Handle(ListPeopleQuery request, CancellationToken cancellationToken)
    {
        var response = _people.Select(p => new GetPersonResponse(
            p.Id,
            p.Name,
            p.Age,
            p.Status.ToString()
        )).ToList();

        return Task.FromResult(response);
    }
}
