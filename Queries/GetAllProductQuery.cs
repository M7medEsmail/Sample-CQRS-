using CQRS.Entity;
using MediatR;

namespace CQRS.Queries
{
    public record GetAllProductQuery() :IRequest<IEnumerable<Product>>;


}
