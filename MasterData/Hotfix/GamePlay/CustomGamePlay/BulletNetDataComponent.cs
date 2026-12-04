using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class BulletNetDataComponent : BaseComponent
{
	public BulletSpawnParameterStruct paramStruct;

	public override void OnReset()
	{
		paramStruct.OnReset();
	}
}
