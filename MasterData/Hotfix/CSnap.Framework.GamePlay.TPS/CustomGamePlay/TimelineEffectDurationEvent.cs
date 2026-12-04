using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.EffectDurationEvent, typeof(LogicTimelineEffectDurationTrack), 10)]
public class TimelineEffectDurationEvent : LogicTimelineDurationEventBase
{
	public List<FTimelineEffectEventInfo> TimelineEffectEventInfos = new List<FTimelineEffectEventInfo>();

	public List<long> vfxInfoList = new List<long>();

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineEffectDurationEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineEffectDurationEvent>();
		for (int i = 0; i < TimelineEffectEventInfos.Count; i++)
		{
			FTimelineEffectEventInfo item = TimelineEffectEventInfos.get_Item(i);
			oneObject.TimelineEffectEventInfos.Add(item);
		}
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		vfxInfoList.Clear();
		for (int i = 0; i < TimelineEffectEventInfos.Count; i++)
		{
			FTimelineEffectEventInfo fTimelineEffectEventInfo = TimelineEffectEventInfos.get_Item(i);
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.Position = float3.zero;
			oneObject.Rotation = new float3(fTimelineEffectEventInfo.RotationX, fTimelineEffectEventInfo.RotationY, fTimelineEffectEventInfo.RotationZ).ToQuaternion().ToQuaternion();
			oneObject.ReceiverEntityId = OwnerEntityID;
			oneObject.SpawnerEntityId = OwnerEntityID;
			oneObject.Scale = new float3(fTimelineEffectEventInfo.EffectScaleX, fTimelineEffectEventInfo.EffectScaleY, fTimelineEffectEventInfo.EffectScaleZ);
			oneObject.VFXIndexId = fTimelineEffectEventInfo.EffectID;
			oneObject.VFXTypeId = 0u;
			Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
			IBasePawnActor entityActor = OwnerWorld.GetEntityActor<IBasePawnActor>(entity);
			if (entityActor != null)
			{
				if (fTimelineEffectEventInfo.EffectID != 0)
				{
					oneObject.SocketName = fTimelineEffectEventInfo.SocketName;
					oneObject.BiasPosition = new float3(fTimelineEffectEventInfo.PositionBiasX, fTimelineEffectEventInfo.PositionBiasY, fTimelineEffectEventInfo.PositionBiasZ);
					oneObject.IsNeedParentSocket = fTimelineEffectEventInfo.IsFollowSocket;
					long item = entityActor.AttachEffectTo(oneObject);
					vfxInfoList.Add(item);
				}
			}
			else
			{
				long item2 = VFXUtils.SpawnAsyncVFX(OwnerWorld, oneObject);
				vfxInfoList.Add(item2);
			}
		}
	}

	protected override void OnFinish()
	{
		if (vfxInfoList.Count != TimelineEffectEventInfos.Count)
		{
			vfxInfoList.Clear();
			return;
		}
		for (int i = 0; i < TimelineEffectEventInfos.Count; i++)
		{
			if (!TimelineEffectEventInfos.get_Item(i).ManuallyRecycle)
			{
				long num = vfxInfoList.get_Item(i);
				if (num > 0)
				{
					VFXUtils.DeSpawnVFX(OwnerWorld, num);
				}
			}
		}
		vfxInfoList.Clear();
	}

	public override void OnReset()
	{
		base.OnReset();
		TimelineEffectEventInfos.Clear();
		for (int i = 0; i < TimelineEffectEventInfos.Count; i++)
		{
			if (!TimelineEffectEventInfos.get_Item(i).ManuallyRecycle)
			{
				long num = vfxInfoList.get_Item(i);
				if (num > 0)
				{
					VFXUtils.DeSpawnVFX(OwnerWorld, num);
				}
			}
		}
		vfxInfoList.Clear();
	}
}
