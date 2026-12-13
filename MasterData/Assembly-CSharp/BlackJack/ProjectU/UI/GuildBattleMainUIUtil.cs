using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class GuildBattleMainUIUtil
{
	private static GuildBattleMainUITest m_uiTest;

	public static int m_showDebugInfo;

	public static bool IsGuildBattleValid(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GuildBattle, _1))
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GuildBattle, _1))
		{
			return false;
		}
		return IsInGuild(_1);
	}

	public static bool IsGuildResearchValid(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GuildTalentDonate, _1))
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GuildTalentDonate, _1))
		{
			return false;
		}
		return IsInGuild(_1);
	}

	public static bool IsInGuild(bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024mxd() == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChatOfNoGuide);
			}
			return false;
		}
		return true;
	}

	public static void SendGetGuildBattleInfoReq(Action<bool> _1)
	{
		GuildBattleInfoGetReqNetTask guildBattleInfoGetReqNetTask = new GuildBattleInfoGetReqNetTask();
		guildBattleInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleInfoGetReqNetTask guildBattleInfoGetReqNetTask2 = task as GuildBattleInfoGetReqNetTask;
			if (guildBattleInfoGetReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBattleInfoGetReqNetTask2.Result);
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else
			{
				GuildNetworkUtil.UpdateGuildInfo(null, _1);
			}
		};
		guildBattleInfoGetReqNetTask.Start();
	}

	public static void GetInfoAndUpdateGuildBattleUI(Action<bool> _1 = null, string _1 = "BattleTimer")
	{
		Debug.Log($"GuildBattle M GetInfoAndUpdateGuildBattleUI {_1}");
		SendGetGuildBattleInfoReq((bool flag) =>
		{
			if (flag && UIManager.Instance.FindUITaskWithName(GuildBattleMainUITask.m_taskName) is GuildBattleMainUITask { State: Task.TaskState.Running } guildBattleMainUITask)
			{
				guildBattleMainUITask.UpdateUIFromPipelineStart();
			}
			if (_1 != null)
			{
				_1(flag);
			}
		});
	}

	public static bool isMeChairOrViceChair()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024mxd() == null)
		{
			return false;
		}
		GuildTitle titleByUserId = GuildUIUtil.GetTitleByUserId(projectUPlayerContext.GamePlayer._0024ojD());
		if (titleByUserId != GuildTitle.Chairman)
		{
			return titleByUserId == GuildTitle.ViceChairman;
		}
		return true;
	}

	public static ConfigDataGuildBattleInfo GetGuildBattleConfig()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataGuildBattleInfo configDataGuildBattleInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024mxd() : null)?.GetGuildBattleConfig();
		if (configDataGuildBattleInfo == null && projectUPlayerContext != null)
		{
			return GuildBattleHelper._0024TIb(projectUPlayerContext.GetCurrServerTime());
		}
		return configDataGuildBattleInfo;
	}

	public static bool HaveCloseNextSeason()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024mxd() == null)
		{
			return true;
		}
		ConfigDataGuildBattleInfo guildBattleConfig = GetGuildBattleConfig();
		if (guildBattleConfig == null || guildBattleConfig.SSApplyStartTime == -1)
		{
			return true;
		}
		return false;
	}

	public static DateTime GetNextSeasonStartTime()
	{
		_ = GameManager.Instance.PlayerContext;
		if (HaveCloseNextSeason())
		{
			return DateTime.MaxValue;
		}
		ConfigDataGuildBattleInfo guildBattleConfig = GetGuildBattleConfig();
		return ConfigDataLoader.Instance.GetConfigDataGuildBattleInfo(guildBattleConfig.ID + 1).StartTime;
	}

	public static bool IsApply()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		if (IsClientGM())
		{
			return battleMainUITest.m_isApply;
		}
		if (!IsInGuild(_1: false))
		{
			return false;
		}
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024mxd().GetGuildBattleEntityStaticInfo().ApplyInfo.IsApply;
	}

	public static GuildBattleStage GetStage()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		if (IsClientGM())
		{
			return battleMainUITest.m_stage;
		}
		if (!IsInGuild(_1: false))
		{
			return GuildBattleStage.None;
		}
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo().SeasonInfo.Stage;
	}

	public static bool isMatch()
	{
		if (!isInvalidStage())
		{
			return GetStage() < GuildBattleStage.Deploy;
		}
		return false;
	}

	public static bool isAfterMatch()
	{
		if (!isInvalidStage())
		{
			return GetStage() >= GuildBattleStage.Deploy;
		}
		return false;
	}

	public static bool isDeploy()
	{
		if (isInvalidStage())
		{
			return false;
		}
		if (GetStage() >= GuildBattleStage.Deploy)
		{
			return GetStage() < GuildBattleStage.DeployFinish;
		}
		return false;
	}

	public static bool isDeployFinish()
	{
		if (isInvalidStage())
		{
			return false;
		}
		if (GetStage() >= GuildBattleStage.DeployFinish)
		{
			return GetStage() < GuildBattleStage.Battle_1;
		}
		return false;
	}

	public static bool isBeforeBattle()
	{
		if (isInvalidStage())
		{
			return true;
		}
		return GetStage() < GuildBattleStage.Battle_1;
	}

	public static bool isInOrAfterBattle()
	{
		if (isInvalidStage())
		{
			return false;
		}
		return GetStage() >= GuildBattleStage.Battle_1;
	}

	public static bool isBattle()
	{
		if (isInvalidStage())
		{
			return false;
		}
		if (GetStage() >= GuildBattleStage.Battle_1)
		{
			return GetStage() < GuildBattleStage.Balance;
		}
		return false;
	}

	public static bool isBattleFinish()
	{
		if (isInvalidStage())
		{
			return false;
		}
		if (GetStage() >= GuildBattleStage.Balance)
		{
			return GetStage() <= GuildBattleStage.Finish;
		}
		return false;
	}

	public static bool isInvalidStage()
	{
		if (!IsInGuild(_1: false))
		{
			return true;
		}
		GetBattleMainUITest();
		if (IsClientGM())
		{
			return false;
		}
		return GetStage() == GuildBattleStage.None;
	}

	public static GuildBattleMainUITest GetBattleMainUITest()
	{
		if (null == m_uiTest)
		{
			m_uiTest = SceneManager.Instance.GetRootCanvas().GetComponentInChildren<GuildBattleMainUITest>();
		}
		return m_uiTest;
	}

	public static bool IsClientGM()
	{
		return false;
	}

	public static int GetBattleGroupLeftPosx()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		if (!(null != battleMainUITest))
		{
			return 450;
		}
		return battleMainUITest.m_leftPosx;
	}

	public static float GetBattleGroupBoundWidth()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		return (null != battleMainUITest) ? battleMainUITest.m_maxBoundWidth : 3200;
	}

	public static int GetBattleGroupMaxScore()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleRaceDistance);
	}

	public static int GetBattleGuildNum()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		if (IsClientGM())
		{
			return battleMainUITest.m_guildScores.Length;
		}
		if (!IsInGuild(_1: false))
		{
			return 0;
		}
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList.Count + 1;
	}

	public static int GetBattleRandomHalf()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		if (!(null != battleMainUITest))
		{
			return 15;
		}
		return battleMainUITest.m_randomHalf;
	}

	public static float GetBattlePosxPerScore()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		if (!(null != battleMainUITest))
		{
			return 3.2f;
		}
		return (float)battleMainUITest.m_maxBoundWidth / ((float)battleMainUITest.m_maxScore * 1f);
	}

	public static float GetBattleGroupYSpace()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		return (null != battleMainUITest) ? battleMainUITest.m_guildYSpace : 170;
	}

	public static int GetBattleOverlapDistance()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		if (!(null != battleMainUITest))
		{
			return 500;
		}
		return battleMainUITest.m_overlapDistance;
	}

	public static GuildBattleEntityGroupInfo.EntitySummary GetOtherGuildSummaryByIdx(int _1)
	{
		if (!IsInGuild(_1: false))
		{
			return null;
		}
		List<GuildBattleEntityGroupInfo.EntitySummary> clientEntityList = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList;
		if (_1 < clientEntityList.Count)
		{
			return clientEntityList.get_Item(_1);
		}
		return null;
	}

	public static int GetGuildAttackInstruction(ulong _1)
	{
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024mxd() : null);
		if (guild == null)
		{
			return -1;
		}
		if (!isAfterMatch() || isBattleFinish())
		{
			return -1;
		}
		Dictionary<ulong, int> instructions = guild.GetGuildBattleEntityDynamicInfo().AttackInstructionInfo.Instructions;
		int result = -1;
		foreach (KeyValuePair<ulong, int> item in instructions)
		{
			if (item.Key == _1)
			{
				result = item.Value;
				break;
			}
		}
		return result;
	}

	public static string GetGuildAttackInstructionStateName(int _1)
	{
		return _1 switch
		{
			1 => "Priority", 
			2 => "Free", 
			3 => "AtLast", 
			4 => "Friend", 
			_ => "None", 
		};
	}

	public static int GetGuildDefentRank(ulong _1)
	{
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024mxd() : null);
		if (guild == null || isBeforeBattle())
		{
			return 0;
		}
		int num = 0;
		if (_1 == guild._0024wAC())
		{
			num = guild.GetGuildBattleEntityDynamicInfo().AttackInfo.AttackIndexInfo.AttackIdx;
		}
		else
		{
			foreach (GuildBattleEntityGroupInfo.EntitySummary clientEntity in guild.GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList)
			{
				if (clientEntity.GuildId == _1)
				{
					num = clientEntity.DefFormationIndexBreakCount;
					break;
				}
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCount);
		int num2 = 98 * configDataConfigableConstInt / 100;
		int num3 = 50 * configDataConfigableConstInt / 100;
		int num4 = 10 * configDataConfigableConstInt / 100;
		int num5 = configDataConfigableConstInt - num;
		if (num5 > num2)
		{
			return 0;
		}
		if (num5 > num3)
		{
			return 1;
		}
		if (num5 > num4)
		{
			return 2;
		}
		return 3;
	}

	public static ConfigDataGuildBattlePveLevelInfo GetPVEBattleLevelByLibraryId(int _1)
	{
		if (!IsInGuild(_1: false))
		{
			return null;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int curPveLevelGroupId = projectUPlayerContext.GamePlayer._0024mxd().GetCurPveLevelGroupId(_1);
		int num = ((curPveLevelGroupId > 0) ? projectUPlayerContext.GamePlayer._0024XAe(curPveLevelGroupId) : 0);
		return ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(num);
	}

	public static int GetServerDayOfYear()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		if (currServerTime.Hour < 5)
		{
			return currServerTime.DayOfYear - 1;
		}
		return currServerTime.DayOfYear;
	}

	public static int GetServerDayOfYear(DateTime _1)
	{
		if (_1.Hour < 5)
		{
			return _1.DayOfYear - 1;
		}
		return _1.DayOfYear;
	}

	public static int GetLastGuildBattleOpenUIDayOfYear()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int  = 0;
		projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GuildBattle, 1000, out );
		return ;
	}

	public static int GetLastGuildBattleRedPointOpenUIDayOfYear()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int  = 0;
		if (!projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GuildBattle, 1008, out ))
		{
			return -2;
		}
		return ;
	}

	public static int GetLastGuildBattleStageRemindSeasonId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int  = 0;
		if (!projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GuildBattle, 1009, out ))
		{
			return 0;
		}
		return ;
	}

	public static int GetLastGuildBattleStageRemindStage()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int  = 0;
		if (!projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GuildBattle, 1010, out ))
		{
			return 0;
		}
		return ;
	}

	public static int GetSeverSeasonId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !IsInGuild(_1: false))
		{
			return 0;
		}
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo();
		if (guildBattleEntityDynamicInfo == null || guildBattleEntityDynamicInfo.SeasonInfo == null)
		{
			return 0;
		}
		return guildBattleEntityDynamicInfo.SeasonInfo.ConfigId;
	}

	public static int GetSeasonId()
	{
		return GetGuildBattleConfig()?.ID ?? 0;
	}

	public static int GetLastSeasonId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return -1;
		}
		if (!projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GuildBattle, 1003, out var ))
		{
			return -1;
		}
		return ;
	}

	public static int GetLastApplyHintSeasonId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return -1;
		}
		if (!projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GuildBattle, 1001, out var ))
		{
			return -1;
		}
		return ;
	}

	public static int GetLastInstructionSeasonId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return -1;
		}
		if (!projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GuildBattle, 1011, out var ))
		{
			return -1;
		}
		return ;
	}

	public static GuildBattleStage GetLastStage()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return GuildBattleStage.None;
		}
		if (!projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GuildBattle, 1005, out var ))
		{
			return GuildBattleStage.None;
		}
		return (GuildBattleStage);
	}

	public static void UpdateLastGuildBattleOpenUIDayOfYear(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int lastGuildBattleOpenUIDayOfYear = GetLastGuildBattleOpenUIDayOfYear();
			if (_1 != lastGuildBattleOpenUIDayOfYear)
			{
				projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 1000);
				projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 1000, _1);
			}
		}
	}

	public static void UpdateLastGuildBattleStageRemindSeasonId(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int lastGuildBattleStageRemindSeasonId = GetLastGuildBattleStageRemindSeasonId();
			if (_1 != lastGuildBattleStageRemindSeasonId)
			{
				projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 1009);
				projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 1009, _1);
			}
		}
	}

	public static void UpdateLastGuildBattleStageRemindStage(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int lastGuildBattleStageRemindStage = GetLastGuildBattleStageRemindStage();
			if (_1 != lastGuildBattleStageRemindStage)
			{
				projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 1010);
				projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 1010, _1);
			}
		}
	}

	public static void UpdateLastGuildBattleRedPointOpenUIDayOfYear(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int lastGuildBattleRedPointOpenUIDayOfYear = GetLastGuildBattleRedPointOpenUIDayOfYear();
			if (_1 != lastGuildBattleRedPointOpenUIDayOfYear)
			{
				projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 1008);
				projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 1008, _1);
			}
		}
	}

	public static void UpdateLastApplyHintSeasonId(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(_1: false))
		{
			int lastApplyHintSeasonId = GetLastApplyHintSeasonId();
			if (_1 != lastApplyHintSeasonId)
			{
				projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 1001);
				projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 1001, _1);
			}
		}
	}

	public static void UpdateLastInstructionSeasonId(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(_1: false))
		{
			int lastInstructionSeasonId = GetLastInstructionSeasonId();
			if (_1 != lastInstructionSeasonId)
			{
				projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 1011);
				projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 1011, _1);
			}
		}
	}

	public static void UpdateLastSeasonId(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(_1: false))
		{
			int lastSeasonId = GetLastSeasonId();
			if (_1 != lastSeasonId)
			{
				projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 1003);
				projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 1003, _1);
			}
		}
	}

	public static void UpdateLastStage(GuildBattleStage _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(_1: false) && GetLastStage() != _1)
		{
			projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 1005);
			projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 1005, (int)_1);
		}
	}

	public static List<int> GetLastStagePVERandomStates()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		if (!projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_GuildBattle, 1004, out var ))
		{
			return null;
		}
		return ;
	}

	public static void UpdateLastStagePVERandomStates(List<int> _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			List<int> lastStagePVERandomStates = GetLastStagePVERandomStates();
			if (lastStagePVERandomStates != null || _1 != null)
			{
				projectUPlayerContext.GamePlayer._0024bZd(GameFunctionType.GameFunctionType_GuildBattle, 1004);
				projectUPlayerContext.GamePlayer._0024AZd(GameFunctionType.GameFunctionType_GuildBattle, 1004, _1);
			}
		}
	}

	public static List<int> GetLastDistances()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !IsInGuild(_1: false))
		{
			return null;
		}
		if (!projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_GuildBattle, 1002, out var ))
		{
			return null;
		}
		return ;
	}

	public static void UpdateLastDistances(List<int> _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(_1: false))
		{
			projectUPlayerContext.GamePlayer._0024bZd(GameFunctionType.GameFunctionType_GuildBattle, 1002);
			projectUPlayerContext.GamePlayer._0024AZd(GameFunctionType.GameFunctionType_GuildBattle, 1002, _1);
		}
	}

	public static int GetLastBattleReplayIndex()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		if (!projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GuildBattle, 1007, out var ))
		{
			return 0;
		}
		return ;
	}

	public static void UpdateLastBattleReplayIndex(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && GetLastBattleReplayIndex() != _1)
		{
			projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 1007);
			projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 1007, _1);
		}
	}

	public static void ShowGuildBattleGrade(GameObject _1, GameObject _1, Image _1, Text _1)
	{
		if (IsInGuild(_1: false))
		{
			GuildBattleUtil.ParseGradeScore((GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024mxd().GetGuildBattleEntityStaticInfo().BasicInfo.GradeScore, out var _2, out var _3);
			ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)_2);
			GameObjectUtility.SetGameObjectChildrenActiveCount(_1, _3);
			GameObjectUtility.SetGameObjectChildrenActiveCount(_1, configDataGuildBattleGradeInfo?.StarLimit ?? 0);
			if (null != _1 && configDataGuildBattleGradeInfo != null)
			{
				_1.sprite = AssetUtility.GetSprite(configDataGuildBattleGradeInfo.ResPath);
			}
			if (null != _1 && configDataGuildBattleGradeInfo != null)
			{
				_1.text = ConfigDataUtils._0024MGb(configDataGuildBattleGradeInfo.NameStrKey);
			}
		}
	}

	public static void ShowGuildBattleGrade(GameObject _1, Image _1, Text _1)
	{
		if (IsInGuild(_1: false))
		{
			int gradeScore = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024mxd().GetGuildBattleEntityStaticInfo().BasicInfo.GradeScore;
			ShowGuildBattleGrade(_1, _1, _1, gradeScore);
		}
	}

	public static void ShowGuildBattleGrade(GameObject _1, Image _1, Text _1, int _1)
	{
		GuildBattleUtil.ParseGradeScore(_1, out var _2, out var _3);
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)_2);
		int num = configDataGuildBattleGradeInfo?.StarLimit ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(_1, 0);
		Transform transform = ((num <= _1.transform.childCount && num > 0) ? _1.transform.GetChild(num - 1) : null);
		if (null != transform)
		{
			transform.SetActiveSafely(_1: true);
			GameObject gameObject;
			if (transform.childCount > 1)
			{
				gameObject = transform.GetChild(1).gameObject;
			}
			else
			{
				gameObject = ((transform.childCount > 0) ? transform.GetChild(0).gameObject : null);
			}
			GameObject obj = ((transform.childCount > 1) ? transform.GetChild(0).gameObject : null);
			GameObjectUtility.SetGameObjectChildrenActiveCount(gameObject, _3);
			GameObjectUtility.SetGameObjectChildrenActiveCount(obj, num);
		}
		if (null != _1 && configDataGuildBattleGradeInfo != null)
		{
			_1.sprite = AssetUtility.GetSprite(configDataGuildBattleGradeInfo.ResPath);
		}
		if (null != _1 && configDataGuildBattleGradeInfo != null)
		{
			_1.text = ConfigDataUtils._0024MGb(configDataGuildBattleGradeInfo.NameStrKey);
		}
	}

	public static void ShowPlayerSimpleInfoUITask(string _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && !(_1 == projectUPlayerContext.GamePlayer._0024ojD()))
		{
			GuildNetworkUtil.GetUserSummaryList(_1, OnGetUserSummaryBack);
		}
	}

	private static void OnGetUserSummaryBack(bool _1, List<UserSummary> _1)
	{
		if (_1 != null && _1.Count >= 1)
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(_1.get_Item(0), Vector3.zero, PostionType.Left);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private static void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private static void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(null, _1.UserId);
	}

	public static int GetTeamMaxNum()
	{
		return ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024mxd() : null)?._0024RbC() ?? 0;
	}

	public static void UpdateTeamInfoList(List<GuildExpeditionTeamInfo> _1)
	{
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024mxd() : null);
		int teamMaxNum = GetTeamMaxNum();
		if (teamMaxNum >= 1 && guild != null && _1 != null)
		{
			_1.Clear();
			for (int i = 0; i < teamMaxNum; i++)
			{
				_1.Add(guild.GetExpeditionTeam(i));
			}
		}
	}
}
