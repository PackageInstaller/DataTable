using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameCollectionItemData
{
	public int id;

	public FlopGameRewardState rewardState;

	public ConfigDataTearlessGateCollectionItem collectionCfg;

	public bool isCollected
	{
		get
		{
			if (rewardState != FlopGameRewardState.CanGet)
			{
				return rewardState == FlopGameRewardState.HasGot;
			}
			return true;
		}
	}

	public int missionId
	{
		get
		{
			if (collectionCfg == null)
			{
				return 0;
			}
			return collectionCfg.GetCondition;
		}
	}

	public ConfigDataMissionInfo missionCfg
	{
		get
		{
			if (collectionCfg == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataMissionInfo(collectionCfg.GetCondition);
		}
	}

	public string name
	{
		get
		{
			ConfigDataMissionInfo configDataMissionInfo = missionCfg;
			if (configDataMissionInfo == null)
			{
				return id.ToString();
			}
			return ConfigDataUtils._0024kGb(configDataMissionInfo.TitleStrKey);
		}
	}

	public string howToGet
	{
		get
		{
			ConfigDataMissionInfo configDataMissionInfo = missionCfg;
			if (configDataMissionInfo == null)
			{
				return string.Empty;
			}
			return ConfigDataUtils._0024kGb(configDataMissionInfo.DescStrKey);
		}
	}

	public string desc
	{
		get
		{
			if (collectionCfg == null)
			{
				return string.Empty;
			}
			return ConfigDataUtils._0024kGb(collectionCfg.DescStrKey);
		}
	}

	public string iconRes
	{
		get
		{
			if (collectionCfg == null)
			{
				return string.Empty;
			}
			return collectionCfg.Icon;
		}
	}

	public void GetReward(List<BagItem> _1)
	{
		if (_1 != null)
		{
			ConfigDataMissionInfo configDataMissionInfo = missionCfg;
			if (configDataMissionInfo != null)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBaseImp(configDataMissionInfo.DropReward, _1);
			}
		}
	}
}
