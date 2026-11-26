using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TimelineBehaviorData : SkillBehaviorData
{
	public bool cameraSmooth;

	public float crossFadeTime;

	public float defaultX;

	public float defaultY;

	public float defaultDistance;

	public bool resetWhenEnd;

	public bool followParent;

	public string timelinePath;

	public int showUI = -1;

	public override Type runtimeType => typeof(TimelineBehavior);

	public override Type runtimeRemoteType => typeof(RemoteTimelineBehavior);

	public override bool runOnRemote => true;
}
