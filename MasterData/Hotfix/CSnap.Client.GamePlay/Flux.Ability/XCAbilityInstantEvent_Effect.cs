using System;
using System.Collections.Generic;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineEffectEvent))]
public class XCAbilityInstantEvent_Effect : XCAbilityInstantEvent
{
	public List<FXCAbilityEffectEventInfo> EffectInfo = new List<FXCAbilityEffectEventInfo>();

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityEffectEvent fAbilityEffectEvent = fae as FAbilityEffectEvent;
		EffectInfo.Clear();
		for (int i = 0; i < fAbilityEffectEvent.EffectInfo.Count; i++)
		{
			EffectInfo.Add(fAbilityEffectEvent.EffectInfo.get_Item(i));
		}
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		TimelineEffectEvent timelineEffectEvent = new TimelineEffectEvent
		{
			ExecuteFrame = range.Start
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
				IsFollowSocket = EffectInfo.get_Item(i).IsNeedFollowSocket
			};
			timelineEffectEvent.TimelineEffectEventInfos.Add(item);
		}
		return timelineEffectEvent;
	}
}
