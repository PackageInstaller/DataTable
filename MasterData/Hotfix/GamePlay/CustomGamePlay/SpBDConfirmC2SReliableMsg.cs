using CSnap.Core;

namespace CustomGamePlay;

public class SpBDConfirmC2SReliableMsg : BaseReliableMsg
{
	public uint playerEntityId;

	public override void OnReset()
	{
		playerEntityId = 0u;
	}
}
