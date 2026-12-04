using CSnap.Core;

namespace CustomGamePlay;

public class S2CDamageDetailDebugLogNotify : BaseReliableMsg
{
	public DamageSettlementContext SettlementContext;

	public VersionList<BDRaiseDebug> BDRaiseDebugs = new VersionList<BDRaiseDebug>();

	public VersionList<int> Tags = new VersionList<int>();

	public override void OnReset()
	{
		SettlementContext = default;
		BDRaiseDebugs.Clear();
		Tags.Clear();
	}
}
