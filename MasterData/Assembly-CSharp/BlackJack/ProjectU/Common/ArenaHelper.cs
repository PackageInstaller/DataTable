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

	private const int _0024UY = 0;

	public static readonly string FirstRobotUserId = "_Robot" + 0;

	public static int m_arenaTicketItemId = 402060001;

	public static int _0024DDb(bool _1, ArenaOpponentDifficulty _1)
	{
		int key = (int)_1;
		if (_1 == ArenaOpponentDifficulty.Revenge)
		{
			key = 1;
		}
		int num = 0;
		Dictionary<int, ConfigDataArenaOpponentPointZoneInfo> index2ZoneInfos = ConfigDataArenaOpponentPointZoneInfo.Index2ZoneInfos;
		if (index2ZoneInfos.ContainsKey(key))
		{
			num = index2ZoneInfos.get_Item(key).VictoryPoint;
			if (_1)
			{
				num++;
			}
		}
		return num;
	}

	public static int _0024eDb(bool _1, ArenaOpponentDifficulty _1)
	{
		int result = 0;
		if (_1)
		{
			switch (_1)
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

	public static void _0024EDb(ArenaBattleReport _1, bool _1)
	{
		if (_1.m_isGiveUp && _1.m_battleState == 4)
		{
			TipWindowUITask.ShowTipWindow((_1.ReportInfo.AttackerInfo.UserId != GameStaticVar.gamePlayer._0024ojD()) ? StringTableId.StringTableId_ArenaReportTip_AttackerEscape : StringTableId.StringTableId_ArenaReportTip_DefenderEscape);
		}
		else if (ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value != _1.m_version)
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ArenaBattleReportVersionNotMatching), () =>
			{
				_0024fDb(_1, _1);
			}, null);
		}
		else
		{
			_0024fDb(_1, _1);
		}
	}

	public static void _0024fDb(ArenaBattleReport _1, bool _1)
	{
		int arenaBattleId = _1.ReportInfo.ArenaBattleId;
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(arenaBattleId);
		BattleReplayContext battleReplayContext = new BattleReplayContext
		{
			battleType = BattleType.BattleType_ArenaAttack,
			battleRecord = _1,
			arenaBattleId = configDataArenaBattleInfo.ID,
			battleSceneId = configDataArenaBattleInfo.BattleSceneId,
			skipDialog = false,
			skipPreCutScene = true,
			skipPostCutScene = false,
			arenaReport = _1,
			isReplayReport = true,
			isArena = _1
		};
		Singleton<BattleManager>.Instance.StartBattle(battleReplayContext, _1: false);
	}

	public static void _0024FDb(int _1, UITaskBase _1)
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1);
		int battleSceneId = configDataArenaBattleInfo.BattleSceneId;
		Action action = () =>
		{
			_1.Stop();
			BattleActorInfoManager.CreateBattleActorInfoManager();
			Singleton<BattleSceneManager>.Instance.Start(battleSceneId, SceneType.Arena, () =>
			{
				ArenaFormationUITask.StartUITask(_1, null, () =>
				{
					LoadingUITask.StopLoadingUITask();
				});
			});
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
	}

	public static void _0024gDb(int _1, Action _1)
	{
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1);
		if (configDataArenaBattleInfo == null)
		{
			Debug.LogError("[Arena] 竞技场地图id不存在，id = " + _1);
			return;
		}
		int battleSceneId = configDataArenaBattleInfo.BattleSceneId;
		Action action = () =>
		{
			Singleton<BattleSceneManager>.Instance.Stop();
			Singleton<BattleSceneManager>.Instance.Start(battleSceneId, SceneType.Arena, () =>
			{
				if (_1 != null)
				{
					_1();
				}
				LoadingUITask.StopLoadingUITask();
			});
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
	}

	public static string _0024GDb(int _1)
	{
		if (_1 <= 0)
		{
			return "None";
		}
		return _1 switch
		{
			1 => "First", 
			2 => "Second", 
			3 => "Third", 
			_ => "Other", 
		};
	}

	public static string _0024hDb(int _1)
	{
		TimeSpan timeSpan = _0024HDb(_1);
		return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ArenaSeasonTimeText), UIUtility.TimeSpanToString2(timeSpan));
	}

	public static TimeSpan _0024HDb(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.GamePlayer._0024dGD() - projectUPlayerContext.GetCurrServerTime();
		}
		return new TimeSpan(60, 0, 0, 0);
	}

	public static bool _0024iDb(bool _1 = true, bool _1 = false)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Arena, _1))
		{
			return false;
		}
		if (!_1 && GameStaticVar.gamePlayer._0024gGD())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaresultCanNotBattle);
			}
			return false;
		}
		if (GameStaticVar.gamePlayer._0024HGD())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaSeasonSettlement);
			}
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_Arena, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Arena);
			}
			return false;
		}
		return true;
	}

	public static bool _0024IDb(bool _1 = true)
	{
		if (!_0024iDb(_1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_ArenaSweep, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ArenaSweep);
			}
			return false;
		}
		return true;
	}

	public static bool _0024jDb(ArenaPlayerInfo _1)
	{
		if (_1.Level == 1)
		{
			return false;
		}
		foreach (int item in _1.RewardReceivedLevel)
		{
			if (item >= _1.Level)
			{
				return false;
			}
		}
		return true;
	}

	public static bool _0024JDb(ArenaPlayerInfo _1)
	{
		return GameStaticVar.gamePlayer._0024vGD() > 0;
	}

	public static bool _0024kDb(ArenaPlayerInfo _1)
	{
		for (int i = 1; i <= 3; i++)
		{
			if (!_1.ReceivedVictoryPointsRewardIndexes.Contains(i) && _1.VictoryPoints >= ConfigDataLoader.Instance.GetConfigDataArenaVictoryPointsRewardInfo(i).VictoryPoints)
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024KDb(ArenaPlayerInfo _1)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024lxD(MissionType.MissionType_ArenaChallenge))
		{
			if ((item._0024tHe() || !item._0024RHe().IsClientHide) && item._0024tHe())
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024lDb()
	{
		if (!_0024iDb(false, true))
		{
			return false;
		}
		ArenaPlayerInfo arenaPlayerInfo = GameStaticVar.gamePlayer._0024jGD();
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ((arenaPlayerInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(arenaPlayerInfo.Season));
		if (configDataArenaSeasonInfo == null)
		{
			return false;
		}
		IEnumerable<int> completedMissions = GameStaticVar.gamePlayer._0024LxD();
		return configDataArenaSeasonInfo.CopreationTaskList.Any((ArenaSeasonInfoCopreationTaskList arenaSeasonInfoCopreationTaskList) => completedMissions.Contains(arenaSeasonInfoCopreationTaskList.MissionId) || GameStaticVar.gamePlayer._0024mxD(arenaSeasonInfoCopreationTaskList.MissionId) != null);
	}

	public static void _0024LDb(ArenaPlayerInfo _1)
	{
		if (!_0024lDb())
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ARENA_REWARD_SHILUN, 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ARENA_REWARD_SHILUN, _0024mDb(_1) ? 1 : 0);
		}
	}

	public static bool _0024mDb(ArenaPlayerInfo _1)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024lxD(MissionType.MissionType_ArenaCopreation))
		{
			if ((item._0024tHe() || !item._0024RHe().IsClientHide) && item._0024tHe() && !item._0024WHe(GameStaticVar.gamePlayer._0024NTd()))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024MDb(ArenaPlayerInfo _1)
	{
		foreach (KeyValuePair<int, ArenaDefensiveInfo> item in _1.BattleMap2Defensive)
		{
			if (_0024nDb(_1, item.Value.ArenaBattleId))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024nDb(ArenaPlayerInfo _1, int _1)
	{
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1);
		if (configDataArenaBattleInfo != null)
		{
			_1.DefendMapId2SuccessTimes.TryGetValue(_1, out var value);
			foreach (int defendAchievementId in configDataArenaBattleInfo.DefendAchievementIds)
			{
				if (!_1.DefendAchievementReceivedIds.Contains(defendAchievementId))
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

	public static bool _0024NDb(int _1)
	{
		return GameStaticVar.gamePlayer._0024vzd(GameFunctionType.GameFunctionType_ArenaDefendMap, _1);
	}

	public static bool _0024oDb(ArenaPlayerInfo _1)
	{
		foreach (KeyValuePair<int, ArenaDefensiveInfo> item in _1.BattleMap2Defensive)
		{
			if (GameStaticVar.gamePlayer._0024vzd(GameFunctionType.GameFunctionType_ArenaDefendMap, item.Key))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024ODb(ArenaPlayerInfo _1)
	{
		if (_0024jDb(_1) || _0024JDb(_1) || _0024kDb(_1) || _0024KDb(_1) || _0024mDb(_1) || _0024MDb(_1) || _0024oDb(_1))
		{
			return true;
		}
		return false;
	}

	public static bool _0024pDb()
	{
		return GameStaticVar.gamePlayer._0024MGD() > 0;
	}

	public static ArenaBattleReportInfo _0024PDb()
	{
		ArenaBattleReportInfo arenaBattleReportInfo = null;
		List<ArenaBattleReportInfo> list = GameStaticVar.gamePlayer._0024BGD();
		if (list != null && list.Count > 0)
		{
			DateTime dateTime = UnnaturalTimeCalculator._0024vMb(GameStaticVar.playerContext.GamePlayer._0024NTd());
			DateTime dateTime2 = dateTime.AddDays(1.0);
			foreach (ArenaBattleReportInfo item in list)
			{
				if (!(item.DefenderInfo.UserId == FirstRobotUserId) && item.AttackerInfo.UserId == GameStaticVar.gamePlayer._0024ojD() && item.AttackerInfo.GotArenaPoints > 0 && (arenaBattleReportInfo == null || arenaBattleReportInfo.CreateTime <= item.CreateTime) && item.CreateTime >= dateTime.Ticks && item.CreateTime < dateTime2.Ticks)
				{
					arenaBattleReportInfo = item;
				}
			}
		}
		return arenaBattleReportInfo;
	}
}
