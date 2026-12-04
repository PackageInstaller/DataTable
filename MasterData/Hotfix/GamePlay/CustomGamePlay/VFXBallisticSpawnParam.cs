using CSnap.Math;

namespace CustomGamePlay;

[PreallocateVFXParam(30)]
public class VFXBallisticSpawnParam : VFXBaseSpawnParam
{
	public float3 EndPosition;

	public float3 DirectionUnscaled => EndPosition - Position;

	public float3 DirectionScaled => math.normalizesafe(EndPosition - Position);
}
