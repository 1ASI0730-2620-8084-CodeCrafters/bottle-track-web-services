namespace BottleTrack.API.Incidents.Domain.Model.Commands;

public class CloseIncidentCommand
{
    public Guid IncidentId { get; }

    public CloseIncidentCommand(Guid incidentId)
    {
        IncidentId = incidentId;
    }
}
