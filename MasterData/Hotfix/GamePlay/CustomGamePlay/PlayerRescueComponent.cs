using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PlayerRescueComponent : BaseComponent
{
	public uint PlayerEntityId;

	public uint RescuedNum;

	public uint SelfRescuedIconNum;

	public uint NextRescuedNeedIconNum;

	[DontSerialize]
	public uint NextRescuedAddExpNum;

	public override void OnReset()
	{
		PlayerEntityId = 0u;
		RescuedNum = 0u;
		SelfRescuedIconNum = 0u;
		NextRescuedNeedIconNum = 0u;
		NextRescuedAddExpNum = 0u;
	}
}
