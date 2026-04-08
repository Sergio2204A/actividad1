using System;

namespace baseApp.Src.Shared.contrast;

public interface IUnitOfWork
{
    Task <int> SaveChangesAsync (CancellationToken cancellationToken - default);
}
