using BottleTrack.API.Operations.Domain.Model.Aggregates;
using BottleTrack.API.Operations.Domain.Model.Entities;
using BottleTrack.API.Operations.Domain.Model.ValueObjects;
using BottleTrack.API.Operations.Interfaces.Rest.Resources;

namespace BottleTrack.API.Operations.Interfaces.Rest.Transform;

public static class DeliveryAssembler
{
    public static DeliveryResource ToResource(TransportOperation operation, DeliveryStop stop)
    {
        DeliveryResource resource = new DeliveryResource();
        resource.Id = stop.Id;
        resource.TransportOperationId = operation.Id;
        resource.OperationCode = operation.Code;
        resource.OperationStatus = operation.Status;
        resource.ScheduledDate = operation.ScheduledDate;
        resource.SequenceNumber = stop.SequenceNumber;
        resource.PendingStopsBefore = operation.DeliveryStops.Count(other =>
            other.SequenceNumber < stop.SequenceNumber && other.Status == DeliveryStopStatus.Pending);
        resource.PlannedQuantity = stop.PlannedQuantity;
        resource.DeliveredQuantity = stop.DeliveredQuantity;
        resource.Status = stop.Status;
        resource.FailureReason = stop.FailureReason;
        resource.ConfirmedAt = stop.ConfirmedAt;
        return resource;
    }
}
