using CSnap.Math;

namespace CustomGamePlay;

public class PointDistributionDataRectangle : PointDistributionGeometryData
{
	public float3 Forward;

	public float Width;

	public float Height;

	public float3 Normal;

	public override void Reset()
	{
		base.Reset();
		Forward = float3.forward;
		Width = 0f;
		Height = 0f;
		Normal = float3.up;
	}
}
