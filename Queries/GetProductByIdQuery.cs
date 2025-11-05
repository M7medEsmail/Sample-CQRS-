using CQRS.Entity;
using MediatR;

namespace CQRS.Queries
{
    public record GetProductByIdQuery(int id) : IRequest<Product>;
}
