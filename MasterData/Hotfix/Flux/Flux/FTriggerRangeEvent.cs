namespace Flux;

[FEvent("GamoObject/TriggerRangeEvent", typeof(FTriggerRangeTrack))]
public class FTriggerRangeEvent : FEvent
{
	public CubeRange cubeRange;

	public FTriggerInfo TriggerInfo;
}
