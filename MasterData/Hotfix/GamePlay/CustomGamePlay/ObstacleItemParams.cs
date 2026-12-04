using CSnap.Math;

namespace CustomGamePlay;

public struct ObstacleItemParams
{
	public int ObstacleItemId;

	public uint CasterId;

	public uint OwnerId;

	public BDSource BDSource;

	public int RankFactorThousand;

	public float3 spawnPosition;

	public quaternion spawnRotation;

	public int DebugIntParams1;

	public int DebugIntParams2;

	public override string ToString()
	{
		return $"[ObstacleItemParams]: [ObstacleItemId:{ObstacleItemId}] | [CasterId:{CasterId}] | [OwnerId:{OwnerId}] --|--  [DebugIntParams1:{DebugIntParams1}] | [DebugIntParams2:{DebugIntParams2}] ]";
	}

	public void OnReset()
	{
		CasterId = 0u;
		OwnerId = 0u;
		BDSource = default;
		RankFactorThousand = 0;
		spawnPosition = float3.zero;
		spawnRotation = quaternion.identity;
		DebugIntParams1 = 0;
		DebugIntParams2 = 0;
	}
}
