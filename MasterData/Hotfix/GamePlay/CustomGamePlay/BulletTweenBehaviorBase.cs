using CSnap.Math;

namespace CustomGamePlay;

public abstract class BulletTweenBehaviorBase : BulletBehaviorBase
{
	public abstract float3 DoTween(out float3 notChangeDirectionDelta);

	public virtual BulletDataComponent.BulletState GetExecuteState()
	{
		return BulletDataComponent.BulletState.Normal;
	}
}
