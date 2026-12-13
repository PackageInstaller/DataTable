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

	public static bool IsFuncOpen(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_TianDiZhanJi, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_TianDiZhanJi, out var _))
		{
			if (_1)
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
		return GameStaticVar.gamePlayer._0024OzD(configDataUnrealSeaSetting.EndID);
	}

	public static TimeSpan GetChallengeModeUnlockRemainingTime()
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = GetEntryConf();
		if (entryConf == null)
		{
			return TimeSpan.Zero;
		}
		int activityId = GetActivityId();
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(activityId);
		if (iLBOperationalActivityBase == null)
		{
			return TimeSpan.Zero;
		}
		DateTime dateTime = iLBOperationalActivityBase._0024RIe() + new TimeSpan(entryConf.DaysSinceFuncOpen, 0, 0, 0);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		return dateTime - currServerTime;
	}

	public static int GetChallengeModeUnlockRemainingDays()
	{
		return (int)Math.Ceiling(GetChallengeModeUnlockRemainingTime().TotalDays);
	}

	public static bool IsChallengeModeUnlocked(bool _1)
	{
		if (!IsStoryModeCompleted())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiNeedCompleteStoryMode);
			}
			return false;
		}
		int challengeModeUnlockRemainingDays = GetChallengeModeUnlockRemainingDays();
		if (challengeModeUnlockRemainingDays > 0)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_TianDiZhanJiChallengeTimeLocked), challengeModeUnlockRemainingDays));
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(bool _1 = false)
	{
		bool flag = GameStaticVar.gamePlayer._0024NdD() > 0;
		if (!flag & _1)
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
		int num = GameStaticVar.gamePlayer._0024NdD();
		if (num <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiEntryInfo(num);
	}

	public static TianDiZhanJiWaypointType GetStoryWaypointType4UI(ConfigDataUnrealSeaInfo _1)
	{
		if (_1 != null)
		{
			if (_1.DialogSectionId != 0)
			{
				ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1.DialogSectionId);
				if (configDataUnrealSeaDialogSectionInfo != null && ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataUnrealSeaDialogSectionInfo.DialogId) != null)
				{
					return TianDiZhanJiWaypointType.Dialog;
				}
				return TianDiZhanJiWaypointType.EmptyEvent;
			}
			if (_1.BattleSectionId != 0)
			{
				return TianDiZhanJiWaypointType.Battle;
			}
			if (_1.TreasureBoxSectionId != 0)
			{
				return TianDiZhanJiWaypointType.TreasureBox;
			}
		}
		return TianDiZhanJiWaypointType.EmptyEvent;
	}

	public static bool CanStartStoryWaypointEvent(int _1, bool _1 = true)
	{
		if (!IsFuncOpen(_1))
		{
			return false;
		}
		if (!IsActivityOpen() || GetEntryConf() == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024PzD(GetEntryConf().ActivityID, _1, out _2))
		{
			if (_1)
			{
				if (_2 == 7310)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiWaypointLocked);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
				}
			}
			return false;
		}
		return true;
	}

	public static bool HasRecord(int _1, int _1)
	{
		if (GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1, out var _2))
		{
			return _2.Contains(_1);
		}
		return false;
	}

	public static void AddRecord(int _1, int _1)
	{
		if (GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1, out var _2))
		{
			GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1);
		}
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		if (!_2.Contains(_1))
		{
			_2.Add(_1);
		}
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1, _2);
	}

	public static void RemoveRecord(int _1, int _1)
	{
		if (GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1, out var _2) && _2 != null && _2.Contains(_1))
		{
			_2.Remove(_1);
			GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1);
			GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1, _2);
		}
	}

	public static void ClearRecord(int _1)
	{
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1);
	}

	public static void ClearAllRecord()
	{
		GameStaticVar.gamePlayer._0024aZd(GameFunctionType.GameFunctionType_TianDiZhanJi);
	}

	public static int GetChallengeHistoryMaxScore()
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = GetEntryConf();
		if (entryConf == null)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024wBe(entryConf.ID)?.HistoryMaxScore ?? 0;
	}

	public static bool IsChanllengeLevelUnlock(int _1)
	{
		int unlockPreID = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1).UnlockPreID;
		if (unlockPreID <= 0)
		{
			return true;
		}
		return GameStaticVar.gamePlayer._0024WBe(unlockPreID) != null;
	}

	public static bool CanChanllengeLevelSweep(int _1)
	{
		return GameStaticVar.gamePlayer._0024WBe(_1) != null;
	}

	public static int GetChanllengeLevelScore(int _1)
	{
		return GameStaticVar.gamePlayer._0024WBe(_1)?.Score ?? 0;
	}

	public static bool HasChanllengeLevelPassed(int _1)
	{
		return GameStaticVar.gamePlayer._0024WBe(_1) != null;
	}

	public static void UpdateRedPoint()
	{
		if (!IsFuncOpen(_1: false) || !IsActivityOpen())
		{
			return;
		}
		int activityId = GetActivityId();
		bool flag = false;
		if (!GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_TianDiZhanJi, 0, out var ))
		{
			flag = true;
		}
		else if (activityId != )
		{
			flag = true;
		}
		if (flag)
		{
			GameStaticVar.gamePlayer._0024yzd(GameFunctionType.GameFunctionType_TianDiZhanJi);
			GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_TianDiZhanJi, 0, activityId);
		}
		bool flag2 = StrangeMazeUtil.HasExchangeNewGood(activityId);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_EXCHANGESTORE, flag2 ? 1 : 0);
		if (!GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_TianDiZhanJi, 2, out ))
		{
			 = 0;
			GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_TianDiZhanJi, 2, 0);
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_STORY, ( == 0) ? 1 : 0);
		if (IsChallengeModeUnlocked(_1: false))
		{
			if (!GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_TianDiZhanJi, 1, out ))
			{
				 = 0;
				GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_TianDiZhanJi, 1, 0);
			}
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_CHALLENGE, ( == 0) ? 1 : 0);
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI_CHALLENGE_EXCHANGESTORE, flag2 ? 1 : 0);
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

	private static void TryRemoveRedPoint(int _1, RedPointSystem.E_UIList _1)
	{
		if (GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1, out var _2) && _2 == 0)
		{
			GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1);
			GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_TianDiZhanJi, _1, 1);
			Singleton<RedPointSystem>.Instance._0024Qpb(_1, 0);
		}
	}
}
