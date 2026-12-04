using CSnap.Core;

namespace CustomGamePlay;

public class S2CPosIllegalReliableMsg : BaseReliableMsg
{
	public uint PlayerEntityId;

	public override void OnReset()
	{
		PlayerEntityId = 0u;
	}
}
