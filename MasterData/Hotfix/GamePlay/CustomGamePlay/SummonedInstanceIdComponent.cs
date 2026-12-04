using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.InitRep, true)]
public class SummonedInstanceIdComponent : BaseComponent
{
	public int InstanceId;

	public uint SummonerEntityId;

	public bool MoveBindOther;

	public uint MoveBindOtherId;

	public override void OnReset()
	{
		InstanceId = 0;
		SummonerEntityId = 0u;
		MoveBindOther = false;
		MoveBindOtherId = 0u;
	}
}
