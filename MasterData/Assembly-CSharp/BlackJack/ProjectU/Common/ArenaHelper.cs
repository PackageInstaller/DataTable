using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.Common;

public class ArenaHelper
{
	public const string ArenaRobotUserIdPrefix = "_Robot";

	private const int _0024lz = 0;

	public static readonly string FirstRobotUserId = "_Robot" + 0;

	public static int m_arenaTicketItemId = 402060001;

	public static int _0024jeb(bool p1, ArenaOpponentDifficulty p2)
	{
		int key = (int)p2;
		if (p2 == ArenaOpponentDifficulty.Revenge)
		{
			key = 1;
		}
		int num = 0;
		Dictionary<int, ConfigDataArenaOpponentPointZoneInfo> index2ZoneInfos = ConfigDataArenaOpponentPointZoneInfo.Index2ZoneInfos;
		if (index2ZoneInfos.ContainsKey(key))
		{
			num = index2ZoneInfos.get_Item(key).VictoryPoint;
			if (p1)
			{
				num++;
			}
		}
		return num;
	}

	public static int _0024Jeb(bool p1, ArenaOpponentDifficulty p2)
	{
		int result = 0;
		if (p1)
		{
			switch (p2)
			{
			case ArenaOpponentDifficulty.Mystical:
				result = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleWinHighLVExp);
				break;
			case ArenaOpponentDifficulty.Middle:
			case ArenaOpponentDifficulty.Revenge:
				result = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleWinMiddleLVExp);
				break;
			case ArenaOpponentDifficulty.Low:
				result = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleWinLowLVExp);
				break;
			}
		}
		else
		{
			result = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleFailExp);
		}
		return result;
	}

	public static void _0024keb(ArenaBattleReport p1, bool p2)
	{
		if (p1.m_isGiveUp && p1.m_battleState == 4)
		{
			TipWindowUITask.ShowTipWindow((p1.ReportInfo.AttackerInfo.UserId != GameStaticVar.gamePlayer._0024qkD()) ? StringTableId.StringTableId_ArenaReportTip_AttackerEscape : StringTableId.StringTableId_ArenaReportTip_DefenderEscape);
		}
		else if (ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value != p1.m_version)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaBattleReportVersionNotMatching), () =>
			{
				_0024Keb(p1, p2);
			}, null);
		}
		else
		{
			_0024Keb(p1, p2);
		}
	}

	public static void _0024Keb(ArenaBattleReport p1, bool p2)
	{
		int arenaBattleId = p1.ReportInfo.ArenaBattleId;
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(arenaBattleId);
		BattleReplayContext p3 = new BattleReplayContext
		{
			battleType = BattleType.BattleType_ArenaAttack,
			battleRecord = p1,
			arenaBattleId = configDataArenaBattleInfo.ID,
			battleSceneId = configDataArenaBattleInfo.BattleSceneId,
			skipDialog = false,
			skipPreCutScene = true,
			skipPostCutScene = false,
			arenaReport = p1,
			isReplayReport = true,
			isArena = p2
		};
		Singleton<BattleManager>.Instance.StartBattle(p3, p2: false);
	}

	public static void _0024leb(int p1, UITaskBase p2)
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p1);
		int battleSceneId = configDataArenaBattleInfo.BattleSceneId;
		Action p3 = () =>
		{
			p2.Stop();
			BattleActorInfoManager.CreateBattleActorInfoManager();
			Singleton<BattleSceneManager>.Instance.Start(battleSceneId, SceneType.Arena, () =>
			{
				ArenaFormationUITask.StartUITask(p1, null, () =>
				{
					LoadingUITask.StopLoadingUITask();
				});
			});
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, p3);
	}

	public static void _0024Leb(int p1, Action p2)
	{
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p1);
		if (configDataArenaBattleInfo == null)
		{
			Debug.LogError("[Arena] 竞技场地图id不存在，id = " + p1);
			return;
		}
		int battleSceneId = configDataArenaBattleInfo.BattleSceneId;
		Action p3 = () =>
		{
			Singleton<BattleSceneManager>.Instance.Stop();
			Singleton<BattleSceneManager>.Instance.Start(battleSceneId, SceneType.Arena, () =>
			{
				if (p2 != null)
				{
					p2();
				}
				LoadingUITask.StopLoadingUITask();
			});
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, p3);
	}

	public static string _0024meb(int p1)
	{
		if (p1 <= 0)
		{
			return "None";
		}
		return p1 switch
		{
			1 => "First", 
			2 => "Second", 
			3 => "Third", 
			_ => "Other", 
		};
	}

	public static string _0024Meb(int p1)
	{
		TimeSpan p2 = _0024neb(p1);
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaSeasonTimeText), UIUtility.TimeSpanToString2(p2));
	}

	public static TimeSpan _0024neb(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.GamePlayer._0024fHD() - projectUPlayerContext.GetCurrServerTime();
		}
		return new TimeSpan(60, 0, 0, 0);
	}

	public static bool _0024Neb(bool p1 = true, bool p2 = false)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Arena, p1))
		{
			return false;
		}
		if (!p2 && GameStaticVar.gamePlayer._0024iHD())
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaresultCanNotBattle);
			}
			return false;
		}
		if (GameStaticVar.gamePlayer._0024JHD())
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaSeasonSettlement);
			}
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_Arena, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Arena);
			}
			return false;
		}
		return true;
	}

	public static bool _0024oeb(bool p1 = true)
	{
		if (!_0024Neb(p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_ArenaSweep, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ArenaSweep);
			}
			return false;
		}
		return true;
	}

	public static bool _0024Oeb(ArenaPlayerInfo p1)
	{
		if (p1.Level == 1)
		{
			return false;
		}
		foreach (int item in p1.RewardReceivedLevel)
		{
			if (item >= p1.Level)
			{
				return false;
			}
		}
		return true;
	}

	public static bool _0024peb(ArenaPlayerInfo p1)
	{
		return GameStaticVar.gamePlayer._0024xHD() > 0;
	}

	public static bool _0024Peb(ArenaPlayerInfo p1)
	{
		for (int i = 1; i <= 3; i++)
		{
			if (!p1.ReceivedVictoryPointsRewardIndexes.Contains(i) && p1.VictoryPoints >= ConfigDataLoader.Instance.GetConfigDataArenaVictoryPointsRewardInfo(i).VictoryPoints)
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024qeb(ArenaPlayerInfo p1)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_ArenaChallenge))
		{
			if ((item._0024ije() || !item._0024Gje().IsClientHide) && item._0024ije())
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024Qeb()
	{
		if (!_0024Neb(p1: false, p2: true))
		{
			return false;
		}
		ArenaPlayerInfo arenaPlayerInfo = GameStaticVar.gamePlayer._0024lHD();
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ((arenaPlayerInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(arenaPlayerInfo.Season));
		if (configDataArenaSeasonInfo == null)
		{
			return false;
		}
		IEnumerable<int> completedMissions = GameStaticVar.gamePlayer._0024NyD();
		return configDataArenaSeasonInfo.CopreationTaskList.Any((ArenaSeasonInfoCopreationTaskList p1) => completedMissions.Contains(p1.MissionId) || GameStaticVar.gamePlayer._0024oyD(p1.MissionId) != null);
	}

	public static void _0024reb(ArenaPlayerInfo p1)
	{
		if (!_0024Qeb())
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ARENA_REWARD_SHILUN, 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ARENA_REWARD_SHILUN, _0024Reb(p1) ? 1 : 0);
		}
	}

	public static bool _0024Reb(ArenaPlayerInfo p1)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_ArenaCopreation))
		{
			if ((item._0024ije() || !item._0024Gje().IsClientHide) && item._0024ije() && !item._0024Lje(GameStaticVar.gamePlayer._0024PUd()))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024seb(ArenaPlayerInfo p1)
	{
		foreach (KeyValuePair<int, ArenaDefensiveInfo> item in p1.BattleMap2Defensive)
		{
			if (_0024Seb(p1, item.Value.ArenaBattleId))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024Seb(ArenaPlayerInfo p1, int p2)
	{
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p2);
		if (configDataArenaBattleInfo != null)
		{
			p1.DefendMapId2SuccessTimes.TryGetValue(p2, out var value);
			foreach (int defendAchievementId in configDataArenaBattleInfo.DefendAchievementIds)
			{
				if (!p1.DefendAchievementReceivedIds.Contains(defendAchievementId))
				{
					ConfigDataArenaDefendAchievementInfo configDataArenaDefendAchievementInfo = ConfigDataLoader.Instance.GetConfigDataArenaDefendAchievementInfo(defendAchievementId);
					if (configDataArenaDefendAchievementInfo != null && configDataArenaDefendAchievementInfo.DefendSuccessTimes <= value)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool _0024teb(int p1)
	{
		return GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_ArenaDefendMap, p1);
	}

	public static bool _0024Teb(ArenaPlayerInfo p1)
	{
		foreach (KeyValuePair<int, ArenaDefensiveInfo> item in p1.BattleMap2Defensive)
		{
			if (GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_ArenaDefendMap, item.Key))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024ueb(ArenaPlayerInfo p1)
	{
		if (_0024Oeb(p1) || _0024peb(p1) || _0024Peb(p1) || _0024qeb(p1) || _0024Reb(p1) || _0024seb(p1) || _0024Teb(p1))
		{
			return true;
		}
		return false;
	}

	public static bool _0024Ueb()
	{
		return GameStaticVar.gamePlayer._0024OHD() > 0;
	}

	public static ArenaBattleReportInfo _0024veb()
	{
		ArenaBattleReportInfo arenaBattleReportInfo = null;
		List<ArenaBattleReportInfo> list = GameStaticVar.gamePlayer._0024DHD();
		if (list != null && list.Count > 0)
		{
			DateTime dateTime = UnnaturalTimeCalculator._0024bNb(GameStaticVar.playerContext.GamePlayer._0024PUd());
			DateTime dateTime2 = dateTime.AddDays(1.0);
			foreach (ArenaBattleReportInfo item in list)
			{
				if (!(item.DefenderInfo.UserId == FirstRobotUserId) && item.AttackerInfo.UserId == GameStaticVar.gamePlayer._0024qkD() && item.AttackerInfo.GotArenaPoints > 0 && (arenaBattleReportInfo == null || arenaBattleReportInfo.CreateTime <= item.CreateTime) && item.CreateTime >= dateTime.Ticks && item.CreateTime < dateTime2.Ticks)
				{
					arenaBattleReportInfo = item;
				}
			}
		}
		return arenaBattleReportInfo;
	}
}
