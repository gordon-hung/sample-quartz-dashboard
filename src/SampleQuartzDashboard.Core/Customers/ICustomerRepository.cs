using SampleQuartzDashboard.Core.Customers.Models;

namespace SampleQuartzDashboard.Core.Customers;

public interface ICustomerRepository
{
	Task AddAsync(CustomerAddParameter parameter, CancellationToken cancellationToken = default);
}