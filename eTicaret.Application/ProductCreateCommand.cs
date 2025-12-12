

using ACY.Mediatr;

namespace eTicaret.Application;

public sealed record ProductCreateCommand(
    string Name,
    decimal Price
) : IRequest;
internal sealed class ProductCreateCommandHandler : IRequestHanler<ProductCreateCommand>
{
   
   public async Task Handle(ProductCreateCommand request, CancellationToken cancellationToken)
    {
       await Task.CompletedTask;
    }
}