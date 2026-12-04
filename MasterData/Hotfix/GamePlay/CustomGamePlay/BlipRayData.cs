using CSnap.Math;

namespace CustomGamePlay;

public struct BlipRayData(float3 position, float3 aimDirection)
{
	public float3 Position = position;

	public float3 AimDirection = aimDirection;
}
