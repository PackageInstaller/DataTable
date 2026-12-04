using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class HateTargetComponent : BaseComponent
{
	public uint HateTargetID;

	[DontSerialize]
	public VersionList<TauntInfo> TurretTauntSequences = new VersionList<TauntInfo>();

	public override void OnReset()
	{
		HateTargetID = 0u;
		TurretTauntSequences.Clear();
	}
}
