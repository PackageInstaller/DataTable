using CSnap.Core;

namespace CustomGamePlay;

public class S2CBotTagReliableMsg : BaseReliableMsg
{
	public uint EntityId;

	public bool IsBot;

	public override void OnReset()
	{
		EntityId = 0u;
		IsBot = false;
	}
}
