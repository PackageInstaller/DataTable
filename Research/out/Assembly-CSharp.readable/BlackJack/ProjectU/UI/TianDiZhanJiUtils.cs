using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class TianDiZhanJiUtils
{
	private const int RedPointKeyActivityID = 0;

	private const int RedPointKeyChallenge = 1;

	private const int RedPointKeyStory = 2;

	private const int RedPointValueActive = 0;

	private const int RedPointValueRemoved = 1;

	public static bool IsFuncOpen(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_TianDiZhanJi, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_TianDiZhanJi, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_TianDiZhanJi);
			}
			return false;
		}
		return true;
	}

	public static bool IsStoryModeCompleted()
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = GetEntryConf();
		if (entryConf == null)
		{
			return false;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(entryConf.UnrealSeaId);
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024Qae(configDataUnrealSeaSetting.EndID);
	}

	public static TimeSpan GetChallengeModeUnlockRemainingTime()
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = GetEntryConf();
		if (entryConf == null)
		{
			return TimeSpan.Zero;
		}
		int activityId = GetActivityId();
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(activityId);
		if (iLBOperationalActivityBase == null)
		{
			return TimeSpan.Zero;
		}
		DateTime dateTime = iLBOperationalActivityBase._0024Gke() + new TimeSpan(entryConf.DaysSinceFuncOpen, 0, 0, 0);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		return dateTime - currServerTime;
	}

	public static int GetChallengeModeUnlockRemainingDays()
	{
		return (int)Math.Ceiling(GetChallengeModeUnlockRemainingTime().TotalDays);
	}

	public static bool IsChallengeModeUnlocked(bool p1)
	{
		if (!IsStoryModeCompleted())
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiNeedCompleteStoryMode);
			}
			return false;
		}
		int challengeModeUnlockRemainingDays = GetChallengeModeUnlockRemainingDays();
		if (challengeModeUnlockRemainingDays > 0)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TianDiZhanJiChallengeTimeLocked), challengeModeUnlockRemainingDays));
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(bool p1 = false)
	{
		bool flag = GameStaticVar.gamePlayer._0024PeD() > 0;
		if (!flag & p1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		return flag;
	}

	public static int GetActivityId()
	{
		return GetEntryConf()?.ActivityID ?? 0;
	}

	public static ConfigDataTianDiZhanJiEntryInfo GetEntryConf()
	{
		int num = GameStaticVar.gamePlayer._0024PeD();
		if (num <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiEntryInfo(num);
	}

	public static TianDiZhanJiWaypointType GetStoryWaypointType4UI(ConfigDataUnrealSeaInfo p1)
	{
		if (p1 != null)
		{
			if (p1.DialogSectionId != 0)
			{
				ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p1.DialogSectionId);
				if (configDataUnrealSeaDialogSectionInfo != null && ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataUnrealSeaDialogSectionInfo.DialogId) != null)
				{
					return TianDiZhanJiWaypointType.Dialog;
				}
				return TianDiZhanJiWaypointType.EmptyEvent;
			}
			if (p1.BattleSectionId != 0)
			{
				return TianDiZhanJiWaypointType.Battle;
			}
			if (p1.TreasureBoxSectionId != 0)
			{
				return TianDiZhanJiWaypointType.TreasureBox;
			}
		}
		return TianDiZhanJiWaypointType.EmptyEvent;
	}

	public static bool CanStartStoryWaypointEvent(int p1, bool p2 = true)
	{
		if (!IsFuncOpen(p2))
		{
			return false;
		}
		if (!IsActivityOpen() || GetEntryConf() == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024Rae(GetEntryConf().ActivityID, p1, out p3))
		{
			if (p2)
			{
				if (p3 == 7310)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiWaypointLocked);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
				}
			}
			return false;
		}
		return true;
	}

	public static bool HasRecord(int p1, int p2)
	{
		if (GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1, out var p3))
		{
			return p3.Contains(p2);
		}
		return false;
	}

	public static void AddRecord(int p1, int p2)
	{
		if (GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1, out var p3))
		{
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1);
		}
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		if (!p3.Contains(p2))
		{
			p3.Add(p2);
		}
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1, p3);
	}

	public static void RemoveRecord(int p1, int p2)
	{
		if (GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1, out var p3) && p3 != null && p3.Contains(p2))
		{
			p3.Remove(p2);
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1);
			GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1, p3);
		}
	}

	public static void ClearRecord(int p1)
	{
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1);
	}

	public static void ClearAllRecord()
	{
		GameStaticVar.gamePlayer._0024cAD(GameFunctionType.GameFunctionType_TianDiZhanJi);
	}

	public static int GetChallengeHistoryMaxScore()
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = GetEntryConf();
		if (entryConf == null)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024yCe(entryConf.ID)?.HistoryMaxScore ?? 0;
	}

	public static bool IsChanllengeLevelUnlock(int p1)
	{
		int unlockPreID = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p1).UnlockPreID;
		if (unlockPreID <= 0)
		{
			return true;
		}
		return GameStaticVar.gamePlayer._0024YCe(unlockPreID) != null;
	}

	public static bool CanChanllengeLevelSweep(int p1)
	{
		return GameStaticVar.gamePlayer._0024YCe(p1) != null;
	}

	public static int GetChanllengeLevelScore(int p1)
	{
		return GameStaticVar.gamePlayer._0024YCe(p1)?.Score ?? 0;
	}

	public static bool HasChanllengeLevelPassed(int p1)
	{
		return GameStaticVar.gamePlayer._0024YCe(p1) != null;
	}

	public static void UpdateRedPoint()
	{
		if (!IsFuncOpen(p1: false) || !IsActivityOpen())
		{
			return;
		}
		int activityId = GetActivityId();
		bool flag = false;
		if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_TianDiZhanJi, 0, out var p))
		{
			flag = true;
		}
		else if (activityId != p)
		{
			flag = true;
		}
		if (flag)
		{
			GameStaticVar.gamePlayer._0024aAD(GameFunctionType.GameFunctionType_TianDiZhanJi);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_TianDiZhanJi, 0, activityId);
		}
		bool flag2 = StrangeMazeUtil.HasExchangeNewGood(activityId);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_EXCHANGESTORE, flag2 ? 1 : 0);
		if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_TianDiZhanJi, 2, out p))
		{
			p = 0;
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_TianDiZhanJi, 2, 0);
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_STORY, (p == 0) ? 1 : 0);
		if (IsChallengeModeUnlocked(p1: false))
		{
			if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_TianDiZhanJi, 1, out p))
			{
				p = 0;
				GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_TianDiZhanJi, 1, 0);
			}
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_CHALLENGE, (p == 0) ? 1 : 0);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_CHALLENGE_EXCHANGESTORE, flag2 ? 1 : 0);
		}
	}

	public static void TryRemoveStoryRedPoint()
	{
		TryRemoveRedPoint(2, RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_STORY);
	}

	public static void TryRemoveChallengeRedPoint()
	{
		TryRemoveRedPoint(1, RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_CHALLENGE);
	}

	private static void TryRemoveRedPoint(int p1, RedPointSystem.E_UIList p2)
	{
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1, out var p3) && p3 == 0)
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_TianDiZhanJi, p1, 1);
			Singleton<RedPointSystem>.Instance._0024yPb(p2, 0);
		}
	}
}
