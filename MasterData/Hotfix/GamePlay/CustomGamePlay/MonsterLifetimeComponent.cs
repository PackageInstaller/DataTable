using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class MonsterLifetimeComponent : BaseComponent
{
	public float LifeTime;

	public override void OnReset()
	{
		LifeTime = 0f;
	}
}
