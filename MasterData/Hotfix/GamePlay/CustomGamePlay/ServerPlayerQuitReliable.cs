using CSnap.Core;

namespace CustomGamePlay;

public class ServerPlayerQuitReliable : BaseReliableMsg
{
	public uint PlayerId;

	public override void OnReset()
	{
		PlayerId = 0u;
	}
}
