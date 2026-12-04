using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class SendCreateObstacleItemInfoReliable : BaseReliableMsg
{
	public float3 spawnPosition;

	public quaternion spawnRotation;

	public uint casterId;

	public uint ownerId;

	public int ObstacleItemId;

	public int RankFactorThousand;

	public override void OnReset()
	{
		spawnPosition = float3.zero;
		spawnRotation = quaternion.identity;
		casterId = 0u;
		ownerId = 0u;
		ObstacleItemId = 0;
		RankFactorThousand = 0;
	}
}
