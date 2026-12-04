using CSnap.Core;

namespace CustomGamePlay;

public class NotifyStoreLogS2CReliableMsg : BaseReliableMsg
{
	public VersionList<int> DemotionSet = new VersionList<int>();

	public VersionList<StoreBDLog> NormalBDLst = new VersionList<StoreBDLog>();

	public VersionList<StoreBDLog> RoleBDLst = new VersionList<StoreBDLog>();

	public override void OnReset()
	{
		DemotionSet.Clear();
		NormalBDLst.Clear();
		RoleBDLst.Clear();
	}
}
