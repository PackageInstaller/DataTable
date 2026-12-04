using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;

public interface IBulletActor : IEntityActor
{
	void PlayDecalEffect(ImpactInfo impactInfo);

	void PlayHitEffect(ImpactInfo impactInfo);

	void PlayHitAndDecalEffectOptional(ImpactInfo impactInfo);

	void OnLogicEntityDestroy(float3 position);
}
