using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class PreviewLevelUIUtility
{
	private static readonly List<ItemInfo> tempRewardList = new List<ItemInfo>(8);

	public static bool GetPreviewLevelRewardCount(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		if (p1 == 0)
		{
			return false;
		}
		ConfigDataPreviewLevelGroupInfo configDataPreviewLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelGroupInfo(p1);
		if (configDataPreviewLevelGroupInfo == null)
		{
			return false;
		}
		foreach (int levelId in configDataPreviewLevelGroupInfo.LevelIdList)
		{
			ConfigDataPreviewLevelInfo configDataPreviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelInfo(levelId);
			tempRewardList.Clear();
			UIUtility.AddItemInfoToListByDropGroup(configDataPreviewLevelInfo.FirstDropId, tempRewardList);
			foreach (ItemInfo tempReward in tempRewardList)
			{
				if (tempReward.ItemType == ItemType.ItemType_Currency && tempReward.ItemId == 2)
				{
					p2 += tempReward.Count;
					if (GameStaticVar.gamePlayer._0024Ode(levelId))
					{
						p3 += tempReward.Count;
					}
				}
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataPreviewLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo == null)
			{
				continue;
			}
			foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in configDataBattleSceneInfo.BattleAchievementInfos)
			{
				tempRewardList.Clear();
				UIUtility.AddItemInfoToListByDropGroup(battleAchievementInfo.Reward, tempRewardList);
				foreach (ItemInfo tempReward2 in tempRewardList)
				{
					if (tempReward2.ItemType == ItemType.ItemType_Currency && tempReward2.ItemId == 2)
					{
						p2 += tempReward2.Count;
						if (GameStaticVar.gamePlayer._0024yKd(battleAchievementInfo.ID))
						{
							p3 += tempReward2.Count;
						}
					}
				}
			}
		}
		return true;
	}

	public static bool GetPreviewLevelAchievementCount(ConfigDataPreviewLevelInfo p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			p2 = configDataBattleSceneInfo.BattleAchievementIds.Count;
			p3 = 0;
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				if (GameStaticVar.gamePlayer._0024yKd(battleAchievementId))
				{
					p3++;
				}
			}
			return p2 > 0;
		}
		return false;
	}

	public static void GetCanPreviewCardGroup(List<UTuple<int, int>> p1)
	{
		if (p1 == null)
		{
			return;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		foreach (ILBOperationalActivityBase item2 in GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_SelectCard))
		{
			if (item2 == null || item2._0024Fke().OperationalActivityParms.IsNullOrEmpty())
			{
				continue;
			}
			ActivityParam activityParam = item2._0024Fke().OperationalActivityParms.get_Item(0);
			int groupId = activityParam.P2;
			int p2 = activityParam.P1;
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p2);
			if (configDataCardPoolInfo == null)
			{
				UnityEngine.Debug.LogWarning($"GetCanPreviewCardGroup: 卡池配置读取失败，跳过试玩活动。activityId={item2._0024Fke().ID}, cardPoolId={p2}, groupId={groupId}");
				continue;
			}
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			if (configDataCardPoolInfo.SingleSelectTimesMax >= 0)
			{
				num = configDataCardPoolInfo.SingleSelectTimesMax - gamePlayer._0024BbD(configDataCardPoolInfo.ID, p2: true);
			}
			if (configDataCardPoolInfo.TenSelectTimesMax >= 0)
			{
				num2 = configDataCardPoolInfo.TenSelectTimesMax - gamePlayer._0024BbD(configDataCardPoolInfo.ID, p2: false);
			}
			if ((num > 0 || num2 > 0) && gamePlayer._0024ByD(configDataCardPoolInfo.ID) && GetPreviewLevelRewardCount(groupId, out var _, out var _) && p1.Find((UTuple<int, int> uTuple) => uTuple.Item2 == groupId) == null)
			{
				UTuple<int, int> item = new UTuple<int, int>(p2, groupId);
				p1.Add(item);
			}
		}
	}
}
