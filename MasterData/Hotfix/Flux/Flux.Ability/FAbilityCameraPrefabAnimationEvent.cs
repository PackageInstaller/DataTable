using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/Camera 后处理prefab播放", typeof(FAbilityCameraPrefabAnimationTrack))]
public class FAbilityCameraPrefabAnimationEvent : FAbilityDurationEvent
{
	public GameObject prefab;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineCameraPrefabAnimationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			prefabName = prefab.name
		};
	}
}
