using SampleQuartzDashboard.Infrastructure;

namespace SampleQuartzDashboard.InfrastructureTest;

public class SequentialGuidGeneratorTest
{
	[Fact]
	public void NewId()
	{
		var sut = new SequentialGuidGenerator();

		var actual = sut.NewId();

		Assert.NotNull(actual);
	}
}