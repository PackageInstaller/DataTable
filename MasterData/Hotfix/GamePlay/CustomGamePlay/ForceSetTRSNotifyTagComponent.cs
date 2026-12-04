using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.AutoRemoveAfterSend)]
public class ForceSetTRSNotifyTagComponent : BaseComponent
{
	public override void OnReset()
	{
	}
}
