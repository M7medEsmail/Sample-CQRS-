using CQRS.Data;
using CQRS.Entity;
using CQRS.Queries;
using MediatR;

namespace CQRS.Handlers
{
    public class GetProductByIdHandler(FakeDataForProducts fakeDataForProducts) : IRequestHandler<GetProductByIdQuery, Product>
    {
        private readonly FakeDataForProducts _fakeDataForProducts =fakeDataForProducts;
        public async Task<Product> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
          return  await _fakeDataForProducts.GetProductById(request.id);
        }
    }
}
