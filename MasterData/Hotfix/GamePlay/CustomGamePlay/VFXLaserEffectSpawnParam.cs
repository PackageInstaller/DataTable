using CSnap.Math;

namespace CustomGamePlay;

[PreallocateVFXParam(10)]
public class VFXLaserEffectSpawnParam : VFXBaseSpawnParam
{
	public float3 startPosition;

	public float3 endPosition;

	public override void Reset()
	{
		base.Reset();
	}
}
