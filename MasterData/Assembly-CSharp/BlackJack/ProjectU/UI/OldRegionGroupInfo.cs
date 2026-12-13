using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class OldRegionGroupInfo : UnchartedGroupInfo
{
	public ConfigDataOldRegionCopyInfo config;

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_OldRegionTeamBattle;

	public override int id => 0;

	public override string name => ConfigDataUtils._0024kGb(config.NameDescStrKey);

	public override bool canTeamWork => true;

	public void Init(ConfigDataOldRegionCopyInfo _1)
	{
		config = _1;
		if (_1 != null)
		{
			foreach (int level in _1.LevelList)
			{
				ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(level);
				if (configDataOldRegionLevelInfo != null)
				{
					OldRegionInfo oldRegionInfo = new OldRegionInfo();
					oldRegionInfo.Init(configDataOldRegionLevelInfo);
					AddItem(oldRegionInfo);
				}
			}
		}
		itemInfoList.Sort(UnchartedGroupItemInfo.SortByLevel);
	}

	public override void UpdateState(List<int> _1)
	{
		isOpened = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Team) == config;
		foreach (UnchartedGroupItemInfo itemInfo in itemInfoList)
		{
			itemInfo.UpdateState(_1);
		}
	}
}
