using CSnap.Math;

namespace CustomGamePlay;

public struct NotPhyHitResult
{
	public float3 HitLocation;

	public float3 HitNormal;

	public float Distance;

	public bool HadInitialOverlap()
	{
		return Distance <= 0f;
	}

	public void Reset()
	{
		HitLocation = float3.zero;
		HitNormal = float3.zero;
		Distance = 0f;
	}
}
