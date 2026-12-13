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
	public static EquipSeparatorType GetPeakArenaEquipSeparatorType(bool _1)
	{
		if (!_1)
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

	public static bool IsFuncOpen(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArena, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_PeakArena, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArena);
			}
			return false;
		}
		return true;
	}

	public static bool IsPlusFuncOpen(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArena, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_PeakArenaPlus, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaPlus);
			}
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = PeakArenaHelper._0024DJb(currServerTime);
		if (configDataPeakArenaSeasonInfo == null || !configDataPeakArenaSeasonInfo.PlusModeIsOpen)
		{
			return false;
		}
		if (!PeakArenaHelper._0024eJb(currServerTime))
		{
			return false;
		}
		return true;
	}

	public static bool IsSeasonOpen(bool _1 = true)
	{
		int num = GameStaticVar.gamePlayer._0024OZD();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (currServerTime < configDataPeakArenaSeasonInfo.StartDate)
		{
			if (_1)
			{
				string arg = ConfigDataUtils._0024MGb(configDataPeakArenaSeasonInfo.DescStrKey);
				TimeSpan timeSpan = configDataPeakArenaSeasonInfo.StartDate - currServerTime;
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaSeasonComingSoon), arg, UIUtility.TimeSpanToStringJustDay(timeSpan)));
			}
			return false;
		}
		if (currServerTime >= configDataPeakArenaSeasonInfo.FinishDate)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSeasonEnd);
			}
			return false;
		}
		return true;
	}

	public static bool IsMyTeamOk(bool _1 = true)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024AFD();
		if (peakArenaPlayerInfo == null)
		{
			return true;
		}
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
		if (configDataPeakArenaDanInfo == null || !configDataPeakArenaDanInfo.IsTeamCheck)
		{
			return true;
		}
		if (!GameStaticVar.gamePlayer._0024zZD(22, out var _2))
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return false;
		}
		return true;
	}

	public static bool IsReinforceFull()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024AFD();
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

	public static bool IsMyTeamBuildComplete(bool _1 = true)
	{
		if (!GameStaticVar.gamePlayer._0024zZD(22, out var _2))
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return false;
		}
		return true;
	}

	public static bool CanMatch(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaMatch, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_PeakArenaMatch, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaMatch);
			}
			return false;
		}
		return true;
	}

	public static bool CanMatchLeisure(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaMatchLeisure, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_PeakArenaMatchLeisure, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaMatchLeisure);
			}
			return false;
		}
		return true;
	}

	public static bool CanMatchPeakPlus(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaMatch, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_PeakArenaMatch, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaMatch);
			}
			return false;
		}
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024AFD();
		int num = (IsOldWorldFuncOpen(_1: false) ? configDataPeakArenaSeasonInfo.OldWorldNeedGrade : configDataPeakArenaSeasonInfo.PlusNeedGrade);
		if (peakArenaPlayerInfo.Grade < num)
		{
			if (_1)
			{
				ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(num);
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_peakPlusChallengeBlockTip.GetString(), configDataPeakArenaDanInfo?.Name ?? ""));
			}
			return false;
		}
		return true;
	}

	public static bool IsOldWorldFuncOpen(bool _1 = true, bool _1 = false)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArena, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_PeakArenaOldWorld, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaOldWorld);
			}
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = PeakArenaHelper._0024DJb(currServerTime);
		if (configDataPeakArenaSeasonInfo == null || !configDataPeakArenaSeasonInfo.OldWorldModeIsOpen)
		{
			return false;
		}
		if (_1)
		{
			return configDataPeakArenaSeasonInfo.OldWorldModeIsOpen;
		}
		if (!PeakArenaHelper._0024eJb(currServerTime))
		{
			return false;
		}
		return true;
	}

	public static bool CanMatchPeakOldWorld(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaMatch, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_PeakArenaMatch, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PeakArenaMatch);
			}
			return false;
		}
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024AFD();
		int oldWorldNeedGrade = configDataPeakArenaSeasonInfo.OldWorldNeedGrade;
		if (peakArenaPlayerInfo.Grade < oldWorldNeedGrade)
		{
			if (_1)
			{
				ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(oldWorldNeedGrade);
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_peakPlusChallengeBlockTip.GetString(), configDataPeakArenaDanInfo?.Name ?? ""));
			}
			return false;
		}
		return true;
	}

	public static bool IsMyTeamOkForOldWorld(bool _1 = true)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024AFD();
		if (peakArenaPlayerInfo == null)
		{
			return true;
		}
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
		if (configDataPeakArenaDanInfo == null || !configDataPeakArenaDanInfo.IsTeamCheck)
		{
			return true;
		}
		if (!GameStaticVar.gamePlayer._0024zZD(75, out var _2))
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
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

	public static bool CanGetDanRwd(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaGetDanRwd, _1))
		{
			return false;
		}
		return true;
	}

	public static bool CanGetFirstRwd(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_PeakArenaGetFirstRwd, _1))
		{
			return false;
		}
		return true;
	}

	public static void PlayBackReport(ulong _1, PeakArenaBattleReportPlaybackSource _1, bool _1 = true, int _1 = 0)
	{
		if (_1 == 0 || !IsFuncOpen())
		{
			return;
		}
		Debug.Log("回放战报" + _1);
		Action action = () =>
		{
			new PeakArenaBattleReportBattleDataReqNetTask(_1).Send((PeakArenaBattleReportBattleDataReqNetTask peakArenaBattleReportBattleDataReqNetTask) =>
			{
				if (peakArenaBattleReportBattleDataReqNetTask.Result == 0)
				{
					PlayBackReport(peakArenaBattleReportBattleDataReqNetTask.BattleReport, _1, _1: true, _1);
				}
			});
		};
		if (_1)
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildArenaBattleShared), action, null);
		}
		else
		{
			action();
		}
	}

	public static void PlayBackReport(PeakArenaBattleReport _1, PeakArenaBattleReportPlaybackSource _1, bool _1 = true, int _1 = 0)
	{
		if (_1 == null || _1.ReportInfo == null || _1.BattleRecord == null)
		{
			Debug.LogError("PeakArena playback report is null");
		}
		else
		{
			if (!IsFuncOpen())
			{
				return;
			}
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024aae(projectUPlayerContext.GamePlayer._0024ojD()))
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(8946));
				return;
			}
			if (_1.BattleRecord.m_isGiveUp && _1.BattleRecord.m_battleState <= 4)
			{
				string text = GameStaticVar.gamePlayer._0024ojD();
				if (_1.ReportInfo.AttackerInfo.UserId == text)
				{
					if (_1.ReportInfo.WinUserId == text)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_2);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_1);
					}
				}
				else if (_1.ReportInfo.DefenderInfo.UserId == text)
				{
					if (_1.ReportInfo.WinUserId == text)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_2);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_1);
					}
				}
				else if (_1.ReportInfo.WinUserId == _1.ReportInfo.AttackerInfo.UserId)
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaCommonTips_3), _1.ReportInfo.DefenderInfo.Name));
				}
				else
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaCommonTips_3), _1.ReportInfo.AttackerInfo.Name));
				}
				return;
			}
			Action action = () =>
			{
				BattleReplayContext battleReplayContext = new BattleReplayContext
				{
					battleType = (BattleType)_1.ReportInfo.BattleType,
					battleRecord = _1.BattleRecord,
					battleSceneId = _1.BattleRecord.m_battleSceneId,
					skipPreCutScene = true,
					skipPostCutScene = false,
					skipDialog = false,
					isReplayReport = true,
					peakArenaReport = _1,
					reportSource = (int)_1,
					customParam = _1
				};
				Singleton<BattleManager>.Instance.StartBattle(battleReplayContext, _1: false);
			};
			ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
			if ((configDataVersionInfo != null && configDataVersionInfo.Value != _1.BattleRecord.m_version) & _1)
			{
				MessageBox.Show(StringTableId.StringTableId_ArenaBattleReportVersionNotMatching, action, null);
			}
			else
			{
				action();
			}
		}
	}

	public static bool NeedShowStars(this ConfigDataPeakArenaDanInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1.BaselineStar > 0;
	}

	public static bool IsPeakArenaShowRedPoint()
	{
		if (!IsFuncOpen(_1: false))
		{
			return false;
		}
		if (!IsSeasonOpen(_1: false))
		{
			return false;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = GameStaticVar.gamePlayer._0024bFD();
		if (peakArenaSeasonInfo != null && CanGetFirstRwd(_1: false) && !PeakArenaHelper._0024eJb(GameStaticVar.playerContext.GetCurrServerTime()) && peakArenaSeasonInfo.WeekFirstWinRewardStatus > 0)
		{
			return true;
		}
		if (peakArenaSeasonInfo != null && CanGetDanRwd(_1: false))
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
		if (peakArenaSeasonInfo != null && IsPlusFuncOpen(_1: false))
		{
			if (GameStaticVar.gamePlayer._0024lxD(MissionType.MissionType_PeakArenaPlus).Any((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024tHe()))
			{
				return true;
			}
			int num = GameStaticVar.gamePlayer._0024OZD();
			if (!GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_PeakArenaPlus, num, out var ) ||  == 0)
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

	public static void AttachGradeIcon(int _1, Transform _1, bool _1 = false)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(_1);
		if (configDataPeakArenaDanInfo == null)
		{
			return;
		}
		PeakArenaGradeIconUIController peakArenaGradeIconUIController = null;
		for (int num = _1.childCount - 1; num >= 0; num--)
		{
			PeakArenaGradeIconUIController component = _1.GetChild(num).GetComponent<PeakArenaGradeIconUIController>();
			if (component != null)
			{
				if (component.IsSamePath(configDataPeakArenaDanInfo.IconPrefab))
				{
					component.SetNumText(configDataPeakArenaDanInfo.MinorLv);
					component.SetActiveSafely(_1: true);
					peakArenaGradeIconUIController = component;
				}
				else if (_1)
				{
					UnityEngine.Object.Destroy(component.gameObject);
				}
				else
				{
					component.SetActiveSafely(_1: false);
				}
			}
		}
		if (peakArenaGradeIconUIController == null)
		{
			CreateGradeIconPrefab(_1, _1);
		}
	}

	public static PeakArenaGradeIconUIController CreateGradeIconPrefab(int _1, Transform _1)
	{
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(_1);
		if (configDataPeakArenaDanInfo != null)
		{
			GameObject gameObject = AssetUtility.GetAsset(configDataPeakArenaDanInfo.IconPrefab) as GameObject;
			if (gameObject != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, _1);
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

	public static string GetBattleModeName(BattleType _1, int _1 = 0)
	{
		switch (_1)
		{
		case BattleType.BattleType_FastMatchingArena:
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaCommonTips_8);
		case BattleType.BattleType_PeakArena:
			if (_1._0024jeb())
			{
				return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaCommonTips_10);
			}
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaCommonTips_9);
		case BattleType.BattleType_PeakArenaPlus:
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlusModeName);
		case BattleType.BattleType_PeakArenaOldWorld:
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaOldWorldTitle1);
		default:
			return _1.ToString();
		}
	}

	public static ConfigDataPeakArenaBattleInfo GetBattleInfoByBattleSceneID(int _1)
	{
		foreach (ConfigDataPeakArenaBattleInfo value in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaBattleInfo().Values)
		{
			if (value.BattleScene_ID == _1)
			{
				return value;
			}
		}
		return null;
	}

	public static string GetKORankString(int _1, bool _1)
	{
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKOGrade);
		switch (_1)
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
			if (_1)
			{
				return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKOSecond);
			}
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKOFinal);
		case 9:
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKOChampion);
		default:
			return "";
		}
	}

	public static int GetKORank(int _1)
	{
		return (int)Math.Pow(2.0, 9 - _1);
	}

	public static string GetKORoundString(int _1)
	{
		return _1 switch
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

	public static string MakeKORoundRaceString(int _1)
	{
		string result = "";
		if (_1 <= 6)
		{
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKORace), GetKORoundString(_1), GetKORoundString(_1 + 1));
		}
		else
		{
			switch (_1)
			{
			case 7:
				result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKOHFinal);
				break;
			case 8:
				result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKOFinal);
				break;
			}
		}
		return result;
	}

	public static void WatchBattle(int _1)
	{
		new PeakArenaBattleLiveRoomMatchInfoReqNetTask(_1).Send((PeakArenaBattleLiveRoomMatchInfoReqNetTask peakArenaBattleLiveRoomMatchInfoReqNetTask) =>
		{
			if (peakArenaBattleLiveRoomMatchInfoReqNetTask.Result == 0)
			{
				WatchBattle(peakArenaBattleLiveRoomMatchInfoReqNetTask.RoomId);
			}
		});
	}

	public static void WatchBattle(ulong _1)
	{
		new PeakArenaBattleLiveRoomJoinReqNetTask(_1).Send((PeakArenaBattleLiveRoomJoinReqNetTask peakArenaBattleLiveRoomJoinReqNetTask) =>
		{
			if (peakArenaBattleLiveRoomJoinReqNetTask.Result == 0)
			{
				Singleton<BattleManager>.Instance.StartLiveRoomBattle();
			}
		});
	}

	public static void LeaveWatchBattle(ulong _1)
	{
		new PeakArenaBattleLiveRoomQuitReqNetTask(_1).Send((PeakArenaBattleLiveRoomQuitReqNetTask peakArenaBattleLiveRoomQuitReqNetTask) =>
		{
			if (peakArenaBattleLiveRoomQuitReqNetTask.Result == 0)
			{
				Singleton<BattleManager>.Instance.EndLiveRoomBattle();
			}
		});
	}

	public static void ComparePracticeBattle(UserSummary _1, ArenaBattleMode _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (!_1)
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
		if (_1)
		{
			WaitPVPReplyUITask.StartTaskWithNet(_1, _1, BattleType.BattleType_PeakArenaPlus, 1);
		}
		else
		{
			WaitPVPReplyUITask.StartTaskWithNet(_1, _1, BattleType.BattleType_PeakArena, 1);
		}
	}

	public static string GetOpponent(this PeakArenaPlayOffMatchupInfo _1, string _1)
	{
		PeakArenaPlayOffPlayerInfo peakArenaPlayOffPlayerInfo = null;
		if (_1.PlayerOnLeft != null && _1.PlayerOnLeft.UserId == _1)
		{
			peakArenaPlayOffPlayerInfo = _1.PlayerOnRight;
		}
		else if (_1.PlayerOnRight != null && _1.PlayerOnRight.UserId == _1)
		{
			peakArenaPlayOffPlayerInfo = _1.PlayerOnLeft;
		}
		if (peakArenaPlayOffPlayerInfo == null)
		{
			return "";
		}
		return peakArenaPlayOffPlayerInfo.UserId;
	}

	public static bool IsShowGuideToSpareTeam()
	{
		if (!IsFuncOpen(_1: false))
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (PeakArenaHelper._0024DJb(currServerTime) == null || !PeakArenaHelper._0024eJb(currServerTime))
		{
			Debug.Log("[PeakArenaUtils]IsShowGuideToSpareTeam=false for time not in Season");
			return false;
		}
		if (GameStaticVar.gamePlayer._0024oYd() == ArenaKnockoutsGroupType.GroupNone)
		{
			Debug.Log("[PeakArenaUtils]IsShowGuideToSpareTeam=false for player not in group");
			return false;
		}
		string arg = GameStaticVar.gamePlayer._0024ojD();
		if (PlayerPrefs.HasKey($"Player_{arg}_PeakArena_IsShowGuideToSpareTeam"))
		{
			Debug.Log("[PeakArenaUtils]IsShowGuideToSpareTeam=false for already guided");
			return false;
		}
		GameStaticVar.gamePlayer._0024wZD(out List<int> , out , out var _2, out );
		if (_2 != null && _2.Count > 0)
		{
			Debug.Log("[PeakArenaUtils]IsShowGuideToSpareTeam=false for spareTeam not empty");
			return false;
		}
		return true;
	}

	public static void SetFlagGuideToSpareTeam()
	{
		string arg = GameStaticVar.gamePlayer._0024ojD();
		PlayerPrefs.SetInt($"Player_{arg}_PeakArena_IsShowGuideToSpareTeam", 1);
	}

	public static void ClearFlagGuideToSpareTeam()
	{
		string arg = GameStaticVar.gamePlayer._0024ojD();
		PlayerPrefs.DeleteKey($"Player_{arg}_PeakArena_IsShowGuideToSpareTeam");
	}

	public static bool IsWinner(this PeakArenaPlayOffMatchupInfo _1)
	{
		string text = GameStaticVar.gamePlayer._0024ojD();
		if (_1.WinnerId == text)
		{
			return true;
		}
		if (!_1.GetOpponent(text)._0024gJb())
		{
			return true;
		}
		return false;
	}

	public static void ModifyPlayerInfo(PeakArenaBattleReport _1)
	{
		if (_1 == null)
		{
			return;
		}
		PeakArenaPlayerSimpleInfo attackerInfo = _1.ReportInfo.AttackerInfo;
		PeakArenaPlayerSimpleInfo defenderInfo = _1.ReportInfo.DefenderInfo;
		long headIcon = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallCharacterId) << 16;
		bool flag = _1.BattleRecord._0024bEb(attackerInfo.UserId);
		Dictionary<int, ConfigDataBattleReportWallPlayerName> allConfigDataBattleReportWallPlayerName = ConfigDataLoader.Instance.GetAllConfigDataBattleReportWallPlayerName();
		string text = ((allConfigDataBattleReportWallPlayerName != null && allConfigDataBattleReportWallPlayerName.Count > 0) ? ConfigDataUtils._0024MGb(allConfigDataBattleReportWallPlayerName.get_Item(0).NameStrKey) : string.Empty);
		string text2 = ((allConfigDataBattleReportWallPlayerName != null && allConfigDataBattleReportWallPlayerName.Count > 4) ? ConfigDataUtils._0024MGb(allConfigDataBattleReportWallPlayerName.get_Item(4).NameStrKey) : text);
		attackerInfo.Name = (flag ? text : text2);
		attackerInfo.HeadIcon = headIcon;
		defenderInfo.Name = (flag ? text2 : text);
		defenderInfo.HeadIcon = headIcon;
		foreach (PlayerTeamBattleFormationInfo playerFormation in _1.BattleRecord.m_playerFormationList)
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

	public static void QueryBattleReport(ulong _1, Action<PeakArenaBattleReport> _1 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !projectUPlayerContext.GamePlayer._0024eXD(_1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchIdError);
			return;
		}
		new PeakArenaBattleReportBattleDataReqNetTask(_1).Send((PeakArenaBattleReportBattleDataReqNetTask peakArenaBattleReportBattleDataReqNetTask) =>
		{
			if (_1 != null)
			{
				_1((peakArenaBattleReportBattleDataReqNetTask.Result == 0) ? peakArenaBattleReportBattleDataReqNetTask.BattleReport : null);
			}
		});
	}

	public static void PlayBackReport(BattleReportSharedCommonInfo _1, PeakArenaBattleReportPlaybackSource _1, bool _1 = true)
	{
		if (_1 == null || _1.InstanceId == 0)
		{
			return;
		}
		CommonBattleRecordGetReqNetTask commonBattleRecordGetReqNetTask = new CommonBattleRecordGetReqNetTask(_1.InstanceId);
		commonBattleRecordGetReqNetTask.EventOnStop += (Task task) =>
		{
			CommonBattleRecordGetReqNetTask netTask = task as CommonBattleRecordGetReqNetTask;
			if (netTask.IsNetworkError)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(netTask.Result));
			}
			else if (netTask.Result == 0)
			{
				Action action = () =>
				{
					BattleReplayContext battleReplayContext = new BattleReplayContext
					{
						battleType = _1.BattleType,
						battleRecord = netTask.BattleReport,
						battleSceneId = netTask.BattleReport.m_battleSceneId,
						skipDialog = false,
						skipPreCutScene = true,
						skipPostCutScene = false,
						isReplayReport = true,
						reportSource = (int)_1,
						commonReport = _1,
						isArena = false
					};
					if (netTask.BattleReport == null || netTask.BattleReport.m_fightCmdList == null || netTask.BattleReport.m_fightCmdList.Count < 1)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_11);
					}
					else
					{
						Singleton<BattleManager>.Instance.StartBattle(battleReplayContext, _1: false);
					}
				};
				ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
				if ((configDataVersionInfo != null && configDataVersionInfo.Value != netTask.BattleReport.m_version) & _1)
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

	public static void TryShowGodDemonConflictTip(int _1, List<int> _1, PeakArenaPlayerData _1)
	{
		if (IsTeamGodDemonConflict(_1, _1, _1, out var _2, out var _3))
		{
			string[] value = _3.Select((int num) => ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Name).ToArray();
			string arg = string.Join(" ", value);
			string name = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_2).Name;
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonConflict.GetString(), arg, name), TipWindowUITask.TipType.Loop);
		}
	}

	public static void TryShowGodDemonNotFull(int _1, PeakArenaPlayerData _1)
	{
		if (GodDemonUIUtil.IsGodDemon(_1))
		{
			PeakArenaHeroData peakArenaHeroData = _1.presentHeros.FirstOrDefault((PeakArenaHeroData peakArenaHeroData2) => peakArenaHeroData2.heroId == _1);
			if (peakArenaHeroData != null && !GodDemonUIUtil.IsSlotFull(peakArenaHeroData.charInfo))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GodDemonNotFull);
			}
		}
	}

	public static bool IsTeamGodDemonConflict(int _1, List<int> _1, PeakArenaPlayerData _1, out int _1, out List<int> _1)
	{
		_1 = 0;
		_1 = new List<int>();
		if (_1 == null)
		{
			return false;
		}
		PeakArenaHeroData peakArenaHeroData = _1.presentHeros.FirstOrDefault((PeakArenaHeroData peakArenaHeroData3) => peakArenaHeroData3.heroId == _1);
		if (peakArenaHeroData == null || peakArenaHeroData.isMercenary)
		{
			return false;
		}
		bool flag = GodDemonUIUtil.IsGodDemon(_1);
		List<int> list = _1.chooseHeros.Concat(_1.Where((int num) => num != _1)).ToList();
		if (flag)
		{
			IEnumerable<int> first = peakArenaHeroData.charInfo?.GodDemonInfo?.GodDemonAttackLinks?.Values.Select((CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo) => charInstanceGodDemonSlotInfo.JoinCharId) ?? Enumerable.Empty<int>();
			IEnumerable<int> second = peakArenaHeroData.charInfo?.GodDemonInfo?.GodDemonDefendLinks?.Values.Select((CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo) => charInstanceGodDemonSlotInfo.JoinCharId) ?? Enumerable.Empty<int>();
			List<int> list2 = first.Concat(second).Intersect(list).ToList();
			if (list2.Any())
			{
				_1 = _1;
				_1.AddRange(list2);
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
				PeakArenaHeroData peakArenaHeroData2 = _1.presentHeros.FirstOrDefault((PeakArenaHeroData peakArenaHeroData3) => peakArenaHeroData3.heroId == chooseHeroId);
				if (peakArenaHeroData2 != null)
				{
					IEnumerable<int> first2 = peakArenaHeroData2.charInfo?.GodDemonInfo?.GodDemonAttackLinks?.Values.Select((CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo) => charInstanceGodDemonSlotInfo.JoinCharId) ?? Enumerable.Empty<int>();
					IEnumerable<int> second2 = peakArenaHeroData2.charInfo?.GodDemonInfo?.GodDemonDefendLinks?.Values.Select((CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo) => charInstanceGodDemonSlotInfo.JoinCharId) ?? Enumerable.Empty<int>();
					if (first2.Concat(second2).Contains(_1))
					{
						_1 = chooseHeroId;
						_1.Add(_1);
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool IsExtraScoreActivityValid(out ILBOperationalActivityBase _1, out bool _1)
	{
		_1 = false;
		_1 = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_PeakArenaExtraScore);
		if (_1 == null)
		{
			return false;
		}
		_1 = _1._0024tIe(GameStaticVar.playerContext.GetCurrServerTime());
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1._0024pIe());
		if (configDataOperationalActivityInfo == null || !_1)
		{
			return false;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024AFD();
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

	public static bool IsProtectStarActivityValid(out ILBOperationalActivityBase _1, out int _1, out bool _1)
	{
		_1 = false;
		_1 = GameStaticVar.gamePlayer._0024BXD();
		_1 = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_PeakArenaProtectStar);
		if (_1 == null)
		{
			return false;
		}
		_1 = _1._0024tIe(GameStaticVar.playerContext.GetCurrServerTime());
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1._0024pIe());
		if (configDataOperationalActivityInfo == null || !_1 || _1 <= 0)
		{
			return false;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024AFD();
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

	public static void RefreshCountDownTagState(GameObject _1 = null)
	{
		if (!(_1 == null))
		{
			IsExtraScoreActivityValid(out var _2, out var _3);
			IsProtectStarActivityValid(out _2, out var _, out var _5);
			_1.SetActiveSafely(_3 | _5);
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
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024AFD();
		if (peakArenaPlayerInfo == null || peakArenaPlayerInfo.Grade < configDataPeakArenaSeasonInfo.MultipleNeedGrade)
		{
			return false;
		}
		return true;
	}

	public static bool CheckBoxExclusive(int _1, int _1)
	{
		ConfigDataPeakArenaSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSetupInfo().FirstOrDefault().Value;
		if (value == null)
		{
			return true;
		}
		if (_1 != 0 && value.BoxExclusiveCharIds.Contains(_1))
		{
			return false;
		}
		if (_1 != 0 && value.BoxExclusiveReinforceIds.Contains(_1))
		{
			return false;
		}
		return true;
	}
}
