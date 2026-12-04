using CSnap.Core;

namespace CustomGamePlay;

public class RoleStatisticDataS2CReliableMsg : BaseReliableMsg
{
	public VersionList<uint> EntityLst = new VersionList<uint>();

	public VersionList<short> RoleStatisticLst = new VersionList<short>();

	public override void OnReset()
	{
		EntityLst.Clear();
		RoleStatisticLst.Clear();
	}
}
