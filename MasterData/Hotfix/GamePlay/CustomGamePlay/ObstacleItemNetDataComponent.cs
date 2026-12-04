using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class ObstacleItemNetDataComponent : BaseComponent
{
	public float3 Position;

	public quaternion Rotation;

	public int ObstacleItemId;

	public uint CasterEntityId;

	public uint OwnerEntityId;

	public uint TeamId;

	public uint Camp;

	public float LeftTime;

	public uint FollowEntityId;

	public override void OnReset()
	{
		Position = float3.zero;
		Rotation = quaternion.identity;
		ObstacleItemId = 0;
		CasterEntityId = 0u;
		OwnerEntityId = 0u;
		TeamId = 0u;
		Camp = 0u;
		LeftTime = 0f;
		FollowEntityId = 0u;
	}
}
