using CSnap.Math;

namespace CustomGamePlay;

public class PointDistributionDataSector : PointDistributionGeometryData
{
	public float3 Forward;

	public float Radius;

	public float Degrees;

	public float3 Normal;

	public override void Reset()
	{
		base.Reset();
		Forward = float3.forward;
		Radius = 0f;
		Degrees = 0f;
		Normal = float3.up;
	}
}
