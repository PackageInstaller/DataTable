using CSnap.Math;

namespace CustomGamePlay;

public struct VaultMoveTargetInfo
{
	public ObstacleHeight ObstacleType;

	public VaultMoveType VaultMoveType;

	public float3 StartPoint;

	public float3 EdgePoint;

	public float3 VisualEdgePoint;

	public float3 EndPoint;

	public void Reset()
	{
		ObstacleType = ObstacleHeight.Low;
		VaultMoveType = VaultMoveType.VaultMove;
		StartPoint = (EdgePoint = (VisualEdgePoint = (EndPoint = float3.zero)));
	}
}
