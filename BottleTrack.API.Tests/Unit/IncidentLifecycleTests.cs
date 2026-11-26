using BottleTrack.API.Incidents.Domain.Model.Aggregates;
using BottleTrack.API.Incidents.Domain.Model.ValueObjects;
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
}
