using SampleQuartzDashboard.Core.Customers;
using SampleQuartzDashboard.Infrastructure;
using SampleQuartzDashboard.Infrastructure.Customers;
using SampleQuartzDashboard.Infrastructure.Entities;
using SampleQuartzDashboard.Infrastructure.QuartzJob;
using SampleQuartzDashboard.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddInfrastructure(
		this IServiceCollection services,
		Action<IServiceProvider, DbContextOptionsBuilder> DbContextOptions)
		=> services
		.AddDbContext<EasyDbContext>(DbContextOptions)
		.AddSingleton<ISequentialGuidGenerator, SequentialGuidGenerator>()
		.AddTransient<ICustomerRepository, CustomerRepository>()
		.AddQuartzInfrastructure();

	private static IServiceCollection AddQuartzInfrastructure(
		this IServiceCollection services)
		=> services.AddSingleton<IJobFactory, QuartzJobFactory>()
		.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();
}