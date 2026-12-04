using System.Collections.Generic;
using CustomGamePlay;
using Flux.AbilityTrack;

namespace Flux.Ability;

[FEvent("Ability/(角色)特效持续型", typeof(FAbilityEffectDurationTrack))]
public class FAbilityEffectDurationEvent : FAbilityDurationEvent
{
	public List<FXCAbilityEffectEventInfo> EffectInfo = new List<FXCAbilityEffectEventInfo>();

	public override string Text
	{
		get
		{
			if (EffectInfo.Count <= 0)
			{
				return string.Empty;
			}
			return EffectInfo.get_Item(0).EffectID.ToString();
		}
	}

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		TimelineEffectDurationEvent timelineEffectDurationEvent = new TimelineEffectDurationEvent
		{
			StartFrame = Start,
			EndFrame = End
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
