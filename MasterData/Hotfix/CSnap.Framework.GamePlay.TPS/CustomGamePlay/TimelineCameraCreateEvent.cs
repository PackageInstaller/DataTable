using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.CameraCreateDurationEvent, typeof(LogicTimelineCameraCreateTrack), 10)]
public class TimelineCameraCreateEvent : LogicTimelineDurationEventBase
{
	public CameraSpawnParam SpawnParam;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
		base.OnInit(world, durationEventArgs);
	}

	protected override LogicTimelineDurationEventBase OnCopyLogicTimelineEventBase()
	{
		TimelineCameraCreateEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineCameraCreateEvent>();
		oneObject.SpawnParam = SpawnParam;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		CameraUtil.CreateTimelineCamera(OwnerWorld, SpawnParam, entity);
	}

	protected override void OnFinish()
	{
		base.OnFinish();
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		CameraUtil.DestroyTimelineCamera(OwnerWorld, SpawnParam, entity);
	}

	public override void OnReset()
	{
		base.OnReset();
		SpawnParam = default;
	}
}
