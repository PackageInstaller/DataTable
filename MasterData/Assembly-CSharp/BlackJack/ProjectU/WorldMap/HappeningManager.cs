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

	public void StartWaypointEvent(int _1, WayPointInfo _1, WayPointInfo _1, bool _1 = false, Action _1 = null)
	{
		if (_1 <= 0)
		{
			Debug.LogError("event is 0, error !");
			return;
		}
		WayPointEventInfo info = new WayPointEventInfo(_1, _1);
		m_happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, info, _1, _1, info.m_battleSceneId);
		if (_1)
		{
			int _2 = 0;
			if (!m_playerContext.GamePlayer._0024JWD(_1.m_id, _1, 0, out _2))
			{
				WorldMapUtil.HandlePlayerMoveError(_2, _1);
				_1?.Invoke();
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
			WorldMapEnterSmallScenarioUITask.StartUITask(_1, () =>
			{
				StartHappening(BattleType.BattleType_WayPointEvent, info.m_battleSceneId, info.m_dialogInfoBefore);
			});
			return;
		case WayPointEventFuncType.WayPointEventFuncType_Dialog:
		case WayPointEventFuncType.WayPointEventFuncType_TreasureBox:
			StartHappening(BattleType.BattleType_WayPointEvent, info.m_battleSceneId, info.m_dialogInfoBefore);
			return;
		case WayPointEventFuncType.WayPointEventFuncType_Transfer:
			MapTransferChange(_1, _1);
			return;
		}
		if (_1.Config.WayPointType == WayPointType.WayPointType_Mirror)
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

	private void MapTransferChange(int _1, WayPointInfo _1)
	{
		int funcTypeParam = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1).FuncTypeParam;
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

	public void StartHappening(BattleType _1, int _1, ConfigDataDialogueInfo _1, int _1 = 0, bool _1 = false, bool _1 = false)
	{
		SetOncePerformanceEnable(_1: false);
		m_happening.InitlizeDialogAndBattle(_1, _1, _1, _1, _1, _1);
		NextHappeningStep();
	}

	public void RecordBattleEndStep(BattleType _1, Dictionary<string, object> _1, bool _1)
	{
		m_happening.RecordBattleEndStep(_1, _1, _1);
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

	public void StartBattleHappening(BattleType _1, int _1, ConfigDataDialogueInfo _1 = null)
	{
		Happening happening = m_happening;
		happening.Clear();
		happening.m_battleType = _1;
		happening.m_levelId = _1;
		switch (_1)
		{
		case BattleType.BattleType_Rift:
			RiftUtils.SetRiftBattleSectionId(_1);
			StartRiftBattleHappening(_1);
			break;
		case BattleType.BattleType_Level:
		{
			ConfigDataBattleLevelInfo configDataBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataBattleLevelInfo(_1);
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
			if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1) == null)
			{
				Debug.LogError("in WorldMapTask_happening, start Halloween Error !");
			}
			else
			{
				StartHappening(_1, _1, null);
			}
			break;
		case BattleType.BattleType_MoziScenario:
		{
			ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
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
			StartYiJianLuBattleHappening(_1);
			break;
		case BattleType.BattleType_YunShan:
		{
			ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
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
			StartHappening(_1, _1, _1);
			break;
		case BattleType.BattleType_PreviewLevel:
			StartHappening(_1, _1, _1);
			break;
		case BattleType.BattleType_SouShenMonsterRefiner:
		case BattleType.BattleType_SouShenNormal:
		case BattleType.BattleType_SouShenBoss:
			StartHappening(_1, _1, _1);
			break;
		case BattleType.BattleType_RiftReview:
			StartHappening(_1, _1, _1);
			break;
		case BattleType.BattleType_FengShen:
			StartHappening(_1, _1, _1);
			break;
		case BattleType.BattleType_EightDiagram:
			StartHappening(_1, _1, _1);
			break;
		case BattleType.BattleType_CloudGallery:
			StartHappening(_1, _1, _1);
			break;
		case BattleType.BattleType_Crossword:
			StartHappening(_1, _1, _1);
			break;
		case BattleType.BattleType_AbysslChallengeNewHard:
			StartHappening(_1, _1, _1);
			break;
		default:
			Debug.LogErrorFormat("BattleType:{0} do not treated in any way", _1.ToString());
			StartHappening(_1, _1, _1);
			break;
		}
	}

	public void StartUnRealSeaBattleHappening(ConfigDataUnrealSeaLevelInfo _1)
	{
		Happening happening = m_happening;
		happening.Clear();
		happening.m_battleType = BattleType.BattleType_UnrealSea;
		ConfigDataDialogueInfo configDataDialogueInfo = null;
		if (_1 != null)
		{
			configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1.DialogBeforeId);
		}
		if (_1 == null)
		{
			Debug.LogError("in WorldMapTask_happening, start battlesec Error !");
		}
		else
		{
			StartHappening(BattleType.BattleType_Level, _1.BattleSceneId, configDataDialogueInfo, _1.CutInVideoBefId);
		}
	}

	private void StartRiftBattleHappening(int _1)
	{
		Happening happening = m_happening;
		ConfigDataRiftSectionInfo confRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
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
					Singleton<EventManager>.Instance._0024vNb(EventID.Rift_OnSectionTypeDialogEnd);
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

	private void StartYiJianLuBattleHappening(int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo == null)
		{
			Debug.LogErrorFormat("Start YiJianLuBattleHappening failed! levelId {0}", _1);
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

	public void StartHappeningWithOncePerformance(BattleType _1, int _1, ConfigDataDialogueInfo _1, int _1 = 0)
	{
		SetOncePerformanceEnable(_1: true);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		bool flag = IsDialogOrScenePlayed(configDataBattleSceneInfo.PreBattleSceneId, BossPerformanceEnum.Before_Scene);
		bool flag2 = IsDialogOrScenePlayed(configDataBattleSceneInfo.PostBattleSceneId, BossPerformanceEnum.After_Scene);
		if (IsDialogOrScenePlayed(_1?.ID ?? 0, BossPerformanceEnum.Before_Dialog))
		{
			_1 = null;
		}
		m_happening.InitlizeDialogAndBattle(_1, _1, _1, _1, flag, flag2);
		NextHappeningStep();
	}

	public static bool IsDialogOrScenePlayed(int _1, BossPerformanceEnum _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		string arg = GameStaticVar.gamePlayer._0024ojD();
		return PlayerPrefs.GetInt($"BATTLEONCEPERRFORMANCE_{arg}_{_1}_{_1}", 0) == 1;
	}

	public static void SetDialogOrSceneIsPlayed(int _1, BossPerformanceEnum _1)
	{
		if (_1 != 0)
		{
			string arg = GameStaticVar.gamePlayer._0024ojD();
			PlayerPrefs.SetInt($"BATTLEONCEPERRFORMANCE_{arg}_{_1}_{_1}", 1);
			PlayerPrefs.Save();
		}
	}

	public static void SetOncePerformanceEnable(bool _1)
	{
		string arg = GameStaticVar.gamePlayer._0024ojD();
		PlayerPrefs.SetInt($"BATTLEONCEPRERFORMANCEENABLE_{arg}", _1 ? 1 : 0);
		PlayerPrefs.Save();
	}

	public static bool IsOncePerformanceEnable()
	{
		string arg = GameStaticVar.gamePlayer._0024ojD();
		return PlayerPrefs.GetInt($"BATTLEONCEPRERFORMANCEENABLE_{arg}", 0) == 1;
	}

	public void CheckBattleEnd()
	{
		if (WorldMapTask.IsActive && WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_Maze && (m_happening.m_eventInfo == null || m_happening.m_eventInfo.m_eventConfInfo.FuncType != WayPointEventFuncType.WayPointEventFuncType_Dialog) && WorldMapUtil.IsMapGroupBattleAndBoxEventComplete(WorldMapUtil.GetCurMapInfo().ID))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MazeTip1), () =>
			{
				ConfigDataWorldMapInfo curMapInfo = WorldMapUtil.GetCurMapInfo();
				int num = ((curMapInfo.ReturnWorldMapId == 0) ? 1 : curMapInfo.ReturnWorldMapId);
				WorldMapTask.Instance().ChangeWorldMap(num, WorldMapPipeType.MazeAndMapChange);
			}, null);
		}
	}

	public void StartRiftAttackNetTask(ConfigDataRiftSectionInfo _1, Action<RiftSectionStartNetTask> _1 = null)
	{
		RiftSectionStartNetTask riftSectionStartNetTask = new RiftSectionStartNetTask(_1.ID);
		riftSectionStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is RiftSectionStartNetTask { IsNetworkError: false } riftSectionStartNetTask2)
			{
				if (riftSectionStartNetTask2.Result == 0)
				{
					if (_1 != null)
					{
						_1(riftSectionStartNetTask2);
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

	public void StartWayPointEventStartNetTask(int _1, int _1, int _1, Action<WayPointEventStartNetTask> _1 = null)
	{
		WayPointEventStartNetTask wayPointEventStartNetTask = new WayPointEventStartNetTask(_1, _1, _1);
		wayPointEventStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is WayPointEventStartNetTask { IsNetworkError: false } wayPointEventStartNetTask2)
			{
				if (wayPointEventStartNetTask2.Result == 0)
				{
					if (_1 != null)
					{
						_1(wayPointEventStartNetTask2);
					}
				}
				else
				{
					WorldMapUtil.HandlePlayerMoveError(wayPointEventStartNetTask2.Result);
					Singleton<EventManager>.Instance._0024VNb(EventID.WorldMap_OnMoveToPreWayPoint, _1: true);
				}
			}
		};
		wayPointEventStartNetTask.Start();
	}

	public void ChangeWorldMap(int _1, WorldMapPipeType _1 = WorldMapPipeType.MapChange, Action<WorldMapPipeType> _1 = null)
	{
		ChangeWorldMapNetTask changeWorldMapNetTask = new ChangeWorldMapNetTask(_1);
		changeWorldMapNetTask.EventOnStop += (Task task) =>
		{
			if (task is ChangeWorldMapNetTask { IsNetworkError: false } changeWorldMapNetTask2)
			{
				if (changeWorldMapNetTask2.Result == 0)
				{
					if (_1 != null)
					{
						_1(_1);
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
		m_playerContext.GamePlayer._0024gOd(OnChapterStateChanged);
		foreach (KeyValuePair<int, ConfigDataUnLockWayPointNotification> item in ConfigDataLoader.Instance.GetAllConfigDataUnLockWayPointNotification())
		{
			foreach (UnLockWayPointIfno item2 in item.Value.UnLockInfo)
			{
				IPointNode pointNode = m_playerContext.GamePlayer._0024jWD(item2.WayPointId);
				if (pointNode != null)
				{
					pointNode._0024zME(OnPointEventOpen, item2.EventId);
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
		m_playerContext.GamePlayer._0024GOd(OnChapterStateChanged);
		foreach (UnLockWayPointIfno item in ConfigDataLoader.Instance.GetConfigDataUnLockWayPointNotification(1).UnLockInfo)
		{
			m_playerContext.GamePlayer._0024jWD(item.WayPointId)._0024ZME(OnPointEventOpen, item.EventId);
		}
	}

	public void OnChapterStateChanged(List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>> _1)
	{
		m_mapVarContent.OnWayPointChapterStateChange(_1);
	}

	private void OnPointEventOpen(IPointEvent _1)
	{
		m_mapVarContent.PointEventOpen(_1);
	}
}
