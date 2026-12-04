using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class ObstacleItemDataInfo : IResetable
{
	public uint CasterId;

	public uint OwnerId;

	public int OwnerTeamId;

	public float Duration;

	public float3 Position;

	public float3 LastFramePosition;

	public quaternion Rotation;

	public quaternion LastFrameRotation;

	public float3 Size;

	public RankFactor RankFactor;

	public int ObstacleItemId;

	public bool bIsNeedForceRemove;

	public uint FollowTarget;

	public float3 FollowOffset;

	public BDSource BDSource;

	public void Reset()
	{
		CasterId = 0u;
		OwnerId = 0u;
		OwnerTeamId = 0;
		Duration = 0f;
		Position = float3.zero;
		Size = float3.zero;
		Rotation = quaternion.identity;
		ObstacleItemId = 0;
		bIsNeedForceRemove = false;
		FollowTarget = 0u;
		FollowOffset = float3.zero;
		LastFramePosition = float3.zero;
		LastFrameRotation = quaternion.identity;
		RankFactor = RankFactor.Default;
		BDSource = default;
	}
}
