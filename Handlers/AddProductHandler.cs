using CQRS.Commands;
using CQRS.Data;
using CQRS.Entity;
using MediatR;

namespace CQRS.Handlers
{
    public class AddProductHandler2(FakeDataForProducts fakeDataForProducts) : IRequestHandler<AddProductCommand, Product>
    {
        private readonly FakeDataForProducts _fakeDataForProducts = fakeDataForProducts;
        public async Task<Product> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            await _fakeDataForProducts.AddProduct(request.product);
            return request.product;
        }
    }
    public class AddProductHandler(FakeDataForProducts fakeDataForProducts) : IRequestHandler<AddProductCommand, Product>
    {
        private readonly FakeDataForProducts _fakeDataForProducts =fakeDataForProducts;
        public async Task<Product> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            await _fakeDataForProducts.AddProduct(request.product);
            return request.product;
        }
    }


}
