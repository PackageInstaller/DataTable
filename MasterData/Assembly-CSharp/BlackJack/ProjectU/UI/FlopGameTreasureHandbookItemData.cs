using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookItemData
{
	public int id;

	public FlopGameRewardState rewardState;

	public ConfigDataTearlessGateItemInfo itemCfg;

	public bool isOwned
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

	public ConfigDataItemInfo itemInfoCfg => ConfigDataLoader.Instance.GetConfigDataItemInfo(id);

	public string name
	{
		get
		{
			ConfigDataItemInfo configDataItemInfo = itemInfoCfg;
			if (configDataItemInfo == null)
			{
				return id.ToString();
			}
			return ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey);
		}
	}

	public string desc => FlopGameUtils.GetArtifactDesc(id);

	public string story => string.Empty;

	public string iconRes
	{
		get
		{
			ConfigDataItemInfo configDataItemInfo = itemInfoCfg;
			if (configDataItemInfo == null)
			{
				return string.Empty;
			}
			return configDataItemInfo.ItemIcon;
		}
	}

	public string funcIcon
	{
		get
		{
			if (itemCfg == null)
			{
				return string.Empty;
			}
			return itemCfg.Functionicon;
		}
	}

	public Rarity rarity => itemInfoCfg?.Rarity ?? Rarity.Rarity_None;

	public void GetReward(List<BagItem> _1)
	{
		if (_1 != null && itemCfg != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBaseImp(itemCfg.Reward, _1);
		}
	}
}
