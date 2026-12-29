using SampleQuartzDashboard.Core.Customers;
using SampleQuartzDashboard.Core.Customers.Models;
using SampleQuartzDashboard.SharedKernel;
using MediatR;
using Microsoft.Extensions.Logging;

namespace SampleQuartzDashboard.Application.Customers.Add;

internal class CustomerAddRequestHandler(
	ILogger<CustomerAddRequestHandler> logger,
	TimeProvider timeProvider,
	ISequentialGuidGenerator sequentialGuidGenerator,
	ICustomerRepository customerRepository) : IRequestHandler<CustomerAddRequest>
{
	public Task Handle(CustomerAddRequest request, CancellationToken cancellationToken)
	{
		logger.LogInformation("Time:{timeAt} - Activity:{activity}", timeProvider.GetUtcNow(), nameof(Handle));

		return customerRepository.AddAsync(
			parameter: new CustomerAddParameter(
				Name: request.Name,
				Order: sequentialGuidGenerator.NewId().ToString()),
			cancellationToken: cancellationToken);
	}
}