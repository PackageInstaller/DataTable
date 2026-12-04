using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class MinionContextComponent : BaseComponent
{
	public uint MasterId;

	public BDSource BDSource;

	public override void OnReset()
	{
		MasterId = 0u;
		BDSource = default;
	}
}
