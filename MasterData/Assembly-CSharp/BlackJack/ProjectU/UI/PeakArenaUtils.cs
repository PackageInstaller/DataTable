using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class PeakArenaUtils
{
	public static EquipSeparatorType GetPeakArenaEquipSeparatorType(bool p1)
	{
		if (!p1)
		{
			return ConfigDataEquipSeparatorTypeInfo.PVPConst.ESType;
		}
		return ConfigDataEquipSeparatorTypeInfo.PVPOldWorldConst.ESType;
	}

	public static ConfigDataPeakArenaSeasonInfo PrevSeasonCfg()
	{
		ConfigDataPeakArenaSeasonInfo result = null;
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = DateTime.MinValue;
		foreach (ConfigDataPeakArenaSeasonInfo value in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo().Values)
		{
			if (value.FinishDate < currServerTime && value.FinishDate > dateTime)
			{
				dateTime = value.FinishDate;
				result = value;
			}
		}
		return result;
	}

	public static ConfigDataPeakArenaSeasonInfo NextSeasonCfg()
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		Dictionary<int, ConfigDataPeakArenaSeasonInfo> allConfigDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo();
		long num = long.MaxValue;
		ConfigDataPeakArenaSeasonInfo result = null;
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in allConfigDataPeakArenaSeasonInfo)
		{
			TimeSpan timeSpan = item.Value.StartDate - currServerTime;
			if (timeSpan.Ticks > 0 && timeSpan.Ticks <= num)
			{
				result = item.Value;
				num = timeSpan.Ticks;
			}
		}
		return result;
	}

	public static bool IsFuncOpen(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArena, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PeakArena, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArena);
			}
			return false;
		}
		return true;
	}

	public static bool IsPlusFuncOpen(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArena, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PeakArenaPlus, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaPlus);
			}
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = PeakArenaHelper._0024Jkb(currServerTime);
		if (configDataPeakArenaSeasonInfo == null || !configDataPeakArenaSeasonInfo.PlusModeIsOpen)
		{
			return false;
		}
		if (!PeakArenaHelper._0024kkb(currServerTime))
		{
			return false;
		}
		return true;
	}

	public static bool IsSeasonOpen(bool p1 = true)
	{
		int p2 = GameStaticVar.gamePlayer._0024QAe();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p2);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (currServerTime < configDataPeakArenaSeasonInfo.StartDate)
		{
			if (p1)
			{
				string arg = ConfigDataUtils._0024Shb(configDataPeakArenaSeasonInfo.DescStrKey);
				TimeSpan p3 = configDataPeakArenaSeasonInfo.StartDate - currServerTime;
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaSeasonComingSoon), arg, UIUtility.TimeSpanToStringJustDay(p3)));
			}
			return false;
		}
		if (currServerTime >= configDataPeakArenaSeasonInfo.FinishDate)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSeasonEnd);
			}
			return false;
		}
		return true;
	}

	public static bool IsMyTeamOk(bool p1 = true)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
		if (peakArenaPlayerInfo == null)
		{
			return true;
		}
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
		if (configDataPeakArenaDanInfo == null || !configDataPeakArenaDanInfo.IsTeamCheck)
		{
			return true;
		}
		if (!GameStaticVar.gamePlayer._0024bbe(22, out var p2))
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
			}
			return false;
		}
		return true;
	}

	public static bool IsReinforceFull()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
		if (configDataPeakArenaDanInfo == null || !configDataPeakArenaDanInfo.IsTeamCheck)
		{
			return true;
		}
		if (peakArenaPlayerInfo.SelectedReInforceIds.Count < ConstDefine.ReinforceHeroNum)
		{
			return false;
		}
		return true;
	}

	public static bool IsMyTeamBuildComplete(bool p1 = true)
	{
		if (!GameStaticVar.gamePlayer._0024bbe(22, out var p2))
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
			}
			return false;
		}
		return true;
	}

	public static bool CanMatch(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaMatch, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PeakArenaMatch, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaMatch);
			}
			return false;
		}
		return true;
	}

	public static bool CanMatchLeisure(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaMatchLeisure, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PeakArenaMatchLeisure, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaMatchLeisure);
			}
			return false;
		}
		return true;
	}

	public static bool CanMatchPeakPlus(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaMatch, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PeakArenaMatch, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaMatch);
			}
			return false;
		}
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
		int num = (IsOldWorldFuncOpen(p1: false) ? configDataPeakArenaSeasonInfo.OldWorldNeedGrade : configDataPeakArenaSeasonInfo.PlusNeedGrade);
		if (peakArenaPlayerInfo.Grade < num)
		{
			if (p1)
			{
				ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(num);
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_peakPlusChallengeBlockTip.GetString(), configDataPeakArenaDanInfo?.Name ?? ""));
			}
			return false;
		}
		return true;
	}

	public static bool IsOldWorldFuncOpen(bool p1 = true, bool p2 = false)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArena, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PeakArenaOldWorld, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaOldWorld);
			}
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = PeakArenaHelper._0024Jkb(currServerTime);
		if (configDataPeakArenaSeasonInfo == null || !configDataPeakArenaSeasonInfo.OldWorldModeIsOpen)
		{
			return false;
		}
		if (p2)
		{
			return configDataPeakArenaSeasonInfo.OldWorldModeIsOpen;
		}
		if (!PeakArenaHelper._0024kkb(currServerTime))
		{
			return false;
		}
		return true;
	}

	public static bool CanMatchPeakOldWorld(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaMatch, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PeakArenaMatch, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaMatch);
			}
			return false;
		}
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
		int oldWorldNeedGrade = configDataPeakArenaSeasonInfo.OldWorldNeedGrade;
		if (peakArenaPlayerInfo.Grade < oldWorldNeedGrade)
		{
			if (p1)
			{
				ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(oldWorldNeedGrade);
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_peakPlusChallengeBlockTip.GetString(), configDataPeakArenaDanInfo?.Name ?? ""));
			}
			return false;
		}
		return true;
	}

	public static bool IsMyTeamOkForOldWorld(bool p1 = true)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
		if (peakArenaPlayerInfo == null)
		{
			return true;
		}
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
		if (configDataPeakArenaDanInfo == null || !configDataPeakArenaDanInfo.IsTeamCheck)
		{
			return true;
		}
		if (!GameStaticVar.gamePlayer._0024bbe(75, out var p2))
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
			}
			return false;
		}
		return true;
	}

	public static bool IsMatchTime()
	{
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		DateTime currServerTime = PeakArenaDataUtils.GetCurrServerTime();
		DateTime dateTime = currServerTime.Date + configDataPeakArenaSeasonInfo.MatchStartHour;
		DateTime dateTime2 = currServerTime.Date + configDataPeakArenaSeasonInfo.MatchFinishHour;
		if (dateTime2 == dateTime || (dateTime2 > dateTime && currServerTime.TimeOfDay > dateTime.TimeOfDay && currServerTime.TimeOfDay < dateTime2.TimeOfDay))
		{
			return true;
		}
		return false;
	}

	public static bool CanGetDanRwd(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaGetDanRwd, p1))
		{
			return false;
		}
		return true;
	}

	public static bool CanGetFirstRwd(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaGetFirstRwd, p1))
		{
			return false;
		}
		return true;
	}

	public static void PlayBackReport(ulong p1, PeakArenaBattleReportPlaybackSource p2, bool p3 = true, int p4 = 0)
	{
		if (p1 == 0 || !IsFuncOpen())
		{
			return;
		}
		Debug.Log("回放战报" + p1);
		Action action = () =>
		{
			new PeakArenaBattleReportBattleDataReqNetTask(p1).Send((PeakArenaBattleReportBattleDataReqNetTask peakArenaBattleReportBattleDataReqNetTask) =>
			{
				if (peakArenaBattleReportBattleDataReqNetTask.Result == 0)
				{
					PlayBackReport(peakArenaBattleReportBattleDataReqNetTask.BattleReport, p2, p3: true, p4);
				}
			});
		};
		if (p3)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildArenaBattleShared), action, null);
		}
		else
		{
			action();
		}
	}

	public static void PlayBackReport(PeakArenaBattleReport p1, PeakArenaBattleReportPlaybackSource p2, bool p3 = true, int p4 = 0)
	{
		if (p1 == null || p1.ReportInfo == null || p1.BattleRecord == null)
		{
			Debug.LogError("PeakArena playback report is null");
		}
		else
		{
			if (!IsFuncOpen())
			{
				return;
			}
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024cbe(projectUPlayerContext.GamePlayer._0024qkD()))
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(8946));
				return;
			}
			if (p1.BattleRecord.m_isGiveUp && p1.BattleRecord.m_battleState <= 4)
			{
				string text = GameStaticVar.gamePlayer._0024qkD();
				if (p1.ReportInfo.AttackerInfo.UserId == text)
				{
					if (p1.ReportInfo.WinUserId == text)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_2);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_1);
					}
				}
				else if (p1.ReportInfo.DefenderInfo.UserId == text)
				{
					if (p1.ReportInfo.WinUserId == text)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_2);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_1);
					}
				}
				else if (p1.ReportInfo.WinUserId == p1.ReportInfo.AttackerInfo.UserId)
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaCommonTips_3), p1.ReportInfo.DefenderInfo.Name));
				}
				else
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaCommonTips_3), p1.ReportInfo.AttackerInfo.Name));
				}
				return;
			}
			Action action = () =>
			{
				BattleReplayContext p5 = new BattleReplayContext
				{
					battleType = (BattleType)p1.ReportInfo.BattleType,
					battleRecord = p1.BattleRecord,
					battleSceneId = p1.BattleRecord.m_battleSceneId,
					skipPreCutScene = true,
					skipPostCutScene = false,
					skipDialog = false,
					isReplayReport = true,
					peakArenaReport = p1,
					reportSource = (int)p2,
					customParam = p4
				};
				Singleton<BattleManager>.Instance.StartBattle(p5, p2: false);
			};
			ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
			if ((configDataVersionInfo != null && configDataVersionInfo.Value != p1.BattleRecord.m_version) & p3)
			{
				MessageBox.Show(StringTableId.StringTableId_ArenaBattleReportVersionNotMatching, action, null);
			}
			else
			{
				action();
			}
		}
	}

	public static bool NeedShowStars(this ConfigDataPeakArenaDanInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1.BaselineStar > 0;
	}

	public static bool IsPeakArenaShowRedPoint()
	{
		if (!IsFuncOpen(p1: false))
		{
			return false;
		}
		if (!IsSeasonOpen(p1: false))
		{
			return false;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = GameStaticVar.gamePlayer._0024dGD();
		if (peakArenaSeasonInfo != null && CanGetFirstRwd(p1: false) && !PeakArenaHelper._0024kkb(GameStaticVar.playerContext.GetCurrServerTime()) && peakArenaSeasonInfo.WeekFirstWinRewardStatus > 0)
		{
			return true;
		}
		if (peakArenaSeasonInfo != null && CanGetDanRwd(p1: false))
		{
			List<int> reachGradeRewardAcquired = peakArenaSeasonInfo.ReachGradeRewardAcquired;
			for (int i = 0; i < reachGradeRewardAcquired.Count; i++)
			{
				if (reachGradeRewardAcquired.get_Item(i) > 0)
				{
					ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(reachGradeRewardAcquired.get_Item(i));
					if (configDataPeakArenaDanInfo != null && configDataPeakArenaDanInfo.FirstDanRewardDropId > 0)
					{
						return true;
					}
				}
			}
		}
		if (peakArenaSeasonInfo != null && IsPlusFuncOpen(p1: false))
		{
			if (GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_PeakArenaPlus).Any((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024ije()))
			{
				return true;
			}
			int p = GameStaticVar.gamePlayer._0024QAe();
			if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_PeakArenaPlus, p, out var p2) || p2 == 0)
			{
				return true;
			}
		}
		if (PeakArenaSeasonDataUtils.UpdateAnySeasonHeroDataRedPoint())
		{
			return true;
		}
		return false;
	}

	public static void AttachGradeIcon(int p1, Transform p2, bool p3 = false)
	{
		if (p2 == null)
		{
			return;
		}
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1);
		if (configDataPeakArenaDanInfo == null)
		{
			return;
		}
		PeakArenaGradeIconUIController peakArenaGradeIconUIController = null;
		for (int num = p2.childCount - 1; num >= 0; num--)
		{
			PeakArenaGradeIconUIController component = p2.GetChild(num).GetComponent<PeakArenaGradeIconUIController>();
			if (component != null)
			{
				if (component.IsSamePath(configDataPeakArenaDanInfo.IconPrefab))
				{
					component.SetNumText(configDataPeakArenaDanInfo.MinorLv);
					component.SetActiveSafely(p2: true);
					peakArenaGradeIconUIController = component;
				}
				else if (p3)
				{
					UnityEngine.Object.Destroy(component.gameObject);
				}
				else
				{
					component.SetActiveSafely(p2: false);
				}
			}
		}
		if (peakArenaGradeIconUIController == null)
		{
			CreateGradeIconPrefab(p1, p2);
		}
	}

	public static PeakArenaGradeIconUIController CreateGradeIconPrefab(int p1, Transform p2)
	{
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1);
		if (configDataPeakArenaDanInfo != null)
		{
			GameObject gameObject = AssetUtility.GetAsset(configDataPeakArenaDanInfo.IconPrefab) as GameObject;
			if (gameObject != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, p2);
				if (gameObject2 != null)
				{
					PeakArenaGradeIconUIController component = gameObject2.GetComponent<PeakArenaGradeIconUIController>();
					(gameObject2.transform as RectTransform).anchoredPosition = Vector2.zero;
					component.Init(configDataPeakArenaDanInfo.IconPrefab);
					component.SetNumText(configDataPeakArenaDanInfo.MinorLv);
				}
			}
		}
		return null;
	}

	public static string GetBattleModeName(BattleType p1, int p2 = 0)
	{
		switch (p1)
		{
		case BattleType.BattleType_FastMatchingArena:
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaCommonTips_8);
		case BattleType.BattleType_PeakArena:
			if (p2._0024OEb())
			{
				return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaCommonTips_10);
			}
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaCommonTips_9);
		case BattleType.BattleType_PeakArenaPlus:
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlusModeName);
		case BattleType.BattleType_PeakArenaOldWorld:
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaOldWorldTitle1);
		default:
			return p1.ToString();
		}
	}

	public static ConfigDataPeakArenaBattleInfo GetBattleInfoByBattleSceneID(int p1)
	{
		foreach (ConfigDataPeakArenaBattleInfo value in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaBattleInfo().Values)
		{
			if (value.BattleScene_ID == p1)
			{
				return value;
			}
		}
		return null;
	}

	public static string GetKORankString(int p1, bool p2)
	{
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOGrade);
		switch (p1)
		{
		case 1:
			return string.Format(format, "256");
		case 2:
			return string.Format(format, "128");
		case 3:
			return string.Format(format, "64");
		case 4:
			return string.Format(format, "32");
		case 5:
			return string.Format(format, "16");
		case 6:
			return string.Format(format, "8");
		case 7:
			return string.Format(format, "4");
		case 8:
			if (p2)
			{
				return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOSecond);
			}
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOFinal);
		case 9:
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOChampion);
		default:
			return "";
		}
	}

	public static int GetKORank(int p1)
	{
		return (int)Math.Pow(2.0, 9 - p1);
	}

	public static string GetKORoundString(int p1)
	{
		return p1 switch
		{
			1 => "256", 
			2 => "128", 
			3 => "64", 
			4 => "32", 
			5 => "16", 
			6 => "8", 
			7 => "4", 
			8 => "2", 
			_ => "", 
		};
	}

	public static string MakeKORoundRaceString(int p1)
	{
		string result = "";
		if (p1 <= 6)
		{
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORace), GetKORoundString(p1), GetKORoundString(p1 + 1));
		}
		else
		{
			switch (p1)
			{
			case 7:
				result = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOHFinal);
				break;
			case 8:
				result = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOFinal);
				break;
			}
		}
		return result;
	}

	public static void WatchBattle(int p1)
	{
		new PeakArenaBattleLiveRoomMatchInfoReqNetTask(p1).Send((PeakArenaBattleLiveRoomMatchInfoReqNetTask peakArenaBattleLiveRoomMatchInfoReqNetTask) =>
		{
			if (peakArenaBattleLiveRoomMatchInfoReqNetTask.Result == 0)
			{
				WatchBattle(peakArenaBattleLiveRoomMatchInfoReqNetTask.RoomId);
			}
		});
	}

	public static void WatchBattle(ulong p1)
	{
		new PeakArenaBattleLiveRoomJoinReqNetTask(p1).Send((PeakArenaBattleLiveRoomJoinReqNetTask peakArenaBattleLiveRoomJoinReqNetTask) =>
		{
			if (peakArenaBattleLiveRoomJoinReqNetTask.Result == 0)
			{
				Singleton<BattleManager>.Instance.StartLiveRoomBattle();
			}
		});
	}

	public static void LeaveWatchBattle(ulong p1)
	{
		new PeakArenaBattleLiveRoomQuitReqNetTask(p1).Send((PeakArenaBattleLiveRoomQuitReqNetTask peakArenaBattleLiveRoomQuitReqNetTask) =>
		{
			if (peakArenaBattleLiveRoomQuitReqNetTask.Result == 0)
			{
				Singleton<BattleManager>.Instance.EndLiveRoomBattle();
			}
		});
	}

	public static void ComparePracticeBattle(UserSummary p1, ArenaBattleMode p2, bool p3)
	{
		if (p1 == null)
		{
			return;
		}
		if (!p3)
		{
			if (!IsFuncOpen())
			{
				return;
			}
		}
		else if (!CanMultiMatch() && !IsPlusFuncOpen())
		{
			return;
		}
		if (p3)
		{
			WaitPVPReplyUITask.StartTaskWithNet(p1, p2, BattleType.BattleType_PeakArenaPlus, 1);
		}
		else
		{
			WaitPVPReplyUITask.StartTaskWithNet(p1, p2, BattleType.BattleType_PeakArena, 1);
		}
	}

	public static string GetOpponent(this PeakArenaPlayOffMatchupInfo p1, string p2)
	{
		PeakArenaPlayOffPlayerInfo peakArenaPlayOffPlayerInfo = null;
		if (p1.PlayerOnLeft != null && p1.PlayerOnLeft.UserId == p2)
		{
			peakArenaPlayOffPlayerInfo = p1.PlayerOnRight;
		}
		else if (p1.PlayerOnRight != null && p1.PlayerOnRight.UserId == p2)
		{
			peakArenaPlayOffPlayerInfo = p1.PlayerOnLeft;
		}
		if (peakArenaPlayOffPlayerInfo == null)
		{
			return "";
		}
		return peakArenaPlayOffPlayerInfo.UserId;
	}

	public static bool IsShowGuideToSpareTeam()
	{
		if (!IsFuncOpen(p1: false))
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (PeakArenaHelper._0024Jkb(currServerTime) == null || !PeakArenaHelper._0024kkb(currServerTime))
		{
			Debug.Log("[PeakArenaUtils]IsShowGuideToSpareTeam=false for time not in Season");
			return false;
		}
		if (GameStaticVar.gamePlayer._0024qZd() == ArenaKnockoutsGroupType.GroupNone)
		{
			Debug.Log("[PeakArenaUtils]IsShowGuideToSpareTeam=false for player not in group");
			return false;
		}
		string arg = GameStaticVar.gamePlayer._0024qkD();
		if (PlayerPrefs.HasKey($"Player_{arg}_PeakArena_IsShowGuideToSpareTeam"))
		{
			Debug.Log("[PeakArenaUtils]IsShowGuideToSpareTeam=false for already guided");
			return false;
		}
		GameStaticVar.gamePlayer._0024yAe(out List<int> p, out p, out var p2, out p);
		if (p2 != null && p2.Count > 0)
		{
			Debug.Log("[PeakArenaUtils]IsShowGuideToSpareTeam=false for spareTeam not empty");
			return false;
		}
		return true;
	}

	public static void SetFlagGuideToSpareTeam()
	{
		string arg = GameStaticVar.gamePlayer._0024qkD();
		PlayerPrefs.SetInt($"Player_{arg}_PeakArena_IsShowGuideToSpareTeam", 1);
	}

	public static void ClearFlagGuideToSpareTeam()
	{
		string arg = GameStaticVar.gamePlayer._0024qkD();
		PlayerPrefs.DeleteKey($"Player_{arg}_PeakArena_IsShowGuideToSpareTeam");
	}

	public static bool IsWinner(this PeakArenaPlayOffMatchupInfo p1)
	{
		string text = GameStaticVar.gamePlayer._0024qkD();
		if (p1.WinnerId == text)
		{
			return true;
		}
		if (!p1.GetOpponent(text)._0024mkb())
		{
			return true;
		}
		return false;
	}

	public static void ModifyPlayerInfo(PeakArenaBattleReport p1)
	{
		if (p1 == null)
		{
			return;
		}
		PeakArenaPlayerSimpleInfo attackerInfo = p1.ReportInfo.AttackerInfo;
		PeakArenaPlayerSimpleInfo defenderInfo = p1.ReportInfo.DefenderInfo;
		long headIcon = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallCharacterId) << 16;
		bool flag = p1.BattleRecord._0024hfb(attackerInfo.UserId);
		Dictionary<int, ConfigDataBattleReportWallPlayerName> allConfigDataBattleReportWallPlayerName = ConfigDataLoader.Instance.GetAllConfigDataBattleReportWallPlayerName();
		string text = ((allConfigDataBattleReportWallPlayerName != null && allConfigDataBattleReportWallPlayerName.Count > 0) ? ConfigDataUtils._0024Shb(allConfigDataBattleReportWallPlayerName.get_Item(0).NameStrKey) : string.Empty);
		string text2 = ((allConfigDataBattleReportWallPlayerName != null && allConfigDataBattleReportWallPlayerName.Count > 4) ? ConfigDataUtils._0024Shb(allConfigDataBattleReportWallPlayerName.get_Item(4).NameStrKey) : text);
		attackerInfo.Name = (flag ? text : text2);
		attackerInfo.HeadIcon = headIcon;
		defenderInfo.Name = (flag ? text2 : text);
		defenderInfo.HeadIcon = headIcon;
		foreach (PlayerTeamBattleFormationInfo playerFormation in p1.BattleRecord.m_playerFormationList)
		{
			if (playerFormation.m_playerInfo.UserId == attackerInfo.UserId)
			{
				playerFormation.m_playerInfo.Name = attackerInfo.Name;
				playerFormation.m_playerInfo.HeadIcon = attackerInfo.HeadIcon;
				playerFormation.m_playerInfo.BattleShowIcon = attackerInfo.BattleShowIcon;
			}
			else if (playerFormation.m_playerInfo.UserId == defenderInfo.UserId)
			{
				playerFormation.m_playerInfo.Name = defenderInfo.Name;
				playerFormation.m_playerInfo.HeadIcon = defenderInfo.HeadIcon;
				playerFormation.m_playerInfo.BattleShowIcon = defenderInfo.BattleShowIcon;
			}
		}
	}

	public static void QueryBattleReport(ulong p1, Action<PeakArenaBattleReport> p2 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !projectUPlayerContext.GamePlayer._0024gYD(p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchIdError);
			return;
		}
		new PeakArenaBattleReportBattleDataReqNetTask(p1).Send((PeakArenaBattleReportBattleDataReqNetTask peakArenaBattleReportBattleDataReqNetTask) =>
		{
			if (p2 != null)
			{
				p2((peakArenaBattleReportBattleDataReqNetTask.Result == 0) ? peakArenaBattleReportBattleDataReqNetTask.BattleReport : null);
			}
		});
	}

	public static void PlayBackReport(BattleReportSharedCommonInfo p1, PeakArenaBattleReportPlaybackSource p2, bool p3 = true)
	{
		if (p1 == null || p1.InstanceId == 0)
		{
			return;
		}
		CommonBattleRecordGetReqNetTask commonBattleRecordGetReqNetTask = new CommonBattleRecordGetReqNetTask(p1.InstanceId);
		commonBattleRecordGetReqNetTask.EventOnStop += (Task task) =>
		{
			CommonBattleRecordGetReqNetTask netTask = task as CommonBattleRecordGetReqNetTask;
			if (netTask.IsNetworkError)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(netTask.Result));
			}
			else if (netTask.Result == 0)
			{
				Action action = () =>
				{
					BattleReplayContext p4 = new BattleReplayContext
					{
						battleType = p1.BattleType,
						battleRecord = netTask.BattleReport,
						battleSceneId = netTask.BattleReport.m_battleSceneId,
						skipDialog = false,
						skipPreCutScene = true,
						skipPostCutScene = false,
						isReplayReport = true,
						reportSource = (int)p2,
						commonReport = p1,
						isArena = false
					};
					if (netTask.BattleReport == null || netTask.BattleReport.m_fightCmdList == null || netTask.BattleReport.m_fightCmdList.Count < 1)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_11);
					}
					else
					{
						Singleton<BattleManager>.Instance.StartBattle(p4, p2: false);
					}
				};
				ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
				if ((configDataVersionInfo != null && configDataVersionInfo.Value != netTask.BattleReport.m_version) & p3)
				{
					MessageBox.Show(StringTableId.StringTableId_ArenaBattleReportVersionNotMatching, action, null);
				}
				else
				{
					action();
				}
			}
		};
		commonBattleRecordGetReqNetTask.Start();
	}

	public static void TryShowGodDemonConflictTip(int p1, List<int> p2, PeakArenaPlayerData p3)
	{
		if (IsTeamGodDemonConflict(p1, p2, p3, out var p4, out var p5))
		{
			string[] value = p5.Select((int p6) => ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p6).Name).ToArray();
			string arg = string.Join(" ", value);
			string name = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p4).Name;
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonConflict.GetString(), arg, name), TipWindowUITask.TipType.Loop);
		}
	}

	public static void TryShowGodDemonNotFull(int p1, PeakArenaPlayerData p2)
	{
		if (GodDemonUIUtil.IsGodDemon(p1))
		{
			PeakArenaHeroData peakArenaHeroData = p2.presentHeros.FirstOrDefault((PeakArenaHeroData peakArenaHeroData2) => peakArenaHeroData2.heroId == p1);
			if (peakArenaHeroData != null && !GodDemonUIUtil.IsSlotFull(peakArenaHeroData.charInfo))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GodDemonNotFull);
			}
		}
	}

	public static bool IsTeamGodDemonConflict(int p1, List<int> p2, PeakArenaPlayerData p3, out int p4, out List<int> p5)
	{
		p4 = 0;
		p5 = new List<int>();
		if (p3 == null)
		{
			return false;
		}
		PeakArenaHeroData peakArenaHeroData = p3.presentHeros.FirstOrDefault((PeakArenaHeroData peakArenaHeroData3) => peakArenaHeroData3.heroId == p1);
		if (peakArenaHeroData == null || peakArenaHeroData.isMercenary)
		{
			return false;
		}
		bool flag = GodDemonUIUtil.IsGodDemon(p1);
		List<int> list = p3.chooseHeros.Concat(p2.Where((int num) => num != p1)).ToList();
		if (flag)
		{
			IEnumerable<int> first = peakArenaHeroData.charInfo?.GodDemonInfo?.GodDemonAttackLinks?.Values.Select((CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo) => charInstanceGodDemonSlotInfo.JoinCharId) ?? Enumerable.Empty<int>();
			IEnumerable<int> second = peakArenaHeroData.charInfo?.GodDemonInfo?.GodDemonDefendLinks?.Values.Select((CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo) => charInstanceGodDemonSlotInfo.JoinCharId) ?? Enumerable.Empty<int>();
			List<int> list2 = first.Concat(second).Intersect(list).ToList();
			if (list2.Any())
			{
				p4 = p1;
				p5.AddRange(list2);
				return true;
			}
		}
		else
		{
			foreach (int chooseHeroId in list)
			{
				if (!GodDemonUIUtil.IsGodDemon(chooseHeroId))
				{
					continue;
				}
				PeakArenaHeroData peakArenaHeroData2 = p3.presentHeros.FirstOrDefault((PeakArenaHeroData peakArenaHeroData3) => peakArenaHeroData3.heroId == chooseHeroId);
				if (peakArenaHeroData2 != null)
				{
					IEnumerable<int> first2 = peakArenaHeroData2.charInfo?.GodDemonInfo?.GodDemonAttackLinks?.Values.Select((CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo) => charInstanceGodDemonSlotInfo.JoinCharId) ?? Enumerable.Empty<int>();
					IEnumerable<int> second2 = peakArenaHeroData2.charInfo?.GodDemonInfo?.GodDemonDefendLinks?.Values.Select((CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo) => charInstanceGodDemonSlotInfo.JoinCharId) ?? Enumerable.Empty<int>();
					if (first2.Concat(second2).Contains(p1))
					{
						p4 = chooseHeroId;
						p5.Add(p1);
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool IsExtraScoreActivityValid(out ILBOperationalActivityBase p1, out bool p2)
	{
		p2 = false;
		p1 = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_PeakArenaExtraScore);
		if (p1 == null)
		{
			return false;
		}
		p2 = p1._0024ike(GameStaticVar.playerContext.GetCurrServerTime());
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1._0024eke());
		if (configDataOperationalActivityInfo == null || !p2)
		{
			return false;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
		foreach (ActivityParam operationalActivityParm in configDataOperationalActivityInfo.OperationalActivityParms)
		{
			ConfigDataPeakArenaExtraScoreActivityInfo configDataPeakArenaExtraScoreActivityInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaExtraScoreActivityInfo(operationalActivityParm.P1);
			if (configDataPeakArenaExtraScoreActivityInfo != null && peakArenaPlayerInfo.Grade >= configDataPeakArenaExtraScoreActivityInfo.MinGrade && peakArenaPlayerInfo.Grade <= configDataPeakArenaExtraScoreActivityInfo.MaxGrade)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsProtectStarActivityValid(out ILBOperationalActivityBase p1, out int p2, out bool p3)
	{
		p3 = false;
		p2 = GameStaticVar.gamePlayer._0024DYD();
		p1 = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_PeakArenaProtectStar);
		if (p1 == null)
		{
			return false;
		}
		p3 = p1._0024ike(GameStaticVar.playerContext.GetCurrServerTime());
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1._0024eke());
		if (configDataOperationalActivityInfo == null || !p3 || p2 <= 0)
		{
			return false;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
		foreach (ActivityParam operationalActivityParm in configDataOperationalActivityInfo.OperationalActivityParms)
		{
			ConfigDataPeakArenaProtectStarActivityInfo configDataPeakArenaProtectStarActivityInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaProtectStarActivityInfo(operationalActivityParm.P1);
			if (configDataPeakArenaProtectStarActivityInfo != null && peakArenaPlayerInfo.Grade >= configDataPeakArenaProtectStarActivityInfo.MinGrade && peakArenaPlayerInfo.Grade <= configDataPeakArenaProtectStarActivityInfo.MaxGrade)
			{
				return true;
			}
		}
		return false;
	}

	public static void RefreshCountDownTagState(GameObject p1 = null)
	{
		if (!(p1 == null))
		{
			IsExtraScoreActivityValid(out var p2, out var p3);
			IsProtectStarActivityValid(out p2, out var _, out var p5);
			p1.SetActiveSafely(p3 | p5);
		}
	}

	public static bool CanMultiMatch()
	{
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		if (configDataPeakArenaSeasonInfo == null || !configDataPeakArenaSeasonInfo.MultipleMatchIsOpen)
		{
			return false;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
		if (peakArenaPlayerInfo == null || peakArenaPlayerInfo.Grade < configDataPeakArenaSeasonInfo.MultipleNeedGrade)
		{
			return false;
		}
		return true;
	}

	public static bool CheckBoxExclusive(int p1, int p2)
	{
		ConfigDataPeakArenaSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSetupInfo().FirstOrDefault().Value;
		if (value == null)
		{
			return true;
		}
		if (p1 != 0 && value.BoxExclusiveCharIds.Contains(p1))
		{
			return false;
		}
		if (p2 != 0 && value.BoxExclusiveReinforceIds.Contains(p2))
		{
			return false;
		}
		return true;
	}
}
