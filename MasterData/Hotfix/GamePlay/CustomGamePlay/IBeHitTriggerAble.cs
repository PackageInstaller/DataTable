using CSnap.Core;

namespace CustomGamePlay;

public interface IBeHitTriggerAble
{
	void OnHit(World world, ImpactInfo impactInfo);
}
