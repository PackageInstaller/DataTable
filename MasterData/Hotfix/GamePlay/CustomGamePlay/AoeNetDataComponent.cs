using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class AoeNetDataComponent : BaseComponent
{
	public float3 Position;

	public float3 LastFramePosition;

	public float3 ForwardVector;

	public quaternion Rotation;

	public float Radius;

	public int AoeId;

	public VersionList<uint> InRangeEntityId = new VersionList<uint>();

	public VersionList<uint> CreateRangeEntityId = new VersionList<uint>();

	public uint FollowEntityId;

	public float3 FollowBias = float3.zero;

	public uint OwnerEntityId;

	public int OwnerTeamId;

	public BDSource BDSource;

	public override void OnReset()
	{
		Position = float3.zero;
		LastFramePosition = float3.zero;
		Rotation = quaternion.identity;
		Radius = 0f;
		AoeId = 0;
		FollowEntityId = 0u;
		FollowBias = float3.zero;
		OwnerEntityId = 0u;
		OwnerTeamId = 0;
		BDSource = default;
		InRangeEntityId.Clear();
		CreateRangeEntityId.Clear();
	}
}
