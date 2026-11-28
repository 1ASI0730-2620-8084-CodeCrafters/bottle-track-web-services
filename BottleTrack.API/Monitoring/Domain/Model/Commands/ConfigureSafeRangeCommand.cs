namespace BottleTrack.API.Monitoring.Domain.Model.Commands;

public class ConfigureSafeRangeCommand
{
    public Guid IotDeviceId { get; }
    public decimal SafeTemperatureMin { get; }
    public decimal SafeTemperatureMax { get; }
    public decimal ImpactThreshold { get; }

    public ConfigureSafeRangeCommand(Guid iotDeviceId, decimal safeTemperatureMin, decimal safeTemperatureMax,
        decimal impactThreshold)
    {
        IotDeviceId = iotDeviceId;
        SafeTemperatureMin = safeTemperatureMin;
        SafeTemperatureMax = safeTemperatureMax;
        ImpactThreshold = impactThreshold;
    }
}
