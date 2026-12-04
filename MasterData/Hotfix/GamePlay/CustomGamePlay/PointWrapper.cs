using CSnap.Math;

namespace CustomGamePlay;

public struct PointWrapper
{
	public float3 GeometryCenter;

	public float3 Relativelocation;

	public float3 Direction;

	public uint OptionalCenterTargetEntityId;

	public int OptionalRow;

	public int OptionalColumn;

	public float3 WorldPosition => GeometryCenter + Relativelocation;

	public float RelativeDistanceSq => math.lengthsq(Relativelocation);
}
