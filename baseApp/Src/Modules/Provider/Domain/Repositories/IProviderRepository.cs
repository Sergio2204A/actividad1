using baseApp.src.modules.Provider.Domain.Aggregate;
using baseApp.src.modules.Provider.Domain.ValueObject;


namespace baseApp.src.modules.Provider.Domain.Repositories;

public interface IProviderRepository
{
    Task AddAsync(Provider provider, CancellationToken cancellationToken = default);
    Task<Provider?> FindByIdAsync(ProviderId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Provider>> FindAllAsync(CancellationToken cancellationToken = default);
    Task UpdateAsync(Provider provider, CancellationToken cancellationToken = default);
    Task<bool> DeleteByIdAsync(ProviderId id, CancellationToken cancellationToken = default);
}