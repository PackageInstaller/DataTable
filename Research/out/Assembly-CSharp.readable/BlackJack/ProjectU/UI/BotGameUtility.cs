using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Sirenix.Utilities;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class BotGameUtility
{
	public static ConfigDataItemInfo GetPopularityRewardItem(ConfigDataBotGameEntryInfo p1)
	{
		if (p1.PopularityRewardMailTemplateId <= 0)
		{
			return null;
		}
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(p1.PopularityRewardMailTemplateId);
		if (configDataMailInfo == null || configDataMailInfo.Attachments.Count != 1 || configDataMailInfo.Attachments.get_Item(0).ItemType != ItemType.ItemType_Item)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataMailInfo.Attachments.get_Item(0).ItemId);
	}

	public static bool HasRedPoint()
	{
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		if (botGameGSEntryInfo == null)
		{
			return false;
		}
		BotGameSeasonStage botGameSeasonStage = botGameGSEntryInfo._0024zFb(GameStaticVar.gamePlayer._0024PUd());
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(botGameGSEntryInfo.EntryId);
		if (BotGamePrizePoolUITask.UpdateRedPoint())
		{
			return true;
		}
		if (botGameSeasonStage < BotGameSeasonStage.BattleStage && configDataBotGameEntryInfo.MissionIds.Any((int p1) => GameStaticVar.gamePlayer._0024zlD(p1, out var _)))
		{
			return true;
		}
		if (botGameSeasonStage > BotGameSeasonStage.MatchStage && configDataBotGameEntryInfo.BattleMissionIds.Any((int p1) => GameStaticVar.gamePlayer._0024ALD(p1, out var _)))
		{
			return true;
		}
		return false;
	}

	public static string GetBotGameRarityName(Rarity p1)
	{
		string empty = string.Empty;
		if (p1 < Rarity.Rarity_LLR)
		{
			return UIUtility.GetRarityStateName(p1);
		}
		return "SSSR";
	}

	public static List<int> GetBotGameDisPlayJoinModeSortIdList(BotGameDisplayInfo p1)
	{
		List<int> list = p1.JoinModeInfos.Keys.ToList();
		list.Sort((int key, int key2) =>
		{
			List<int> botGameJoinModeInfoRankKeyList = GetBotGameJoinModeInfoRankKeyList(p1.JoinModeInfos.get_Item(key));
			List<int> botGameJoinModeInfoRankKeyList2 = GetBotGameJoinModeInfoRankKeyList(p1.JoinModeInfos.get_Item(key2));
			int num = botGameJoinModeInfoRankKeyList2.Count - botGameJoinModeInfoRankKeyList.Count;
			return (num == 0) ? (GetBotGameDisplayRankWeight(p1.JoinModeInfos.get_Item(key2), botGameJoinModeInfoRankKeyList2) - GetBotGameDisplayRankWeight(p1.JoinModeInfos.get_Item(key), botGameJoinModeInfoRankKeyList)) : num;
		});
		return list;
	}

	public static int GetBotGameDisplayRankWeight(BotGameJoinModeInfo p1, List<int> p2)
	{
		int num = 0;
		foreach (int item in p2)
		{
			if (p1.P0Rank.ContainsKey(item))
			{
				num += p1.P0Weight.get_Item(item);
			}
		}
		return num;
	}

	public static List<int> GetBotGameJoinModeInfoRankKeyList(BotGameJoinModeInfo p1, bool p2 = true)
	{
		List<int> list = new List<int>();
		List<ConfigDataBotGameJoinModeGroupInfo> list2 = new List<ConfigDataBotGameJoinModeGroupInfo>();
		foreach (ConfigDataBotGameJoinModeGroupInfo value in ConfigDataLoader.Instance.GetAllConfigDataBotGameJoinModeGroupInfo().Values)
		{
			if (value.JoinModeId == p1.Id)
			{
				list2.Add(value);
			}
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataBotGameJoinModeGroupInfo item in list2)
		{
			dictionary.set_Item(item.ID, 0);
		}
		foreach (KeyValuePair<int, int> item2 in p1.P0Rank)
		{
			if (item2.Value == 0)
			{
				continue;
			}
			int num = 0;
			foreach (ConfigDataBotGameJoinModeGroupInfo item3 in list2)
			{
				if (item3.KeyList.Contains(item2.Key))
				{
					num = item3.ID;
					break;
				}
			}
			if (num == 0)
			{
				if (p1.P0Rank.get_Item(item2.Key) <= 100 || !p2)
				{
					list.Add(item2.Key);
				}
			}
			else if (dictionary.get_Item(num) == 0 || p1.P0Rank.get_Item(dictionary.get_Item(num)) > item2.Value)
			{
				dictionary.set_Item(num, item2.Key);
			}
		}
		foreach (ConfigDataBotGameJoinModeGroupInfo item4 in list2)
		{
			if (dictionary.get_Item(item4.ID) > 0 && (p1.P0Rank.get_Item(dictionary.get_Item(item4.ID)) <= 100 || !p2))
			{
				list.Add(dictionary.get_Item(item4.ID));
			}
		}
		list.Sort((int num3, int num2) => (p1.P0Rank.get_Item(num2) != p1.P0Rank.get_Item(num3)) ? (p1.P0Rank.get_Item(num3) - p1.P0Rank.get_Item(num2)) : (num3 - num2));
		return list;
	}

	public static int GetBotGameJoinModeResId(int p1, int p2)
	{
		ConfigDataBotGameJoinModeInfo configDataBotGameJoinModeInfo = ConfigDataLoader.Instance.GetConfigDataBotGameJoinModeInfo(p1);
		List<int> list = new List<int>();
		if (configDataBotGameJoinModeInfo.RankP0 != null && configDataBotGameJoinModeInfo.RankP0.Count > 0)
		{
			foreach (int item in configDataBotGameJoinModeInfo.RankP0)
			{
				list.Add(item);
			}
		}
		else if (configDataBotGameJoinModeInfo.MultiRankTypes != null && configDataBotGameJoinModeInfo.MultiRankTypes.Count > 0)
		{
			foreach (RankingListType multiRankType in configDataBotGameJoinModeInfo.MultiRankTypes)
			{
				list.Add((int)multiRankType);
			}
		}
		int p3 = list.IndexOf(p2);
		return configDataBotGameJoinModeInfo.ResIdList.GetValueSafely(p3, 0);
	}

	public static void PlayBackReport(BattleRecord p1, bool p2 = true, int p3 = 0)
	{
		if (p1 == null)
		{
			Debug.LogError("BotGame playback record is null");
			return;
		}
		Action action = () =>
		{
			BattleReplayContext p4 = new BattleReplayContext
			{
				battleType = p1.m_battleType,
				battleRecord = p1,
				battleSceneId = p1.m_battleSceneId,
				skipPreCutScene = true,
				skipPostCutScene = false,
				skipDialog = false,
				isReplayReport = true,
				customParam = p3
			};
			Singleton<BattleManager>.Instance.StartBattle(p4, p2: false);
		};
		ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
		if ((configDataVersionInfo != null && configDataVersionInfo.Value != p1.m_version) & p2)
		{
			MessageBox.Show(StringTableId.StringTableId_ArenaBattleReportVersionNotMatching, action, null);
		}
		else
		{
			action();
		}
	}

	public static bool IsOldWorldMode(int p1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p1);
		if (configDataBotGameEntryInfo == null)
		{
			return false;
		}
		return configDataBotGameEntryInfo.GameModeType == BotGameGameModeType.BotGameGameModeType_OldWorld;
	}

	public static bool IsCharAllowed(int p1, IList<int> p2)
	{
		if (p2.IsNullOrEmpty())
		{
			return false;
		}
		return p2.Contains(p1);
	}

	public static int GetTotalBotPointCount()
	{
		return GameStaticVar.gamePlayer._0024WlD().Conf.InitBotPoints;
	}

	public static int GetLeftBotPointCount()
	{
		Dictionary<string, int> myBotUserInfos = GetMyBotUserInfos();
		int num = 0;
		foreach (KeyValuePair<string, int> item in myBotUserInfos)
		{
			num += item.Value;
		}
		return Mathf.Max(0, GetTotalBotPointCount() - num);
	}

	public static void HideScene()
	{
		WorldMapUtil.HideScene();
		UIManager.Instance.FindUITaskWithName(typeof(BotGameMainEntryUITask).Name)?.Stop();
		UIManager.Instance.FindUITaskWithName(typeof(BotGamePrizePoolUITask).Name)?.Stop();
	}

	public static void ShowScene()
	{
		WorldMapUtil.ShowScene();
	}

	public static Dictionary<string, int> GetMyBotUserInfos()
	{
		BotGameBottedInfo botGameBottedInfo = GameStaticVar.gamePlayer._0024YlD();
		if (botGameBottedInfo == null || botGameBottedInfo.BotUserInfos == null)
		{
			return new Dictionary<string, int>();
		}
		return botGameBottedInfo.BotUserInfos;
	}

	public static EquipSeparatorType GetCurEquipSeparatorType()
	{
		return GameStaticVar.gamePlayer._0024WlD()?.Conf.ESType ?? EquipSeparatorType.EquipSeparatorType_Unknow;
	}
}
