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

	public static bool IsGuildBattleValid(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GuildBattle, p1))
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GuildBattle, p1))
		{
			return false;
		}
		return IsInGuild(p1);
	}

	public static bool IsGuildResearchValid(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GuildTalentDonate, p1))
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GuildTalentDonate, p1))
		{
			return false;
		}
		return IsInGuild(p1);
	}

	public static bool IsInGuild(bool p1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChatOfNoGuide);
			}
			return false;
		}
		return true;
	}

	public static void SendGetGuildBattleInfoReq(Action<bool> p1)
	{
		GuildBattleInfoGetReqNetTask guildBattleInfoGetReqNetTask = new GuildBattleInfoGetReqNetTask();
		guildBattleInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleInfoGetReqNetTask guildBattleInfoGetReqNetTask2 = task as GuildBattleInfoGetReqNetTask;
			if (guildBattleInfoGetReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBattleInfoGetReqNetTask2.Result);
				if (p1 != null)
				{
					p1(obj: false);
				}
			}
			else
			{
				GuildNetworkUtil.UpdateGuildInfo(null, p1);
			}
		};
		guildBattleInfoGetReqNetTask.Start();
	}

	public static void GetInfoAndUpdateGuildBattleUI(Action<bool> p1 = null, string p2 = "BattleTimer")
	{
		Debug.Log($"GuildBattle M GetInfoAndUpdateGuildBattleUI {p2}");
		SendGetGuildBattleInfoReq((bool flag) =>
		{
			if (flag && UIManager.Instance.FindUITaskWithName(GuildBattleMainUITask.m_taskName) is GuildBattleMainUITask { State: Task.TaskState.Running } guildBattleMainUITask)
			{
				guildBattleMainUITask.UpdateUIFromPipelineStart();
			}
			if (p1 != null)
			{
				p1(flag);
			}
		});
	}

	public static bool isMeChairOrViceChair()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return false;
		}
		GuildTitle titleByUserId = GuildUIUtil.GetTitleByUserId(projectUPlayerContext.GamePlayer._0024qkD());
		if (titleByUserId != GuildTitle.Chairman)
		{
			return titleByUserId == GuildTitle.ViceChairman;
		}
		return true;
	}

	public static ConfigDataGuildBattleInfo GetGuildBattleConfig()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataGuildBattleInfo configDataGuildBattleInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?.GetGuildBattleConfig();
		if (configDataGuildBattleInfo == null && projectUPlayerContext != null)
		{
			return GuildBattleHelper._0024Zjb(projectUPlayerContext.GetCurrServerTime());
		}
		return configDataGuildBattleInfo;
	}

	public static bool HaveCloseNextSeason()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024oyd() == null)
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
		if (!IsInGuild(p1: false))
		{
			return false;
		}
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024oyd().GetGuildBattleEntityStaticInfo().ApplyInfo.IsApply;
	}

	public static GuildBattleStage GetStage()
	{
		GuildBattleMainUITest battleMainUITest = GetBattleMainUITest();
		if (IsClientGM())
		{
			return battleMainUITest.m_stage;
		}
		if (!IsInGuild(p1: false))
		{
			return GuildBattleStage.None;
		}
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().SeasonInfo.Stage;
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
		if (!IsInGuild(p1: false))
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
		if (!IsInGuild(p1: false))
		{
			return 0;
		}
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList.Count + 1;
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

	public static GuildBattleEntityGroupInfo.EntitySummary GetOtherGuildSummaryByIdx(int p1)
	{
		if (!IsInGuild(p1: false))
		{
			return null;
		}
		List<GuildBattleEntityGroupInfo.EntitySummary> clientEntityList = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList;
		if (p1 < clientEntityList.Count)
		{
			return clientEntityList.get_Item(p1);
		}
		return null;
	}

	public static int GetGuildAttackInstruction(ulong p1)
	{
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null);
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
			if (item.Key == p1)
			{
				result = item.Value;
				break;
			}
		}
		return result;
	}

	public static string GetGuildAttackInstructionStateName(int p1)
	{
		return p1 switch
		{
			1 => "Priority", 
			2 => "Free", 
			3 => "AtLast", 
			4 => "Friend", 
			_ => "None", 
		};
	}

	public static int GetGuildDefentRank(ulong p1)
	{
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null);
		if (guild == null || isBeforeBattle())
		{
			return 0;
		}
		int num = 0;
		if (p1 == guild._0024rBC())
		{
			num = guild.GetGuildBattleEntityDynamicInfo().AttackInfo.AttackIndexInfo.AttackIdx;
		}
		else
		{
			foreach (GuildBattleEntityGroupInfo.EntitySummary clientEntity in guild.GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList)
			{
				if (clientEntity.GuildId == p1)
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

	public static ConfigDataGuildBattlePveLevelInfo GetPVEBattleLevelByLibraryId(int p1)
	{
		if (!IsInGuild(p1: false))
		{
			return null;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int curPveLevelGroupId = projectUPlayerContext.GamePlayer._0024oyd().GetCurPveLevelGroupId(p1);
		int p2 = ((curPveLevelGroupId > 0) ? projectUPlayerContext.GamePlayer._0024ZBe(curPveLevelGroupId) : 0);
		return ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(p2);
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

	public static int GetServerDayOfYear(DateTime p1)
	{
		if (p1.Hour < 5)
		{
			return p1.DayOfYear - 1;
		}
		return p1.DayOfYear;
	}

	public static int GetLastGuildBattleOpenUIDayOfYear()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int p = 0;
		projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 1000, out p);
		return p;
	}

	public static int GetLastGuildBattleRedPointOpenUIDayOfYear()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int p = 0;
		if (!projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 1008, out p))
		{
			return -2;
		}
		return p;
	}

	public static int GetLastGuildBattleStageRemindSeasonId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int p = 0;
		if (!projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 1009, out p))
		{
			return 0;
		}
		return p;
	}

	public static int GetLastGuildBattleStageRemindStage()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int p = 0;
		if (!projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 1010, out p))
		{
			return 0;
		}
		return p;
	}

	public static int GetSeverSeasonId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !IsInGuild(p1: false))
		{
			return 0;
		}
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo();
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
		if (!projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 1003, out var p))
		{
			return -1;
		}
		return p;
	}

	public static int GetLastApplyHintSeasonId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return -1;
		}
		if (!projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 1001, out var p))
		{
			return -1;
		}
		return p;
	}

	public static int GetLastInstructionSeasonId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return -1;
		}
		if (!projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 1011, out var p))
		{
			return -1;
		}
		return p;
	}

	public static GuildBattleStage GetLastStage()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return GuildBattleStage.None;
		}
		if (!projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 1005, out var p))
		{
			return GuildBattleStage.None;
		}
		return (GuildBattleStage)p;
	}

	public static void UpdateLastGuildBattleOpenUIDayOfYear(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int lastGuildBattleOpenUIDayOfYear = GetLastGuildBattleOpenUIDayOfYear();
			if (p1 != lastGuildBattleOpenUIDayOfYear)
			{
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 1000);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 1000, p1);
			}
		}
	}

	public static void UpdateLastGuildBattleStageRemindSeasonId(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int lastGuildBattleStageRemindSeasonId = GetLastGuildBattleStageRemindSeasonId();
			if (p1 != lastGuildBattleStageRemindSeasonId)
			{
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 1009);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 1009, p1);
			}
		}
	}

	public static void UpdateLastGuildBattleStageRemindStage(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int lastGuildBattleStageRemindStage = GetLastGuildBattleStageRemindStage();
			if (p1 != lastGuildBattleStageRemindStage)
			{
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 1010);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 1010, p1);
			}
		}
	}

	public static void UpdateLastGuildBattleRedPointOpenUIDayOfYear(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int lastGuildBattleRedPointOpenUIDayOfYear = GetLastGuildBattleRedPointOpenUIDayOfYear();
			if (p1 != lastGuildBattleRedPointOpenUIDayOfYear)
			{
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 1008);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 1008, p1);
			}
		}
	}

	public static void UpdateLastApplyHintSeasonId(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(p1: false))
		{
			int lastApplyHintSeasonId = GetLastApplyHintSeasonId();
			if (p1 != lastApplyHintSeasonId)
			{
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 1001);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 1001, p1);
			}
		}
	}

	public static void UpdateLastInstructionSeasonId(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(p1: false))
		{
			int lastInstructionSeasonId = GetLastInstructionSeasonId();
			if (p1 != lastInstructionSeasonId)
			{
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 1011);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 1011, p1);
			}
		}
	}

	public static void UpdateLastSeasonId(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(p1: false))
		{
			int lastSeasonId = GetLastSeasonId();
			if (p1 != lastSeasonId)
			{
				projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 1003);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 1003, p1);
			}
		}
	}

	public static void UpdateLastStage(GuildBattleStage p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(p1: false) && GetLastStage() != p1)
		{
			projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 1005);
			projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 1005, (int)p1);
		}
	}

	public static List<int> GetLastStagePVERandomStates()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		if (!projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_GuildBattle, 1004, out var p))
		{
			return null;
		}
		return p;
	}

	public static void UpdateLastStagePVERandomStates(List<int> p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			List<int> lastStagePVERandomStates = GetLastStagePVERandomStates();
			if (lastStagePVERandomStates != null || p1 != null)
			{
				projectUPlayerContext.GamePlayer._0024dAD(GameFunctionType.GameFunctionType_GuildBattle, 1004);
				projectUPlayerContext.GamePlayer._0024CAD(GameFunctionType.GameFunctionType_GuildBattle, 1004, p1);
			}
		}
	}

	public static List<int> GetLastDistances()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !IsInGuild(p1: false))
		{
			return null;
		}
		if (!projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_GuildBattle, 1002, out var p))
		{
			return null;
		}
		return p;
	}

	public static void UpdateLastDistances(List<int> p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && IsInGuild(p1: false))
		{
			projectUPlayerContext.GamePlayer._0024dAD(GameFunctionType.GameFunctionType_GuildBattle, 1002);
			projectUPlayerContext.GamePlayer._0024CAD(GameFunctionType.GameFunctionType_GuildBattle, 1002, p1);
		}
	}

	public static int GetLastBattleReplayIndex()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		if (!projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_GuildBattle, 1007, out var p))
		{
			return 0;
		}
		return p;
	}

	public static void UpdateLastBattleReplayIndex(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && GetLastBattleReplayIndex() != p1)
		{
			projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 1007);
			projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 1007, p1);
		}
	}

	public static void ShowGuildBattleGrade(GameObject p1, GameObject p2, Image p3, Text p4)
	{
		if (IsInGuild(p1: false))
		{
			GuildBattleUtil.ParseGradeScore((GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024oyd().GetGuildBattleEntityStaticInfo().BasicInfo.GradeScore, out var p5, out var p6);
			ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)p5);
			GameObjectUtility.SetGameObjectChildrenActiveCount(p1, p6);
			GameObjectUtility.SetGameObjectChildrenActiveCount(p2, configDataGuildBattleGradeInfo?.StarLimit ?? 0);
			if (null != p3 && configDataGuildBattleGradeInfo != null)
			{
				p3.sprite = AssetUtility.GetSprite(configDataGuildBattleGradeInfo.ResPath);
			}
			if (null != p4 && configDataGuildBattleGradeInfo != null)
			{
				p4.text = ConfigDataUtils._0024Shb(configDataGuildBattleGradeInfo.NameStrKey);
			}
		}
	}

	public static void ShowGuildBattleGrade(GameObject p1, Image p2, Text p3)
	{
		if (IsInGuild(p1: false))
		{
			int gradeScore = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024oyd().GetGuildBattleEntityStaticInfo().BasicInfo.GradeScore;
			ShowGuildBattleGrade(p1, p2, p3, gradeScore);
		}
	}

	public static void ShowGuildBattleGrade(GameObject p1, Image p2, Text p3, int p4)
	{
		GuildBattleUtil.ParseGradeScore(p4, out var p5, out var p6);
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)p5);
		int num = configDataGuildBattleGradeInfo?.StarLimit ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(p1, 0);
		Transform transform = ((num <= p1.transform.childCount && num > 0) ? p1.transform.GetChild(num - 1) : null);
		if (null != transform)
		{
			transform.SetActiveSafely(p2: true);
			GameObject p7;
			if (transform.childCount > 1)
			{
				p7 = transform.GetChild(1).gameObject;
			}
			else
			{
				p7 = ((transform.childCount > 0) ? transform.GetChild(0).gameObject : null);
			}
			GameObject p8 = ((transform.childCount > 1) ? transform.GetChild(0).gameObject : null);
			GameObjectUtility.SetGameObjectChildrenActiveCount(p7, p6);
			GameObjectUtility.SetGameObjectChildrenActiveCount(p8, num);
		}
		if (null != p2 && configDataGuildBattleGradeInfo != null)
		{
			p2.sprite = AssetUtility.GetSprite(configDataGuildBattleGradeInfo.ResPath);
		}
		if (null != p3 && configDataGuildBattleGradeInfo != null)
		{
			p3.text = ConfigDataUtils._0024Shb(configDataGuildBattleGradeInfo.NameStrKey);
		}
	}

	public static void ShowPlayerSimpleInfoUITask(string p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && !(p1 == projectUPlayerContext.GamePlayer._0024qkD()))
		{
			GuildNetworkUtil.GetUserSummaryList(p1, OnGetUserSummaryBack);
		}
	}

	private static void OnGetUserSummaryBack(bool p1, List<UserSummary> p2)
	{
		if (p2 != null && p2.Count >= 1)
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(p2.get_Item(0), Vector3.zero, PostionType.Left);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private static void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask p1)
	{
		if (p1 != null)
		{
			p1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			p1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private static void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask p1, UserSummary p2)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(null, p2.UserId);
	}

	public static int GetTeamMaxNum()
	{
		return ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?._0024McC() ?? 0;
	}

	public static void UpdateTeamInfoList(List<GuildExpeditionTeamInfo> p1)
	{
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null);
		int teamMaxNum = GetTeamMaxNum();
		if (teamMaxNum >= 1 && guild != null && p1 != null)
		{
			p1.Clear();
			for (int i = 0; i < teamMaxNum; i++)
			{
				p1.Add(guild.GetExpeditionTeam(i));
			}
		}
	}
}
