using CSnap.Core;

namespace CustomGamePlay;

public class MonsterLineBuffChangeNotifyReliable : BaseReliableMsg
{
	public VersionList<MonsterLineEnhanceBuffData> TeamMonsterBuffData = new VersionList<MonsterLineEnhanceBuffData>();

	public override void OnReset()
	{
		TeamMonsterBuffData.Clear();
	}
}
