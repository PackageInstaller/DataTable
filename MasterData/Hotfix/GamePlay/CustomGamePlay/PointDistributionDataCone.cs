using CSnap.Math;

namespace CustomGamePlay;

public class PointDistributionDataCone : PointDistributionGeometryData
{
	public float3 ConeAxis;

	public float Radius;

	public float Height;

	public override void Reset()
	{
		base.Reset();
		ConeAxis = float3.forward;
		Radius = 0f;
		Height = 0f;
	}
}
