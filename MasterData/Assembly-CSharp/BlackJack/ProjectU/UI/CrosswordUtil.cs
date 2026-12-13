using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class CrosswordUtil
{
	public static bool UpdateRedPoint()
	{
		if (!IsCrosswordOpen() || GetMapId() == 0)
		{
			return false;
		}
		return (byte)(0u | (UpdateLevelRedPoint() ? 1u : 0u) | (UpdateMapRedPoint() ? 1u : 0u) | (UpdateRewardRedPoint() ? 1u : 0u)) != 0;
	}

	public static bool UpdateLevelRedPoint()
	{
		if (!IsCrosswordOpen() || GetMapId() == 0)
		{
			return false;
		}
		string text = string.Format(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_CrossWord_Level));
		Singleton<RedPointSystem>.Instance._0024Lpb(text, 0);
		int mapId = GetMapId();
		List<int>  = null;
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_Crossword, 0, out );
		foreach (ConfigDataCrosswordLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataCrosswordLevelInfo().Values)
		{
			if ( == null || (value.MapId == mapId && IsLevelUnlock(value.ID) && !.Contains(value.ID)))
			{
				Singleton<RedPointSystem>.Instance._0024Lpb(text, 1);
				return true;
			}
		}
		return false;
	}

	public static bool UpdateMapRedPoint()
	{
		if (!IsCrosswordOpen() || GetMapId() == 0)
		{
			return false;
		}
		string text = string.Format(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_CrossWord_Map));
		Singleton<RedPointSystem>.Instance._0024Lpb(text, 0);
		ConfigDataProgressRewardInfo progressRewardInfo = GetProgressRewardInfo();
		if (progressRewardInfo == null || progressRewardInfo.Progress.Count <= GameStaticVar.gamePlayer._0024gQd())
		{
			return false;
		}
		int mapId = GetMapId();
		ConfigDataCrosswordMapInfo configDataCrosswordMapInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordMapInfo(mapId);
		List<CrosswordMapUITask.WordInsInfo> list = new List<CrosswordMapUITask.WordInsInfo>();
		foreach (int defaultUnlockWord in configDataCrosswordMapInfo.DefaultUnlockWordList)
		{
			list.Add(new CrosswordMapUITask.WordInsInfo(defaultUnlockWord, 0, _1: true));
		}
		foreach (ConfigDataCrosswordLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataCrosswordLevelInfo().Values)
		{
			if (value.MapId != mapId)
			{
				continue;
			}
			foreach (CrosswordUnlockInfo unlockWord in value.UnlockWordList)
			{
				bool flag = GameStaticVar.gamePlayer._0024ufd(unlockWord.AchieveId);
				list.Add(new CrosswordMapUITask.WordInsInfo(unlockWord.Word1, value.ID, flag));
				list.Add(new CrosswordMapUITask.WordInsInfo(unlockWord.Word2, value.ID, flag));
			}
		}
		list.Sort((CrosswordMapUITask.WordInsInfo wordInsInfo, CrosswordMapUITask.WordInsInfo wordInsInfo2) =>
		{
			ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(wordInsInfo.WordId);
			ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo2 = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(wordInsInfo2.WordId);
			return (configDataCrosswordDictionaryInfo.Sort != configDataCrosswordDictionaryInfo2.Sort) ? (configDataCrosswordDictionaryInfo.Sort - configDataCrosswordDictionaryInfo2.Sort) : (wordInsInfo.WordId - wordInsInfo2.WordId);
		});
		for (int num = 0; num < list.Count; num++)
		{
			list.get_Item(num).SetIndex(num);
		}
		List<int> list2 = new List<int>();
		foreach (ConfigDataCrosswordAnswerInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataCrosswordAnswerInfo().Values)
		{
			if (value2.MapId != mapId)
			{
				continue;
			}
			foreach (CrosswordAnswerInfo answerNode in value2.AnswerList)
			{
				if (list.Find((CrosswordMapUITask.WordInsInfo wordInsInfo) => wordInsInfo.Unlock && wordInsInfo.WordId == answerNode.WordId) != null && !list2.Contains(answerNode.WordId))
				{
					list2.Add(answerNode.WordId);
				}
			}
		}
		int num2 = 0;
		List<CrosswordAnswerInfo> list3 = ((LocalUserConfig.Instance.Data.CrosswordAnswerNodeInfoDic != null && LocalUserConfig.Instance.Data.CrosswordAnswerNodeInfoDic.ContainsKey(mapId)) ? LocalUserConfig.Instance.Data.CrosswordAnswerNodeInfoDic.get_Item(mapId) : null);
		if (list3 != null)
		{
			foreach (CrosswordAnswerInfo item in list3)
			{
				if (item.WordId >= 0 && list2.Contains(list.get_Item(item.WordId).WordId))
				{
					num2++;
				}
			}
		}
		else
		{
			foreach (int item2 in GameStaticVar.gamePlayer._0024nkD())
			{
				foreach (CrosswordAnswerInfo answer in ConfigDataLoader.Instance.GetConfigDataCrosswordAnswerInfo(item2).AnswerList)
				{
					if (list2.Contains(answer.WordId))
					{
						num2++;
					}
				}
			}
		}
		bool flag2 = list2.Count > num2;
		Singleton<RedPointSystem>.Instance._0024Lpb(text, flag2 ? 1 : 0);
		return flag2;
	}

	public static bool UpdateRewardRedPoint()
	{
		if (!IsCrosswordOpen() || GetMapId() == 0)
		{
			return false;
		}
		string text = string.Format(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_CrossWord_Reward));
		Singleton<RedPointSystem>.Instance._0024Lpb(text, 0);
		ConfigDataProgressRewardInfo progressRewardInfo = GetProgressRewardInfo();
		if (progressRewardInfo == null)
		{
			return false;
		}
		int  = 0;
		for (int i = 0; i < progressRewardInfo.Progress.Count; i++)
		{
			if (GameStaticVar.gamePlayer._0024TWD(progressRewardInfo.ID, progressRewardInfo.Progress.get_Item(i), out ))
			{
				Singleton<RedPointSystem>.Instance._0024Lpb(text, 1);
				return true;
			}
		}
		return false;
	}

	public static bool IsCrosswordOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_Crossword, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Crossword);
			}
			result = false;
		}
		if (GetActivityId() == 0)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Crossword, _1))
		{
			result = false;
		}
		return result;
	}

	public static bool IsMapPanelOpen(bool _1 = false)
	{
		int mapId = GetMapId();
		ConfigDataCrosswordMapInfo configDataCrosswordMapInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordMapInfo(mapId);
		if (configDataCrosswordMapInfo == null)
		{
			return false;
		}
		int num = configDataCrosswordMapInfo.DefaultUnlockWordList.Count;
		foreach (ConfigDataCrosswordLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataCrosswordLevelInfo().Values)
		{
			if (value.MapId != mapId)
			{
				continue;
			}
			foreach (CrosswordUnlockInfo unlockWord in value.UnlockWordList)
			{
				if (GameStaticVar.gamePlayer._0024ufd(unlockWord.AchieveId))
				{
					num += 2;
				}
			}
		}
		if (num == 0)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CrosswordMapLockTip);
			}
			return false;
		}
		return true;
	}

	public static bool IsRewardPanelOpen(bool _1 = false)
	{
		if (GameStaticVar.gamePlayer._0024gQd() == 0)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CrossworRewardLockTip);
			}
			return false;
		}
		return true;
	}

	public static int GetActivityId()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_Crossword);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return iLBOperationalActivityBase._0024dCe();
		}
		return 0;
	}

	public static int GetMapId()
	{
		return ConfigDataLoader.Instance.GetConfigDataCrosswordActivityInfo(GetActivityId())?.MapIds.get_Item(0) ?? 0;
	}

	public static bool IsAnswerComp(int _1)
	{
		return GameStaticVar.gamePlayer._0024nkD().Contains(_1);
	}

	public static bool IsLevelUnlock(int _1)
	{
		if (GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_Crossword) == null)
		{
			return false;
		}
		return GetLevelUnlockDateTime(_1) <= GameStaticVar.playerContext.GetCurrServerTime();
	}

	public static DateTime GetLevelUnlockDateTime(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_Crossword);
		if (iLBOperationalActivityBase == null)
		{
			return DateTime.MaxValue;
		}
		ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(_1);
		if (configDataCrosswordLevelInfo == null)
		{
			return DateTime.MaxValue;
		}
		return iLBOperationalActivityBase._0024FCe().AddDays(configDataCrosswordLevelInfo.UnlockDay);
	}

	public static ConfigDataProgressRewardInfo GetProgressRewardInfo()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_Crossword);
		ConfigDataProgressRewardInfo result = null;
		ConfigDataProgressRewardInfo configDataProgressRewardInfo = null;
		foreach (ConfigDataProgressRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataProgressRewardInfo().Values)
		{
			if (value.GameFunctionType == GameFunctionType.GameFunctionType_Crossword && value.ActivityID == 0)
			{
				result = value;
			}
			if (iLBOperationalActivityBase != null && value.GameFunctionType == GameFunctionType.GameFunctionType_Crossword && value.ActivityID == iLBOperationalActivityBase._0024dCe())
			{
				configDataProgressRewardInfo = value;
			}
		}
		if (configDataProgressRewardInfo != null)
		{
			return configDataProgressRewardInfo;
		}
		return result;
	}
}
