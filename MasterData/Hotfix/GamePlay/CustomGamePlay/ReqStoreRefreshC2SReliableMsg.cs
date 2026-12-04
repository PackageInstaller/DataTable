using CSnap.Core;

namespace CustomGamePlay;

public class ReqStoreRefreshC2SReliableMsg : BaseReliableMsg
{
	public uint playerId;

	public override void OnReset()
	{
		playerId = 0u;
	}
}
