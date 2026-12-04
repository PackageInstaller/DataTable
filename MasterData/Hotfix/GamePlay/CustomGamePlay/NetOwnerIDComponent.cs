using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class NetOwnerIDComponent : BaseComponent
{
	public uint NetOwnerId;

	public override void OnReset()
	{
		NetOwnerId = 0u;
	}
}
