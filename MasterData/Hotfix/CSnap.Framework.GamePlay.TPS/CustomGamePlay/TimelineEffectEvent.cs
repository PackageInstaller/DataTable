using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.EffectInstantEvent, typeof(LogicTimelineEffectTrack), 20)]
public class TimelineEffectEvent : LogicTimelineInstantEventBase
{
	public List<FTimelineEffectEventInfo> TimelineEffectEventInfos = new List<FTimelineEffectEventInfo>();

	protected override void OnInit(World world, LogicTimelineInstantEventArgs instantArgs)
	{
	}

	protected override LogicTimelineInstantEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineEffectEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineEffectEvent>();
		for (int i = 0; i < TimelineEffectEventInfos.Count; i++)
		{
			FTimelineEffectEventInfo item = TimelineEffectEventInfos.get_Item(i);
			oneObject.TimelineEffectEventInfos.Add(item);
		}
		return oneObject;
	}

	protected override void OnExecute(float curFrameIndex)
	{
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
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Ability
			};
			Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
			IBasePawnActor entityActor = OwnerWorld.GetEntityActor<IBasePawnActor>(entity);
			if (entityActor != null)
			{
				if (fTimelineEffectEventInfo.EffectID != 0)
				{
					oneObject.SocketName = fTimelineEffectEventInfo.SocketName;
					oneObject.BiasPosition = new float3(fTimelineEffectEventInfo.PositionBiasX, fTimelineEffectEventInfo.PositionBiasY, fTimelineEffectEventInfo.PositionBiasZ);
					oneObject.IsNeedParentSocket = fTimelineEffectEventInfo.IsFollowSocket;
					entityActor.AttachEffectTo(oneObject);
				}
			}
			else
			{
				VFXUtils.SpawnAsyncVFX(OwnerWorld, oneObject);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		TimelineEffectEventInfos.Clear();
	}
}
