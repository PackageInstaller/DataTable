using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class BattleStoreHelper
{
	public static int LeftCanAddStoreItem(int _1, List<int> _1)
	{
		try
		{
			int num = 0;
			foreach (int item in _1)
			{
				if (item == _1)
				{
					num++;
				}
			}
			int num2 = BattleStaticVar.mainBattle._0024zed(_1);
			return ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(_1).SellNumMax - (num2 + num);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return 0;
		}
	}

	public static int GetLeftStorePoint(int _1)
	{
		int currentBattleStorePointBuffID = GetCurrentBattleStorePointBuffID();
		BattleActorBase battleActorBase = BattleStaticVar.mainBattle._0024Tdd(_1);
		if (battleActorBase == null)
		{
			Debug.LogError($"storeactor 找不到 actorId:{_1}");
			return 0;
		}
		return battleActorBase._0024mgC(currentBattleStorePointBuffID)?._0024xK() ?? 0;
	}

	public static int GetCurrentBattleStorePointBuffID()
	{
		try
		{
			int num = BattleStaticVar.mainBattle._0024ADd();
			ConfigDataBattleSceneStoreInfo configDataBattleSceneStoreInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneStoreInfo(num);
			int num2 = ConfigDataLoader.Instance.GetConfigDataBattleStoreInfo(configDataBattleSceneStoreInfo.StoreId).ItemList.get_Item(0);
			return ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(num2).NeedBufId;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return 0;
		}
	}

	public static int GetRecipeListCost(List<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(item);
			num += configDataBattleStoreItemInfo.NeedBufLevel;
		}
		return num;
	}

	public static void OnBattleStoreSkillBtnClick(int _1)
	{
		BattleStoreUITask.StartUITask(_1, (List<int> list) =>
		{
			Singleton<BattleModeHandler>.Instance.StartCastSkill(list);
		});
	}

	public static string GetBattleStoreCurrencyIcon()
	{
		int currentBattleStorePointBuffID = GetCurrentBattleStorePointBuffID();
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(currentBattleStorePointBuffID);
		if (configDataActorBufInfo == null)
		{
			Debug.LogError($"buffConfig==null buffId:{currentBattleStorePointBuffID}");
			return string.Empty;
		}
		return configDataActorBufInfo.Icon;
	}
}
