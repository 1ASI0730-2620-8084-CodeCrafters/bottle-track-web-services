using System.ComponentModel.DataAnnotations;

namespace BottleTrack.API.Monitoring.Interfaces.Rest.Resources;

public class ConfigureSafeRangeResource
{
    [Required]
    public decimal SafeTemperatureMin { get; set; }

    [Required]
    public decimal SafeTemperatureMax { get; set; }

    [Required]
    public decimal ImpactThreshold { get; set; }
}
