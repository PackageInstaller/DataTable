using CSnap.Core;

namespace CustomGamePlay;

public class SendDamageInfoNotifyReliable : BaseReliableMsg
{
	public TakeDamageNotify? TakeDamageNotify;

	public override void OnReset()
	{
		TakeDamageNotify = null;
	}
}
