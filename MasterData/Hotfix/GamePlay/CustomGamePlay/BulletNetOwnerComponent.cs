using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class BulletNetOwnerComponent : BaseComponent
{
	public uint NetOwnerID;

	public override void OnReset()
	{
		NetOwnerID = 0u;
	}
}
