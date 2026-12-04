using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PlayerDebugComponent : BaseComponent
{
	public int totalAFKTime;

	public bool gmStopAFK;

	[DontSerialize]
	public bool showBDWeights;

	[DontSerialize]
	public VersionList<StoreBDLog> NormalBDLogLst = new VersionList<StoreBDLog>();

	[DontSerialize]
	public VersionList<StoreBDLog> RoleBDLogLst = new VersionList<StoreBDLog>();

	public void AddBDLog(StoreBDLog bdLog, bool isRole)
	{
		if (!isRole)
		{
			NormalBDLogLst.Add(bdLog);
		}
		else
		{
			RoleBDLogLst.Add(bdLog);
		}
	}

	public override void OnReset()
	{
		totalAFKTime = 0;
		gmStopAFK = false;
		showBDWeights = false;
		NormalBDLogLst.Clear();
		RoleBDLogLst.Clear();
	}
}
