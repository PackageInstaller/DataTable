using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CullEntityTimeScaleData : SkillBehaviorData
{
	public TimeScalePriority timeScalePriority;

	public bool runOnServer;

	public MyCurve animationCurve;

	public float duration;

	public ECampTypeFilter campTypeFilter = ECampTypeFilter.Monster;

	[NonSerialized]
	public EEntityTypeFilter entityTypeFilter = EEntityTypeFilter.Alive;

	public bool ignoreCameraTimeScale;

	public bool ignoreSelfTimeScale;

	public long entityFilter;

	public override Type runtimeType => typeof(CullEntityTimeScaleBehavior);

	public override bool runOnRemote => false;
}
