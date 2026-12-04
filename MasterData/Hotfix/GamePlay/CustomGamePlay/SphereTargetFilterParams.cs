using CSnap.Math;

namespace CustomGamePlay;

public struct SphereTargetFilterParams
{
	public bool ColliderCheckType;

	public float radius;

	public float3 startPos;

	public float3 startPosExtend;

	public int maxDistance;

	public float3 extendDir;

	public float extendLen;

	public int LayerMask;

	public override string ToString()
	{
		return $"[SphereTargetFilterParams]:startPos -> {startPos},radius -> {radius},ColliderCheckType ->{ColliderCheckType},maxDistance -> {maxDistance},extendDir -> {extendDir},extendLen -> {extendLen},LayerMask->{LayerMask} ";
	}
}
