using baseApp.src.modules.Provider.Domain.valueObject;

namespace baseApp.src.modules.Provider.Domain.Aggregate;

public class Provider
{
    public ProviderId Id { get; private set; }
    public ProviderName Name { get; private set; }

    private Provider(ProviderId id, ProviderName name)
    {
        Id = id;
        Name = name;
    }

    public static Provider Create(string id, string name)
    {
        return new Provider(
            ProviderId.Create(id),
            ProviderName.Create(name)
        );
    }
}