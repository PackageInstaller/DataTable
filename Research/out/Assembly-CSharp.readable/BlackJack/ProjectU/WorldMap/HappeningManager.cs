using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class HappeningManager : Singleton<HappeningManager>
{
	private const string BattleOncePerformanceKey = "BATTLEONCEPERRFORMANCE_{0}_{1}_{2}";

	private const string BattleOncePerformanceEnableKey = "BATTLEONCEPRERFORMANCEENABLE_{0}";

	private Happening m_happening = new Happening();

	private WorldMapVarContent m_mapVarContent = new WorldMapVarContent();

	public WorldMapStepActionBase TopAction
	{
		get
		{
			Happening happening = m_happening;
			if (happening.m_step == HappeningStep.None)
			{
				return null;
			}
			if (happening.m_actionBase.Count <= 0)
			{
				return null;
			}
			return happening.m_actionBase.get_Item(0);
		}
	}

	public Happening Happening => m_happening;

	public WorldMapVarContent MapVarContent => m_mapVarContent;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void StartWaypointEvent(int p1, WayPointInfo p2, WayPointInfo p3, bool p4 = false, Action p5 = null)
	{
		if (p1 <= 0)
		{
			Debug.LogError("event is 0, error !");
			return;
		}
		WayPointEventInfo info = new WayPointEventInfo(p1, p2);
		m_happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, info, p2, p3, info.m_battleSceneId);
		if (p4)
		{
			int p6 = 0;
			if (!m_playerContext.GamePlayer._0024LXD(p2.m_id, p1, 0, out p6))
			{
				WorldMapUtil.HandlePlayerMoveError(p6, p1);
				p5?.Invoke();
				return;
			}
		}
		switch (info.m_eventConfInfo.FuncType)
		{
		case WayPointEventFuncType.WayPointEventFuncType_DirectBattle:
			StartHappening(BattleType.BattleType_WayPointEvent, info.m_battleSceneId, info.m_dialogInfoBefore);
			return;
		case WayPointEventFuncType.WayPointEventFuncType_Battle:
			ShowBattlePanel();
			return;
		case WayPointEventFuncType.WayPointEventFuncType_Monster:
			WorldMapEnterSmallScenarioUITask.StartUITask(p1, () =>
			{
				StartHappening(BattleType.BattleType_WayPointEvent, info.m_battleSceneId, info.m_dialogInfoBefore);
			});
			return;
		case WayPointEventFuncType.WayPointEventFuncType_Dialog:
		case WayPointEventFuncType.WayPointEventFuncType_TreasureBox:
			StartHappening(BattleType.BattleType_WayPointEvent, info.m_battleSceneId, info.m_dialogInfoBefore);
			return;
		case WayPointEventFuncType.WayPointEventFuncType_Transfer:
			MapTransferChange(p1, p2);
			return;
		}
		if (p2.Config.WayPointType == WayPointType.WayPointType_Mirror)
		{
			if (WorldMapTask.Instance() != null)
			{
				WorldMapTask.Instance().ChangeToMirrorState();
			}
		}
		else
		{
			Debug.LogError("Happening error !!!");
		}
	}

	private void MapTransferChange(int p1, WayPointInfo p2)
	{
		int funcTypeParam = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1).FuncTypeParam;
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(funcTypeParam);
		if (configDataWorldMapInfo == null)
		{
			Debug.LogError("in confTargetWorld, confTargetWorld is null!");
		}
		else if (WorldMapUtil.GetCurMapInfo().Type == configDataWorldMapInfo.Type)
		{
			WorldMapTask.Instance().ChangeWorldMap(funcTypeParam, WorldMapPipeType.MazeAndMapChange);
		}
		else
		{
			MazeBoxUITask.ShowMazeBoxUITask(funcTypeParam);
		}
	}

	public void StartHappening(BattleType p1, int p2, ConfigDataDialogueInfo p3, int p4 = 0, bool p5 = false, bool p6 = false)
	{
		SetOncePerformanceEnable(p1: false);
		m_happening.InitlizeDialogAndBattle(p1, p2, p3, p4, p5, p6);
		NextHappeningStep();
	}

	public void RecordBattleEndStep(BattleType p1, Dictionary<string, object> p2, bool p3)
	{
		m_happening.RecordBattleEndStep(p1, p2, p3);
	}

	public void NextHappeningStep()
	{
		Happening happening = m_happening;
		if (happening.m_step == HappeningStep.None)
		{
			if (WorldMapTask.IsActive || XianJianMapTask.IsActive || BaoQingTianMapTask.IsActive)
			{
				CommonUtility.FireWorldMapEnterEnd();
			}
		}
		else if (happening.ActionBase.Count <= 0)
		{
			happening.StepEnd();
		}
		else
		{
			WorldMapStepActionBase worldMapStepActionBase = happening.m_actionBase.get_Item(0);
			happening.m_actionBase.RemoveAt(0);
			happening.m_step = worldMapStepActionBase.Step;
			worldMapStepActionBase.Start(this, null);
		}
	}

	public void StartBattleHappening(BattleType p1, int p2, ConfigDataDialogueInfo p3 = null)
	{
		Happening happening = m_happening;
		happening.Clear();
		happening.m_battleType = p1;
		happening.m_levelId = p2;
		switch (p1)
		{
		case BattleType.BattleType_Rift:
			RiftUtils.SetRiftBattleSectionId(p2);
			StartRiftBattleHappening(p2);
			break;
		case BattleType.BattleType_Level:
		{
			ConfigDataBattleLevelInfo configDataBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataBattleLevelInfo(p2);
			if (configDataBattleLevelInfo == null)
			{
				Debug.LogError("in WorldMapTask_happening, start battleLEvel Error !");
			}
			else
			{
				StartHappening(BattleType.BattleType_Level, configDataBattleLevelInfo.BattleSceneID, null);
			}
			break;
		}
		case BattleType.BattleType_Halloween:
			if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2) == null)
			{
				Debug.LogError("in WorldMapTask_happening, start Halloween Error !");
			}
			else
			{
				StartHappening(p1, p2, null);
			}
			break;
		case BattleType.BattleType_MoziScenario:
		{
			ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(p2);
			if (configDataMoziBattleSectionInfo == null)
			{
				Debug.LogError("in WorldMapTask_happening, start MoziScenario Error !");
				break;
			}
			ConfigDataDialogueInfo configDataDialogueInfo2 = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataMoziBattleSectionInfo.DialogBeforeId);
			StartHappening(BattleType.BattleType_MoziScenario, configDataMoziBattleSectionInfo.BattleSceneId, configDataDialogueInfo2);
			break;
		}
		case BattleType.BattleType_YiJianLu:
			StartYiJianLuBattleHappening(p2);
			break;
		case BattleType.BattleType_YunShan:
		{
			ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p2);
			if (configDataYunShanEventInfo == null || configDataYunShanEventInfo.TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_Battle)
			{
				Debug.LogError("in WorldMapTask_happening, start YunShan Error !");
				break;
			}
			ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataYunShanEventInfo.DialogBeforeId);
			StartHappening(BattleType.BattleType_YunShan, configDataYunShanEventInfo.Param, configDataDialogueInfo);
			break;
		}
		case BattleType.BattleType_BaoQingTian:
		case BattleType.BattleType_CliqueChallengeNormal:
		case BattleType.BattleType_CliqueChallengeChallenge:
			StartHappening(p1, p2, p3);
			break;
		case BattleType.BattleType_PreviewLevel:
			StartHappening(p1, p2, p3);
			break;
		case BattleType.BattleType_SouShenMonsterRefiner:
		case BattleType.BattleType_SouShenNormal:
		case BattleType.BattleType_SouShenBoss:
			StartHappening(p1, p2, p3);
			break;
		case BattleType.BattleType_RiftReview:
			StartHappening(p1, p2, p3);
			break;
		case BattleType.BattleType_FengShen:
			StartHappening(p1, p2, p3);
			break;
		case BattleType.BattleType_EightDiagram:
			StartHappening(p1, p2, p3);
			break;
		case BattleType.BattleType_CloudGallery:
			StartHappening(p1, p2, p3);
			break;
		case BattleType.BattleType_Crossword:
			StartHappening(p1, p2, p3);
			break;
		case BattleType.BattleType_AbysslChallengeNewHard:
			StartHappening(p1, p2, p3);
			break;
		default:
			Debug.LogErrorFormat("BattleType:{0} do not treated in any way", p1.ToString());
			StartHappening(p1, p2, p3);
			break;
		}
	}

	public void StartUnRealSeaBattleHappening(ConfigDataUnrealSeaLevelInfo p1)
	{
		Happening happening = m_happening;
		happening.Clear();
		happening.m_battleType = BattleType.BattleType_UnrealSea;
		ConfigDataDialogueInfo p2 = null;
		if (p1 != null)
		{
			p2 = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(p1.DialogBeforeId);
		}
		if (p1 == null)
		{
			Debug.LogError("in WorldMapTask_happening, start battlesec Error !");
		}
		else
		{
			StartHappening(BattleType.BattleType_Level, p1.BattleSceneId, p2, p1.CutInVideoBefId);
		}
	}

	private void StartRiftBattleHappening(int p1)
	{
		Happening happening = m_happening;
		ConfigDataRiftSectionInfo confRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (confRiftSectionInfo == null)
		{
			Debug.LogError("in StartRiftBattleHappening,confRiftSectionInfo is null ");
			return;
		}
		int battleSceneId = 0;
		if (confRiftSectionInfo.RiftLevelInfo != null)
		{
			battleSceneId = confRiftSectionInfo.RiftLevelInfo.BattleSceneId;
		}
		happening.m_riftSectionInfo = confRiftSectionInfo;
		if (confRiftSectionInfo.RiftLevelInfo == null)
		{
			StartRiftAttackNetTask(confRiftSectionInfo, (RiftSectionStartNetTask riftSectionStartNetTask) =>
			{
				StartHappening(BattleType.BattleType_Rift, battleSceneId, ConfigDataLoader.Instance.GetConfigDataDialogueInfo(confRiftSectionInfo.DialogBeforeId2));
				happening.m_stepEndAction = () =>
				{
					Singleton<EventManager>.Instance._0024bOb(EventID.Rift_OnSectionTypeDialogEnd);
					if (riftSectionStartNetTask.Rewards != null && riftSectionStartNetTask.Rewards.Count > 0)
					{
						ShowRewardUITask.StartUITask(riftSectionStartNetTask.Rewards);
					}
				};
			});
		}
		else
		{
			StartHappening(BattleType.BattleType_Rift, battleSceneId, ConfigDataLoader.Instance.GetConfigDataDialogueInfo(confRiftSectionInfo.DialogBeforeId2));
		}
	}

	private void StartYiJianLuBattleHappening(int p1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(p1);
		if (configDataSwordCompetitionPointInfo == null)
		{
			Debug.LogErrorFormat("Start YiJianLuBattleHappening failed! levelId {0}", p1);
			return;
		}
		ConfigDataSwordCompetitionBattleInfo battleInfo = configDataSwordCompetitionPointInfo.BattleInfo;
		if (battleInfo == null)
		{
			Debug.LogErrorFormat("Start YiJianLuBattleHappening failed! level battleId {0}", configDataSwordCompetitionPointInfo.SwordCompetitionBattleId);
			return;
		}
		int battleSceneId = battleInfo.BattleSceneId;
		int loadInVideoId = configDataSwordCompetitionPointInfo.LoadInVideoId;
		ConfigDataDialogueInfo beforeBattleDialogInfo = configDataSwordCompetitionPointInfo.GetBeforeBattleDialogInfo();
		StartHappening(BattleType.BattleType_YiJianLu, battleSceneId, beforeBattleDialogInfo, loadInVideoId);
	}

	public void StartHappeningWithOncePerformance(BattleType p1, int p2, ConfigDataDialogueInfo p3, int p4 = 0)
	{
		SetOncePerformanceEnable(p1: true);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2);
		bool p5 = IsDialogOrScenePlayed(configDataBattleSceneInfo.PreBattleSceneId, BossPerformanceEnum.Before_Scene);
		bool p6 = IsDialogOrScenePlayed(configDataBattleSceneInfo.PostBattleSceneId, BossPerformanceEnum.After_Scene);
		if (IsDialogOrScenePlayed(p3?.ID ?? 0, BossPerformanceEnum.Before_Dialog))
		{
			p3 = null;
		}
		m_happening.InitlizeDialogAndBattle(p1, p2, p3, p4, p5, p6);
		NextHappeningStep();
	}

	public static bool IsDialogOrScenePlayed(int p1, BossPerformanceEnum p2)
	{
		if (p1 == 0)
		{
			return true;
		}
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return PlayerPrefs.GetInt($"BATTLEONCEPERRFORMANCE_{arg}_{p2}_{p1}", 0) == 1;
	}

	public static void SetDialogOrSceneIsPlayed(int p1, BossPerformanceEnum p2)
	{
		if (p1 != 0)
		{
			string arg = GameStaticVar.gamePlayer._0024qkD();
			PlayerPrefs.SetInt($"BATTLEONCEPERRFORMANCE_{arg}_{p2}_{p1}", 1);
			PlayerPrefs.Save();
		}
	}

	public static void SetOncePerformanceEnable(bool p1)
	{
		string arg = GameStaticVar.gamePlayer._0024qkD();
		PlayerPrefs.SetInt($"BATTLEONCEPRERFORMANCEENABLE_{arg}", p1 ? 1 : 0);
		PlayerPrefs.Save();
	}

	public static bool IsOncePerformanceEnable()
	{
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return PlayerPrefs.GetInt($"BATTLEONCEPRERFORMANCEENABLE_{arg}", 0) == 1;
	}

	public void CheckBattleEnd()
	{
		if (WorldMapTask.IsActive && WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_Maze && (m_happening.m_eventInfo == null || m_happening.m_eventInfo.m_eventConfInfo.FuncType != WayPointEventFuncType.WayPointEventFuncType_Dialog) && WorldMapUtil.IsMapGroupBattleAndBoxEventComplete(WorldMapUtil.GetCurMapInfo().ID))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_MazeTip1), () =>
			{
				ConfigDataWorldMapInfo curMapInfo = WorldMapUtil.GetCurMapInfo();
				int p = ((curMapInfo.ReturnWorldMapId == 0) ? 1 : curMapInfo.ReturnWorldMapId);
				WorldMapTask.Instance().ChangeWorldMap(p, WorldMapPipeType.MazeAndMapChange);
			}, null);
		}
	}

	public void StartRiftAttackNetTask(ConfigDataRiftSectionInfo p1, Action<RiftSectionStartNetTask> p2 = null)
	{
		RiftSectionStartNetTask riftSectionStartNetTask = new RiftSectionStartNetTask(p1.ID);
		riftSectionStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is RiftSectionStartNetTask { IsNetworkError: false } riftSectionStartNetTask2)
			{
				if (riftSectionStartNetTask2.Result == 0)
				{
					if (p2 != null)
					{
						p2(riftSectionStartNetTask2);
					}
				}
				else
				{
					WorldMapUtil.HandlePlayerMoveError(riftSectionStartNetTask2.Result);
				}
			}
		};
		riftSectionStartNetTask.Start();
	}

	public void StartWayPointEventStartNetTask(int p1, int p2, int p3, Action<WayPointEventStartNetTask> p4 = null)
	{
		WayPointEventStartNetTask wayPointEventStartNetTask = new WayPointEventStartNetTask(p1, p2, p3);
		wayPointEventStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is WayPointEventStartNetTask { IsNetworkError: false } wayPointEventStartNetTask2)
			{
				if (wayPointEventStartNetTask2.Result == 0)
				{
					if (p4 != null)
					{
						p4(wayPointEventStartNetTask2);
					}
				}
				else
				{
					WorldMapUtil.HandlePlayerMoveError(wayPointEventStartNetTask2.Result);
					Singleton<EventManager>.Instance._0024BOb(EventID.WorldMap_OnMoveToPreWayPoint, p2: true);
				}
			}
		};
		wayPointEventStartNetTask.Start();
	}

	public void ChangeWorldMap(int p1, WorldMapPipeType p2 = WorldMapPipeType.MapChange, Action<WorldMapPipeType> p3 = null)
	{
		ChangeWorldMapNetTask changeWorldMapNetTask = new ChangeWorldMapNetTask(p1);
		changeWorldMapNetTask.EventOnStop += (Task task) =>
		{
			if (task is ChangeWorldMapNetTask { IsNetworkError: false } changeWorldMapNetTask2)
			{
				if (changeWorldMapNetTask2.Result == 0)
				{
					if (p3 != null)
					{
						p3(p2);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(changeWorldMapNetTask2.Result);
				}
			}
		};
		changeWorldMapNetTask.Start();
	}

	private void ShowBattlePanel()
	{
		Happening happening = m_happening;
		switch (happening.m_battleType)
		{
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
		{
			WayPointEventInfo eventInfo = happening.m_eventInfo;
			AdventureEventUITask.StartUITask(eventInfo.m_wayPointInfo, eventInfo.m_eventConfInfo);
			break;
		}
		case BattleType.BattleType_Rift:
			if (UIManager.Instance.FindUITaskWithName(typeof(RiftMapUITask).Name) is RiftMapUITask riftMapUITask)
			{
				riftMapUITask.ShowDescView();
			}
			break;
		}
	}

	protected override void Init()
	{
		m_mapVarContent.Init();
		m_playerContext.GamePlayer._0024iPd(OnChapterStateChanged);
		foreach (KeyValuePair<int, ConfigDataUnLockWayPointNotification> item in ConfigDataLoader.Instance.GetAllConfigDataUnLockWayPointNotification())
		{
			foreach (UnLockWayPointIfno item2 in item.Value.UnLockInfo)
			{
				IPointNode pointNode = m_playerContext.GamePlayer._0024lXD(item2.WayPointId);
				if (pointNode != null)
				{
					pointNode._0024QoE(OnPointEventOpen, item2.EventId);
				}
				else
				{
					Debug.LogError("in RegEventOnWayPointChapterStateChange, item is error: " + item2.WayPointId);
				}
			}
		}
	}

	protected override void UnInit()
	{
		m_happening = null;
		m_mapVarContent.UnInit();
		m_mapVarContent = null;
		m_playerContext.GamePlayer._0024IPd(OnChapterStateChanged);
		foreach (UnLockWayPointIfno item in ConfigDataLoader.Instance.GetConfigDataUnLockWayPointNotification(1).UnLockInfo)
		{
			m_playerContext.GamePlayer._0024lXD(item.WayPointId)._0024roE(OnPointEventOpen, item.EventId);
		}
	}

	public void OnChapterStateChanged(List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>> p1)
	{
		m_mapVarContent.OnWayPointChapterStateChange(p1);
	}

	private void OnPointEventOpen(IPointEvent p1)
	{
		m_mapVarContent.PointEventOpen(p1);
	}
}
