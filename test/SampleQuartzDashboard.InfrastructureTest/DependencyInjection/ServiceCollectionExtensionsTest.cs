using SampleQuartzDashboard.Core.Customers;
using SampleQuartzDashboard.Infrastructure;
using SampleQuartzDashboard.Infrastructure.Customers;
using SampleQuartzDashboard.Infrastructure.QuartzJob;
using SampleQuartzDashboard.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;

namespace SampleQuartzDashboard.InfrastructureTest.DependencyInjection;

public class ServiceCollectionExtensionsTest
{
	[Fact]
	public void AddInfrastructure_RegistersTheImplementations()
	{
		using var provider = new ServiceCollection()
			.AddSingleton(TimeProvider.System)
			.AddInfrastructure((_, options) => options.UseInMemoryDatabase(nameof(ServiceCollectionExtensionsTest)))
			.BuildServiceProvider();
		using var scope = provider.CreateScope();

		Assert.IsType<CustomerRepository>(scope.ServiceProvider.GetRequiredService<ICustomerRepository>());
		Assert.IsType<SequentialGuidGenerator>(provider.GetRequiredService<ISequentialGuidGenerator>());
		Assert.IsType<QuartzJobFactory>(provider.GetRequiredService<IJobFactory>());
		Assert.IsType<StdSchedulerFactory>(provider.GetRequiredService<ISchedulerFactory>());
	}
}
