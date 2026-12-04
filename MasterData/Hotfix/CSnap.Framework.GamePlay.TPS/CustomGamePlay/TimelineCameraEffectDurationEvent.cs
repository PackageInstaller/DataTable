using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.CameraEffectInstantEvent, typeof(LogicTimelineCameraEffectDurationTrack), 10)]
public class TimelineCameraEffectDurationEvent : LogicTimelineDurationEventBase
{
	public string CameraEffectName = "";

	protected override void OnInit(World world, LogicTimelineDurationEventArgs initArgs)
	{
	}

	protected override void OnTrigger(float curFrameIndex)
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

	protected override void OnFinish()
	{
		base.OnFinish();
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity == null || CameraEffectName == "")
		{
			return;
		}
		if (CameraUtil.IsCameraOwnerEntity(OwnerWorld, OwnerEntityID))
		{
			CameraUtil.RemoveCameraEffect(entity, CameraEffectName);
		}
		else if (PawnUtil.CheckEntityType(entity, GameTagEnumExtend.MonsterTag))
		{
			uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(OwnerWorld);
			Entity entity2 = OwnerWorld.GetEntity(cameraOwnerEntityID);
			if (entity2 != null)
			{
				CameraUtil.RemoveCameraEffect(entity2, CameraEffectName);
			}
		}
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineCameraEffectDurationEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineCameraEffectDurationEvent>();
		oneObject.CameraEffectName = CameraEffectName;
		return oneObject;
	}

	public override void OnReset()
	{
		base.OnReset();
		CameraEffectName = string.Empty;
	}
}
