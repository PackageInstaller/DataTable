using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CaveRaidBattleNodeInfo : CaveRaidNodeInfo
{
	public ConfigDataMountainBattleNodeInfo config;

	public MountainBattleNodeInfo info;

	public int useItemId => info.BattleAssistId;

	public int battleSceneId => info.BattleId;

	public override MountainNodeType nodeType => MountainNodeType.MountainNodeType_Battle;

	public override void Init(int p1)
	{
		config = ConfigDataLoader.Instance.GetConfigDataMountainBattleNodeInfo(p1);
	}

	public override void SetInfo(MountainNodeInfo p1)
	{
		info = p1 as MountainBattleNodeInfo;
	}
}
