using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.CameraEffectInstantEvent, typeof(LogicTimelineCameraEffectTrack), 10)]
public class TimelineCameraEffectEvent : LogicTimelineInstantEventBase
{
	public string CameraEffectName = "";

	protected override void OnInit(World world, LogicTimelineInstantEventArgs initArgs)
	{
	}

	protected override void OnExecute(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity == null || CameraEffectName == "")
		{
			return;
		}
		if (CameraUtil.IsCameraOwnerEntity(OwnerWorld, OwnerEntityID))
		{
			CameraUtil.AddCameraEffect(entity, CameraEffectName);
		}
		else if (PawnUtil.CheckEntityType(entity, GameTagEnumExtend.MonsterTag))
		{
			uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(OwnerWorld);
			Entity entity2 = OwnerWorld.GetEntity(cameraOwnerEntityID);
			if (entity2 != null)
			{
				CameraUtil.AddCameraEffect(entity2, CameraEffectName);
			}
		}
	}

	protected override LogicTimelineInstantEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineCameraEffectEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineCameraEffectEvent>();
		oneObject.CameraEffectName = CameraEffectName;
		return oneObject;
	}

	public override void OnReset()
	{
		base.OnReset();
		CameraEffectName = string.Empty;
	}
}
