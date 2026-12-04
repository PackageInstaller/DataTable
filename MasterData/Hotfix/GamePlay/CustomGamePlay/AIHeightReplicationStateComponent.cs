using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class AIHeightReplicationStateComponent : BaseComponent
{
	public override void OnReset()
	{
	}
}
