using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.InitRep, true)]
public class ItemsBagComponent : BaseComponent
{
	public VersionList<ItemData> ItemsBag = new VersionList<ItemData>();

	public override void OnReset()
	{
		ItemsBag.Clear();
	}
}
