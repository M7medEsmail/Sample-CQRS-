using CQRS.Data;
using CQRS.Entity;
using CQRS.Queries;
using MediatR;

namespace CQRS.Handlers
{
    public class GetProductsHandler(FakeDataForProducts fakeDataForProducts) : IRequestHandler<GetAllProductQuery, IEnumerable<Product>>
    {
        private readonly FakeDataForProducts _fakeDataForProducts = fakeDataForProducts;
        public async Task<IEnumerable<Product>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
             return await _fakeDataForProducts.GetAllProducts();    
        }
    }
}
