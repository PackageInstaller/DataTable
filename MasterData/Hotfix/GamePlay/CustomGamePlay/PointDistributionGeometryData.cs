using CSnap.Math;

namespace CustomGamePlay;

public abstract class PointDistributionGeometryData
{
	public float3 Center;

	public float3 CenterForward;

	public uint OptionalCenterEntityId;

	public float3 AxisForward = float3.forward;

	public float3 AxisUp = float3.up;

	public float3 AxisRight = float3.right;

	public virtual void Reset()
	{
		Center = float3.zero;
		CenterForward = float3.forward;
	}
}
