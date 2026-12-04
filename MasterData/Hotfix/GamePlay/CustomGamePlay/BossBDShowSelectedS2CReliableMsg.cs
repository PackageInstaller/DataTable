using CSnap.Core;

namespace CustomGamePlay;

public class BossBDShowSelectedS2CReliableMsg : BaseReliableMsg
{
	public uint playerEntityId;

	public uint roleEntityId;

	public uint curIDMS;

	public VersionList<int> BossBDSelectedList = new VersionList<int>();

	public override void OnReset()
	{
		roleEntityId = 0u;
		playerEntityId = 0u;
		curIDMS = 0u;
		BossBDSelectedList.Clear();
	}
}
