using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TimelineBehaviorV2Data : SkillBehaviorData
{
	public float crossFadeTime;

	public string timelinePath;

	public int showUI = -1;

	public override Type runtimeType => typeof(TimelineBehaviorV2);

	public override Type runtimeRemoteType => typeof(RemoteTimelineBehaviorV2);

	public override bool runOnRemote => true;
}
