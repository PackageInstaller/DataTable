using CSnap.Core;

namespace CustomGamePlay;

public class NotifyStoreStateS2CReliableMsg : BaseReliableMsg
{
	public uint playerId;

	public bool isOpen;

	public override void OnReset()
	{
		playerId = 0u;
		isOpen = false;
	}
}
