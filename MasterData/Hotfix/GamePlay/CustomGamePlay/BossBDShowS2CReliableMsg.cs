using CSnap.Core;

namespace CustomGamePlay;

public class BossBDShowS2CReliableMsg : BaseReliableMsg
{
	public uint playerEntityId;

	public uint roleEntityId;

	public uint curIDMS;

	public bool isFromReconnect;

	public VersionList<int> BossBDCanSelectedList = new VersionList<int>();

	public override void OnReset()
	{
		roleEntityId = 0u;
		playerEntityId = 0u;
		curIDMS = 0u;
		isFromReconnect = false;
		BossBDCanSelectedList.Clear();
	}
}
