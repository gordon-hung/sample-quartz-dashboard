using SampleQuartzDashboard.Core.Customers;
using SampleQuartzDashboard.Core.Customers.Models;
using SampleQuartzDashboard.Infrastructure.Entities;

namespace SampleQuartzDashboard.Infrastructure.Customers;

internal class CustomerRepository(
	EasyDbContext context,
	TimeProvider timeProvider) : ICustomerRepository
{
	public async Task AddAsync(CustomerAddParameter parameter, CancellationToken cancellationToken = default)
	{
		var entity = new Entities.Models.Customer
		{
			Name = parameter.Name,
			Order = parameter.Order,
			CreatedAt = timeProvider.GetUtcNow()
		};

		await context.Customers.AddAsync(entity, cancellationToken).ConfigureAwait(false);
		await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
}