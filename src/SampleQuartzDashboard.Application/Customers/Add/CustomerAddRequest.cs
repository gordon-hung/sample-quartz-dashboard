using MediatR;

namespace SampleQuartzDashboard.Application.Customers.Add;

public record CustomerAddRequest(
    string Name) : IRequest;