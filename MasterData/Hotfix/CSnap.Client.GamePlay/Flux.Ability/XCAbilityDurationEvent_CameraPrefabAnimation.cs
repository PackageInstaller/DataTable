using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineCameraPrefabAnimationEvent))]
public class XCAbilityDurationEvent_CameraPrefabAnimation : XCAbilityDurationEvent
{
	public string prefabName;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityCameraPrefabAnimationEvent fAbilityCameraPrefabAnimationEvent = fae as FAbilityCameraPrefabAnimationEvent;
		prefabName = fAbilityCameraPrefabAnimationEvent.prefab.name;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineCameraPrefabAnimationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			prefabName = prefabName
		};
	}
}
