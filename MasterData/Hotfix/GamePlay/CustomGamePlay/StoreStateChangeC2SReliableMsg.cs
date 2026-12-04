using CSnap.Core;

namespace CustomGamePlay;

public class StoreStateChangeC2SReliableMsg : BaseReliableMsg
{
	public uint playerId;

	public bool isOpen;

	public override void OnReset()
	{
		playerId = 0u;
		isOpen = false;
	}
}
