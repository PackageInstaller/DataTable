using CSnap.Math;

namespace CustomGamePlay;

public class PointDistributionDataCircle : PointDistributionGeometryData
{
	public float3 Normal;

	public float Radius;

	public override void Reset()
	{
		base.Reset();
		Normal = float3.up;
		Radius = 0f;
	}
}
