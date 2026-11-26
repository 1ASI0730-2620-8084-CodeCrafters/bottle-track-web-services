using BottleTrack.API.Incidents.Domain.Model.Aggregates;
using BottleTrack.API.Incidents.Domain.Model.ValueObjects;
using BottleTrack.API.Monitoring.Domain.Model.Aggregates;
using Xunit;

namespace BottleTrack.API.Tests.Unit;

public class IncidentLifecycleTests
{
    private static Incident ReportedIncident()
    {
        return Incident.Report("INC-00001", Guid.NewGuid(), null, Guid.NewGuid(), IncidentSource.FleetSupervisor,
            IncidentType.Delay, IncidentSeverity.Low, "Delay on route", null);
    }

    [Fact]
    public void IncidentFollowsReviewResolutionAndClosure()
    {
        Incident incident = ReportedIncident();

        Assert.True(incident.StartReview());
        Assert.True(incident.Resolve("Solved"));
        Assert.True(incident.Close());
        Assert.Equal(IncidentStatus.Closed, incident.Status);
    }

    [Fact]
    public void ReportedIncidentCannotBeResolvedOrClosed()
    {
        Incident incident = ReportedIncident();

        Assert.False(incident.Resolve("Solved"));
        Assert.False(incident.Close());
        Assert.Equal(IncidentStatus.Reported, incident.Status);
    }

    [Fact]
    public void SafeRangeRejectsMinimumAboveMaximum()
    {
        IotDevice device = IotDevice.Register("BT-1", null, 2, 8, 3);

        Assert.False(device.ConfigureSafeRange(9, 8, 3));
        Assert.True(device.ConfigureSafeRange(4, 10, 2));
        Assert.Equal(4, device.SafeTemperatureMin);
    }
}
