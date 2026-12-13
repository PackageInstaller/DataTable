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
	public static bool HasRedPoint()
	{
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024wfD();
		if (botGameGSEntryInfo == null)
		{
			return false;
		}
		BotGameSeasonStage botGameSeasonStage = botGameGSEntryInfo._0024Rfb(GameStaticVar.gamePlayer._0024Jpd());
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(botGameGSEntryInfo.EntryId);
		if (BotGamePrizePoolUITask.UpdateRedPoint())
		{
			return true;
		}
		if (botGameSeasonStage < BotGameSeasonStage.BattleStage && configDataBotGameEntryInfo.MissionIds.Any((int num) => GameStaticVar.gamePlayer._0024YfD(num, out var _)))
		{
			return true;
		}
		if (botGameSeasonStage > BotGameSeasonStage.MatchStage && configDataBotGameEntryInfo.BattleMissionIds.Any((int num) => GameStaticVar.gamePlayer._0024aFD(num, out var _)))
		{
			return true;
		}
		return false;
	}

	public static string GetBotGameRarityName(Rarity _1)
	{
		string empty = string.Empty;
		if (_1 < Rarity.Rarity_LLR)
		{
			return UIUtility.GetRarityStateName(_1);
		}
		return "SSSR";
	}

	public static List<int> GetBotGameDisPlayJoinModeSortIdList(BotGameDisplayInfo _1)
	{
		List<int> list = _1.JoinModeInfos.Keys.ToList();
		list.Sort((int key, int key2) =>
		{
			List<int> botGameJoinModeInfoRankKeyList = GetBotGameJoinModeInfoRankKeyList(_1.JoinModeInfos.get_Item(key));
			List<int> botGameJoinModeInfoRankKeyList2 = GetBotGameJoinModeInfoRankKeyList(_1.JoinModeInfos.get_Item(key2));
			int num = botGameJoinModeInfoRankKeyList2.Count - botGameJoinModeInfoRankKeyList.Count;
			return (num == 0) ? (GetBotGameDisplayRankWeight(_1.JoinModeInfos.get_Item(key2), botGameJoinModeInfoRankKeyList2) - GetBotGameDisplayRankWeight(_1.JoinModeInfos.get_Item(key), botGameJoinModeInfoRankKeyList)) : num;
		});
		return list;
	}

	public static int GetBotGameDisplayRankWeight(BotGameJoinModeInfo _1, List<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			if (_1.P0Rank.ContainsKey(item))
			{
				num += _1.P0Weight.get_Item(item);
			}
		}
		return num;
	}

	public static List<int> GetBotGameJoinModeInfoRankKeyList(BotGameJoinModeInfo _1, bool _1 = true)
	{
		List<int> list = new List<int>();
		List<ConfigDataBotGameJoinModeGroupInfo> list2 = new List<ConfigDataBotGameJoinModeGroupInfo>();
		foreach (ConfigDataBotGameJoinModeGroupInfo value in ConfigDataLoader.Instance.GetAllConfigDataBotGameJoinModeGroupInfo().Values)
		{
			if (value.JoinModeId == _1.Id)
			{
				list2.Add(value);
			}
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataBotGameJoinModeGroupInfo item in list2)
		{
			dictionary.set_Item(item.ID, 0);
		}
		foreach (KeyValuePair<int, int> item2 in _1.P0Rank)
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
				if (_1.P0Rank.get_Item(item2.Key) <= 100 || !_1)
				{
					list.Add(item2.Key);
				}
			}
			else if (dictionary.get_Item(num) == 0 || _1.P0Rank.get_Item(dictionary.get_Item(num)) > item2.Value)
			{
				dictionary.set_Item(num, item2.Key);
			}
		}
		foreach (ConfigDataBotGameJoinModeGroupInfo item4 in list2)
		{
			if (dictionary.get_Item(item4.ID) > 0 && (_1.P0Rank.get_Item(dictionary.get_Item(item4.ID)) <= 100 || !_1))
			{
				list.Add(dictionary.get_Item(item4.ID));
			}
		}
		list.Sort((int num3, int num2) => (_1.P0Rank.get_Item(num2) != _1.P0Rank.get_Item(num3)) ? (_1.P0Rank.get_Item(num3) - _1.P0Rank.get_Item(num2)) : (num3 - num2));
		return list;
	}

	public static int GetBotGameJoinModeResId(int _1, int _1)
	{
		ConfigDataBotGameJoinModeInfo configDataBotGameJoinModeInfo = ConfigDataLoader.Instance.GetConfigDataBotGameJoinModeInfo(_1);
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
		int num = list.IndexOf(_1);
		return configDataBotGameJoinModeInfo.ResIdList.GetValueSafely(num, 0);
	}

	public static void PlayBackReport(BattleRecord _1, bool _1 = true, int _1 = 0)
	{
		if (_1 == null)
		{
			Debug.LogError("BotGame playback record is null");
			return;
		}
		Action action = () =>
		{
			BattleReplayContext battleReplayContext = new BattleReplayContext
			{
				battleType = _1.m_battleType,
				battleRecord = _1,
				battleSceneId = _1.m_battleSceneId,
				skipPreCutScene = true,
				skipPostCutScene = false,
				skipDialog = false,
				isReplayReport = true,
				customParam = _1
			};
			Singleton<BattleManager>.Instance.StartBattle(battleReplayContext, _1: false);
		};
		ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
		if ((configDataVersionInfo != null && configDataVersionInfo.Value != _1.m_version) & _1)
		{
			MessageBox.Show(StringTableId.StringTableId_ArenaBattleReportVersionNotMatching, action, null);
		}
		else
		{
			action();
		}
	}

	public static bool IsOldWorldMode(int _1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_1);
		if (configDataBotGameEntryInfo == null)
		{
			return false;
		}
		return configDataBotGameEntryInfo.GameModeType == BotGameGameModeType.BotGameGameModeType_OldWorld;
	}

	public static bool IsCharAllowed(int _1, IList<int> _1)
	{
		if (_1.IsNullOrEmpty())
		{
			return false;
		}
		return _1.Contains(_1);
	}

	public static int GetTotalBotPointCount()
	{
		return GameStaticVar.gamePlayer._0024wfD().Conf.InitBotPoints;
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
		BotGameBottedInfo botGameBottedInfo = GameStaticVar.gamePlayer._0024yfD();
		if (botGameBottedInfo == null || botGameBottedInfo.BotUserInfos == null)
		{
			return new Dictionary<string, int>();
		}
		return botGameBottedInfo.BotUserInfos;
	}

	public static EquipSeparatorType GetCurEquipSeparatorType()
	{
		return GameStaticVar.gamePlayer._0024wfD()?.Conf.ESType ?? EquipSeparatorType.EquipSeparatorType_Unknow;
	}
}
