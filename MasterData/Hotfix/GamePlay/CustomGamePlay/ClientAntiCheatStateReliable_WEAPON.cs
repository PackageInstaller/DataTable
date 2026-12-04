using CSnap.Core;

namespace CustomGamePlay;

public class ClientAntiCheatStateReliable_WEAPON : ClientBaseAntiCheatStateReliable
{
	public VersionList<int> CheatedFireIndices = new VersionList<int>();

	public WEAPONCheatData CheatData;

	public ClientAntiCheatStateReliable_WEAPON()
	{
		CheatData = default;
		ANTICHEATEVENTTYPE = 4u;
	}

	public override void OnReset()
	{
		base.OnReset();
		CheatData = default;
		CheatedFireIndices.Clear();
		ANTICHEATEVENTTYPE = 4u;
	}
}
