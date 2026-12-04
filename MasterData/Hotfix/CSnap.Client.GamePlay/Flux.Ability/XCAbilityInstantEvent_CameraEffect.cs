using System;
using CustomGamePlay;
using UnityEngine;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineCameraEffectEvent))]
public class XCAbilityInstantEvent_CameraEffect : XCAbilityInstantEvent
{
	[Header("相机抖动效果名称")]
	public string CameraEffectName = "";

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityCameraEffectEvent fAbilityCameraEffectEvent = fae as FAbilityCameraEffectEvent;
		CameraEffectName = fAbilityCameraEffectEvent.CameraEffectName;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineCameraEffectEvent
		{
			ExecuteFrame = Start,
			CameraEffectName = CameraEffectName
		};
	}
}
