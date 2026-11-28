namespace BottleTrack.API.Operations.Domain.Model.Queries;

public class GetTransportOperationsByDeliveryPointIdQuery
{
    public Guid DeliveryPointId { get; }

    public GetTransportOperationsByDeliveryPointIdQuery(Guid deliveryPointId)
    {
        DeliveryPointId = deliveryPointId;
    }
}
