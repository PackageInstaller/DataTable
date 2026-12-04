using CSnap.Core;

namespace CustomGamePlay;

public class RespawnNotifyReliable : BaseReliableMsg
{
	public PendingRespawnData RespawnData;

	public override void OnReset()
	{
		RespawnData.OnReset();
	}
}
