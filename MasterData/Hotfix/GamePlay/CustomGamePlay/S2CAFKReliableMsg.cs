using CSnap.Core;

namespace CustomGamePlay;

public class S2CAFKReliableMsg : BaseReliableMsg
{
	public uint playerEntityId;

	public bool isWarn;

	public bool isKick;

	public override void OnReset()
	{
		playerEntityId = 0u;
		isWarn = false;
		isKick = false;
	}
}
