using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.InitRep, true)]
public class MonsterInstanceIdComponent : BaseComponent
{
	public int InstanceId;

	public string EventName;

	public ECamp FactionTeam;

	public bool StaticSpawnPoint;

	public override void OnReset()
	{
		InstanceId = 0;
		EventName = string.Empty;
	}
}
