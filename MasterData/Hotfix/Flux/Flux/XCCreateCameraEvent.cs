using System;
using CustomGamePlay;

namespace Flux;

[Serializable]
public class XCCreateCameraEvent : XCEvent
{
	public CameraSpawnParam SpawnParam;

	public XCCreateCameraEvent(FCreateCameraEvent fEvent)
	{
		SpawnParam = fEvent.Param;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		CameraUtil.CreateTimelineCamera(skillOwner.OwnerWorld, SpawnParam, skillOwner.OwnerEntity);
	}

	public override void OnFinish()
	{
		base.OnFinish();
		CameraUtil.DestroyTimelineCamera(skillOwner.OwnerWorld, SpawnParam, skillOwner.OwnerEntity);
	}
}
