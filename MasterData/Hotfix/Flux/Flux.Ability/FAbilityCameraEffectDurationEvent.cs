using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/CameraEffect(持续型)", typeof(FAbilityCameraEffectDurationTrack))]
public class FAbilityCameraEffectDurationEvent : FAbilityDurationEvent
{
	[Header("相机效果的名称")]
	public string CameraEffectName = "";

	public override string Text => CameraEffectName;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineCameraEffectDurationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			CameraEffectName = CameraEffectName
		};
	}
}
