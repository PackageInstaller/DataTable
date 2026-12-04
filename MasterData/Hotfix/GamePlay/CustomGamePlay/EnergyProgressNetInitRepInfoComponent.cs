using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class EnergyProgressNetInitRepInfoComponent : BaseComponent
{
	public VersionList<FEnergyProgressNetRepInfo> NetRepInfos = new VersionList<FEnergyProgressNetRepInfo>();

	public override void OnReset()
	{
		NetRepInfos.Clear();
	}
}
