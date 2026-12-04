using System;
using System.Collections.Generic;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineEffectDurationEvent))]
public class XCAbilityDurationEvent_EffectDuration : XCAbilityDurationEvent
{
	public List<FXCAbilityEffectEventInfo> EffectInfo = new List<FXCAbilityEffectEventInfo>();

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityEffectDurationEvent fAbilityEffectDurationEvent = fae as FAbilityEffectDurationEvent;
		EffectInfo.Clear();
		for (int i = 0; i < fAbilityEffectDurationEvent.EffectInfo.Count; i++)
		{
			EffectInfo.Add(fAbilityEffectDurationEvent.EffectInfo.get_Item(i));
		}
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		TimelineEffectDurationEvent timelineEffectDurationEvent = new TimelineEffectDurationEvent
		{
			StartFrame = range.Start,
			EndFrame = range.End
		};
		for (int i = 0; i < EffectInfo.Count; i++)
		{
			FTimelineEffectEventInfo item = new FTimelineEffectEventInfo
			{
				EffectID = EffectInfo.get_Item(i).EffectID,
				EffectScaleX = EffectInfo.get_Item(i).EffectScale.x,
				EffectScaleY = EffectInfo.get_Item(i).EffectScale.y,
				EffectScaleZ = EffectInfo.get_Item(i).EffectScale.z,
				PositionBiasX = EffectInfo.get_Item(i).PositionBias.x,
				PositionBiasY = EffectInfo.get_Item(i).PositionBias.y,
				PositionBiasZ = EffectInfo.get_Item(i).PositionBias.z,
				RotationX = EffectInfo.get_Item(i).Rotation.x,
				RotationY = EffectInfo.get_Item(i).Rotation.y,
				RotationZ = EffectInfo.get_Item(i).Rotation.z,
				SocketName = EffectInfo.get_Item(i).SocketName,
				IsFollowSocket = EffectInfo.get_Item(i).IsNeedFollowSocket,
				ManuallyRecycle = EffectInfo.get_Item(i).ManuallyRecycle
			};
			timelineEffectDurationEvent.TimelineEffectEventInfos.Add(item);
		}
		return timelineEffectDurationEvent;
	}
}
