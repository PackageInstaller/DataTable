using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class S2CPayloadInitDataReliableMsg : BaseReliableMsg
{
	public int TargetIndex_1 = -1;

	public int TargetIndex_2 = -1;

	public int BornIndex_1 = -1;

	public int BornIndex_2 = -1;

	public VersionList<float3> SplinePointList = new VersionList<float3>();

	public VersionList<float> SplineDisList = new VersionList<float>();

	public int SplinePointCount;

	public float CheckPointDis;

	public float InitMoveDis;

	public override void OnReset()
	{
		TargetIndex_1 = -1;
		TargetIndex_2 = -1;
		BornIndex_1 = -1;
		BornIndex_2 = -1;
		SplinePointList.Clear();
		SplineDisList.Clear();
		SplinePointCount = 0;
		CheckPointDis = 0f;
		InitMoveDis = 0f;
	}
}
