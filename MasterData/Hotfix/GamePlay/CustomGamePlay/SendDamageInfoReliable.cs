using CSnap.Core;

namespace CustomGamePlay;

public class SendDamageInfoReliable : BaseReliableMsg
{
	public VersionList<TakeDamageReq> DamageReqs = new VersionList<TakeDamageReq>();

	public override void OnReset()
	{
		DamageReqs.Clear();
	}
}
