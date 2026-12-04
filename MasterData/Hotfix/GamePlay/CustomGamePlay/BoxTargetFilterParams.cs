using CSnap.Math;

namespace CustomGamePlay;

public struct BoxTargetFilterParams
{
	public int LayerMask;

	public bool ColliderCheckType;

	public float3 startPosExtend;

	public float3 startPos;

	public float3 halfExtents;

	public int maxDistance;

	public float3 direction;

	public float3 extendDir;

	public float extendLen;

	public override string ToString()
	{
		return $"[BoxTargetFilterParams]:startPos -> {startPos},halfExtents -> {halfExtents},ColliderCheckType ->{ColliderCheckType},maxDistance -> {maxDistance},direction -> {direction},extendDir -> {extendDir},extendLen -> {extendLen},LayerMask->{LayerMask} ";
	}
}
