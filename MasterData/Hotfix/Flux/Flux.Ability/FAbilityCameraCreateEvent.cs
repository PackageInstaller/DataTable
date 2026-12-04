using CustomGamePlay;
using Flux.AbilityTrack;

namespace Flux.Ability;

[FEvent("Ability/(怪物)Camera Create ", typeof(FAbilityCameraCreateTrack))]
public class FAbilityCameraCreateEvent : FAbilityDurationEvent
{
	public CameraSpawnParam Param;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineCameraCreateEvent
		{
			StartFrame = Start,
			EndFrame = End,
			SpawnParam = Param
		};
	}
}
