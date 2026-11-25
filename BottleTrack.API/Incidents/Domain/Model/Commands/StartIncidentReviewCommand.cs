namespace BottleTrack.API.Incidents.Domain.Model.Commands;

public class StartIncidentReviewCommand
{
    public Guid IncidentId { get; }

    public StartIncidentReviewCommand(Guid incidentId)
    {
        IncidentId = incidentId;
    }
}
