using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class DungeonEntrustConfig
{
	public enum EConfigType
	{
		None,
		MaterialEntrust,
		CriseConfrontation,
		WeeklyBoss,
		MainEntrust
	}

	public TDDungeonCrisiscrusade crisiscrusadeCfg;

	public TDDungeonMaterial materialEntrustCfg;

	public TDDungeonWeekly weeklyBossCfg;

	public TDDungeonEntrust mainEntrustCfg;

	public EConfigType configType;

	public int weeklyDungeonGroupId;

	public int weeklyDungeonCurDiffIndex;

	public string Title => configType switch
	{
		EConfigType.CriseConfrontation => crisiscrusadeCfg.name.value, 
		EConfigType.MaterialEntrust => materialEntrustCfg.name.value, 
		EConfigType.WeeklyBoss => weeklyBossCfg.name.value, 
		EConfigType.MainEntrust => $"{mainEntrustCfg.subName} {mainEntrustCfg.name}", 
		_ => string.Empty, 
	};

	public bool ShowDifficultyBtn => configType == EConfigType.CriseConfrontation;

	public bool ShowDifficulty
	{
		get
		{
			if (configType != EConfigType.MainEntrust)
			{
				return configType != EConfigType.CriseConfrontation;
			}
			return false;
		}
	}

	public string DifficultyStr => configType switch
	{
		EConfigType.CriseConfrontation => MapLvTabDataBuilder.RomanNumeralForDifficultLv(crisiscrusadeCfg.difficulty), 
		EConfigType.MaterialEntrust => MapLvTabDataBuilder.RomanNumeralForDifficultLv(materialEntrustCfg.diff), 
		EConfigType.WeeklyBoss => MapLvTabDataBuilder.RomanNumeralForDifficultLv(weeklyBossCfg.difficulty), 
		_ => string.Empty, 
	};

	public int Level => configType switch
	{
		EConfigType.CriseConfrontation => crisiscrusadeCfg.level, 
		EConfigType.MaterialEntrust => materialEntrustCfg.level, 
		EConfigType.MainEntrust => mainEntrustCfg.level, 
		_ => 1, 
	};

	public string RecommendLevelStr
	{
		get
		{
			if (configType == EConfigType.WeeklyBoss)
			{
				return weeklyBossCfg.recommendedlevel.value;
			}
			return Level.ToString();
		}
	}

	public int ConfigId => configType switch
	{
		EConfigType.CriseConfrontation => crisiscrusadeCfg.id, 
		EConfigType.MaterialEntrust => materialEntrustCfg.id, 
		EConfigType.WeeklyBoss => weeklyBossCfg.id, 
		EConfigType.MainEntrust => mainEntrustCfg.id, 
		_ => 1, 
	};

	public int DungeonId => configType switch
	{
		EConfigType.CriseConfrontation => crisiscrusadeCfg.dungeonId, 
		EConfigType.MaterialEntrust => materialEntrustCfg.dungeonId, 
		EConfigType.WeeklyBoss => weeklyBossCfg.dungeonId, 
		EConfigType.MainEntrust => mainEntrustCfg.dungeonId, 
		_ => 1, 
	};

	public string StarReward1 => configType switch
	{
		EConfigType.CriseConfrontation => crisiscrusadeCfg.starRewardShow1, 
		EConfigType.MaterialEntrust => materialEntrustCfg.starRewardShow1, 
		EConfigType.WeeklyBoss => weeklyBossCfg.starRewardShow1, 
		EConfigType.MainEntrust => mainEntrustCfg.starRewardShow1, 
		_ => string.Empty, 
	};

	public string StarReward2 => configType switch
	{
		EConfigType.CriseConfrontation => crisiscrusadeCfg.starRewardShow2, 
		EConfigType.MaterialEntrust => materialEntrustCfg.starRewardShow2, 
		EConfigType.WeeklyBoss => weeklyBossCfg.starRewardShow2, 
		EConfigType.MainEntrust => mainEntrustCfg.starRewardShow2, 
		_ => string.Empty, 
	};

	public string StarReward3 => configType switch
	{
		EConfigType.CriseConfrontation => crisiscrusadeCfg.starRewardShow3, 
		EConfigType.MaterialEntrust => materialEntrustCfg.starRewardShow3, 
		EConfigType.WeeklyBoss => weeklyBossCfg.starRewardShow3, 
		EConfigType.MainEntrust => mainEntrustCfg.starRewardShow3, 
		_ => string.Empty, 
	};

	public string RewardShow => configType switch
	{
		EConfigType.CriseConfrontation => crisiscrusadeCfg.rewardShow, 
		EConfigType.MaterialEntrust => materialEntrustCfg.rewardShow, 
		EConfigType.WeeklyBoss => weeklyBossCfg.rewardShow, 
		EConfigType.MainEntrust => mainEntrustCfg.rewardShow, 
		_ => string.Empty, 
	};

	public int Stamina
	{
		get
		{
			switch (configType)
			{
			case EConfigType.CriseConfrontation:
				if (crisiscrusadeCfg.stamina.Count >= 2)
				{
					return crisiscrusadeCfg.stamina.get_Item(1);
				}
				return 0;
			case EConfigType.MaterialEntrust:
				return materialEntrustCfg.stamina;
			case EConfigType.MainEntrust:
				return mainEntrustCfg.stamina;
			case EConfigType.WeeklyBoss:
				if (weeklyBossCfg.stamina != null && weeklyBossCfg.stamina.Count > 0 && weeklyBossCfg.stamina.get_Item(0) != null && weeklyBossCfg.stamina.get_Item(0).Count >= 3)
				{
					return weeklyBossCfg.stamina.get_Item(0).get_Item(2);
				}
				return 0;
			default:
				return 0;
			}
		}
	}

	public string StaminaIcon
	{
		get
		{
			switch (configType)
			{
			case EConfigType.CriseConfrontation:
				if (crisiscrusadeCfg.stamina.Count >= 1)
				{
					TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(crisiscrusadeCfg.stamina.get_Item(0));
					if (data != null)
					{
						return data.iconSmall[0];
					}
				}
				return string.Empty;
			case EConfigType.MaterialEntrust:
			case EConfigType.WeeklyBoss:
			case EConfigType.MainEntrust:
			{
				int itemID = 3;
				ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(10, itemID);
				if (itemConfig != null)
				{
					return itemConfig.icon;
				}
				return string.Empty;
			}
			default:
				return string.Empty;
			}
		}
	}

	public DungeonEntrustConfig(TDDungeonCrisiscrusade cfg)
	{
		configType = EConfigType.CriseConfrontation;
		crisiscrusadeCfg = cfg;
	}

	public DungeonEntrustConfig(TDDungeonMaterial cfg)
	{
		configType = EConfigType.MaterialEntrust;
		materialEntrustCfg = cfg;
	}

	public DungeonEntrustConfig(TDDungeonWeekly cfg)
	{
		configType = EConfigType.WeeklyBoss;
		weeklyBossCfg = cfg;
		weeklyDungeonGroupId = cfg.dungeongroup;
		Dictionary<int, List<int>> weeklyDatas = AzurWorld.DungeonEntrustManager.m_weeklyDatas;
		if (weeklyDatas != null && weeklyDatas.TryGetValue(weeklyDungeonGroupId, out var value))
		{
			weeklyDungeonCurDiffIndex = value.IndexOf(cfg.id);
		}
	}

	public DungeonEntrustConfig(TDDungeonEntrust cfg)
	{
		configType = EConfigType.MainEntrust;
		mainEntrustCfg = cfg;
	}

	public bool ConfigEmpty()
	{
		if (crisiscrusadeCfg == null && materialEntrustCfg == null && weeklyBossCfg == null)
		{
			return mainEntrustCfg == null;
		}
		return false;
	}

	public List<int> GetRecommendElement()
	{
		List<int> list = new List<int>();
		return configType switch
		{
			EConfigType.CriseConfrontation => crisiscrusadeCfg.recommendedelement, 
			EConfigType.MaterialEntrust => list, 
			EConfigType.WeeklyBoss => list, 
			_ => list, 
		};
	}

	public List<uint> DungeonStarCompleteList()
	{
		return configType switch
		{
			EConfigType.CriseConfrontation => AzurWorld.DungeonEntrustManager.GetMultiCampaignStarList(crisiscrusadeCfg.dungeonId), 
			EConfigType.MaterialEntrust => AzurWorld.DungeonEntrustManager.DungeonStarCompleteList(materialEntrustCfg.id), 
			EConfigType.WeeklyBoss => AzurWorld.DungeonEntrustManager.GetMultiCampaignStarList(weeklyBossCfg.dungeonId), 
			EConfigType.MainEntrust => AzurWorld.DungeonEntrustManager.GetMainEntrustStarCompleteList(mainEntrustCfg.dungeonId), 
			_ => new List<uint>(), 
		};
	}

	public List<int> GetDungeonIds(List<int> result, ref int curDiffIndex)
	{
		switch (configType)
		{
		case EConfigType.MaterialEntrust:
			result = GetMaterialDungeonIds(result, ref curDiffIndex);
			break;
		case EConfigType.WeeklyBoss:
			result = GetWeeklyDungeonIds(result, ref curDiffIndex);
			break;
		}
		return result;
	}

	private List<int> GetWeeklyDungeonIds(List<int> result, ref int curDiffIndex)
	{
		Dictionary<int, List<int>> weeklyDatas = AzurWorld.DungeonEntrustManager.m_weeklyDatas;
		if (weeklyDatas == null || !weeklyDatas.ContainsKey(weeklyDungeonGroupId))
		{
			return result;
		}
		List<int> list = weeklyDatas.get_Item(weeklyDungeonGroupId);
		for (int i = 0; i < list.Count; i++)
		{
			result.Add(list.get_Item(i));
		}
		curDiffIndex = weeklyDungeonCurDiffIndex;
		return result;
	}

	private List<int> GetMaterialDungeonIds(List<int> showDungeonMatIds, ref int curDiffIndex)
	{
		TDDungeonMaterialType data = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(materialEntrustCfg.type);
		if (data == null)
		{
			return showDungeonMatIds;
		}
		List<int> dungeonMaterialList = AzurWorld.DungeonEntrustManager.GetDungeonMaterialList(data.tagId, data.id);
		if (dungeonMaterialList == null || dungeonMaterialList.Count == 0)
		{
			return showDungeonMatIds;
		}
		for (int i = 0; i < dungeonMaterialList.Count; i++)
		{
			TDDungeonMaterial data2 = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialList.get_Item(i));
			if (!(data2 == null) && AzurWorld.ConditionMgr.CheckCond(data2.showCondition))
			{
				if (data2.id == materialEntrustCfg.id)
				{
					curDiffIndex = showDungeonMatIds.Count;
				}
				showDungeonMatIds.Add(data2.id);
			}
		}
		if (curDiffIndex < 0 && showDungeonMatIds.Count > 0)
		{
			curDiffIndex = 0;
			materialEntrustCfg = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(showDungeonMatIds.get_Item(0));
		}
		return showDungeonMatIds;
	}

	public bool RefreshSelected(int dungeonId)
	{
		switch (configType)
		{
		case EConfigType.CriseConfrontation:
			return false;
		case EConfigType.MaterialEntrust:
			return RefreshMaterialSelected(dungeonId);
		case EConfigType.WeeklyBoss:
		{
			weeklyBossCfg = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(dungeonId);
			Dictionary<int, List<int>> weeklyDatas = AzurWorld.DungeonEntrustManager.m_weeklyDatas;
			if (weeklyDatas != null && weeklyDatas.ContainsKey(weeklyDungeonGroupId))
			{
				int num = weeklyDatas.get_Item(weeklyDungeonGroupId).IndexOf(dungeonId);
				if (num >= 0)
				{
					weeklyDungeonCurDiffIndex = num;
				}
			}
			return true;
		}
		default:
			return false;
		}
	}

	private bool RefreshMaterialSelected(int dungeonId)
	{
		if (!AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(dungeonId, EDungeonMaterialConditionType.DiffUnlock))
		{
			AzurWorld.DungeonEntrustManager.ShowDungeonMaterialConditionMsg(dungeonId, EDungeonMaterialConditionType.DiffUnlock);
			return false;
		}
		materialEntrustCfg = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonId);
		return true;
	}
}
