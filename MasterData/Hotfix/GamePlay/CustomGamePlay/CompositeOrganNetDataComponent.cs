using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class CompositeOrganNetDataComponent : BaseComponent
{
	public string EventName;

	public int InstanceId;

	public ECompositeOrganType CompositeOrganType;

	public override void OnReset()
	{
		EventName = string.Empty;
		InstanceId = -1;
		CompositeOrganType = ECompositeOrganType.SimpleContainer;
	}
}
