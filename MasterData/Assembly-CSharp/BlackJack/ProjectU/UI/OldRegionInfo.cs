using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class OldRegionInfo : UnchartedDailyGroupItemInfo
{
	public ConfigDataOldRegionLevelInfo config;

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_OldRegionTeamBattle;

	public override int id => config.ID;

	public override string name => ConfigDataUtils._0024kGb(config.NameStrKey);

	public override int level => config.MonsterLevel;

	public override int energyCost => config.EnergySuccess;

	public override int normalDrop => config.DropId;

	public override int firstDrop => config.FirstRewardDropId;

	public override int dailyDrop => 0;

	public override int newbeeDrop => 0;

	public override int battleSceneId => config.TeamBattleSceneId;

	public override int raidBuffId => 0;

	public void Init(ConfigDataOldRegionLevelInfo _1)
	{
		config = _1;
	}

	public override void UpdateState(List<int> _1)
	{
		isOpened = OldRegionUtils.IsRegionTeamOpen();
		isUnlocked = true;
		isCompleted = true;
	}
}
