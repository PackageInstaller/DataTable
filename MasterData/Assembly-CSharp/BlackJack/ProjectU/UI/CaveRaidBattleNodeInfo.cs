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

	public override void Init(int _1)
	{
		config = ConfigDataLoader.Instance.GetConfigDataMountainBattleNodeInfo(_1);
	}

	public override void SetInfo(MountainNodeInfo _1)
	{
		info = _1 as MountainBattleNodeInfo;
	}
}
