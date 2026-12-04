using CustomGamePlay;

namespace CSnap.Core;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class AINetDataComponent : BaseComponent
{
	public uint TeamGroupID;

	public ECamp Camp;

	public override void OnReset()
	{
		TeamGroupID = 253u;
		Camp = ECamp.Monster;
	}
}
