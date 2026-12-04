using CSnap.Math;

namespace CustomGamePlay;

public struct ColliderBindFilterParamsExtend
{
	public float ScaleRatio = 1f;

	public float3 StartCheckPosition = float3.zero;

	public float3 StartCheckDirNormal = float3.zero;

	public float DirectionLen = 0f;

	public ColliderBindFilterParamsExtend()
	{
	}

	public override string ToString()
	{
		return $"[ColliderBindFilterParamsExtend]:StartCheckPosition:{StartCheckPosition},StartCheckDirNormal:{StartCheckDirNormal},DirectionLen:{DirectionLen},ScaleRatio:{ScaleRatio} ";
	}
}
