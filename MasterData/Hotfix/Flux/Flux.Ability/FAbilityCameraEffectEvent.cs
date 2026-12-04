using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/CameraEffect(触发型)", typeof(FAbilityCameraEffectTrack))]
public class FAbilityCameraEffectEvent : FAbilityInstantEvent
{
	[Header("相机效果的名称")]
	public string CameraEffectName = "";

	public override string Text => CameraEffectName;

	public override LogicTimelineInstantEventBase GetLogicTimelineEvent()
	{
		return new TimelineCameraEffectEvent
		{
			ExecuteFrame = Start,
			CameraEffectName = CameraEffectName
		};
	}
}
