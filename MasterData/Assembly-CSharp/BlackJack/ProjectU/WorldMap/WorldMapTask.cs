using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapTask(string _1) : WorldMapTaskBase(_1)
{
	private WorldMapUITask m_mapUITask;

	private static WorldMapTask m_instance;

	private LayerDesc[] m_layerDes = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "WorldMap_layer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/Maps/WorldMap_1.unity",
			m_isUILayer = false
		},
		new LayerDesc
		{
			m_layerName = "WorldMapStage",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/WorldMapScene/Prefabs/WorldMapRoot.prefab",
			m_isUILayer = false
		}
	};

	public static bool IsActive
	{
		get
		{
			if (m_instance == null)
			{
				return false;
			}
			return m_instance.State == TaskState.Running;
		}
	}

	public WorldMapUITask MapUITask => m_mapUITask;

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public static WorldMapTask StartTask(bool _1 = false)
	{
		if (m_instance == null)
		{
			m_instance = new WorldMapTask("WorldMapTask");
			m_instance.m_skipPlayBgm = _1;
			m_instance.Start();
		}
		else
		{
			m_instance.m_skipPlayBgm = _1;
			m_instance.Resume();
		}
		return m_instance;
	}

	public static void ResumeMapTask(bool _1 = false)
	{
		if (m_instance != null)
		{
			m_instance.m_skipPlayBgm = _1;
			m_instance.Resume();
		}
	}

	public static void StopTask()
	{
		if (m_instance != null)
		{
			m_instance.Stop();
			m_instance = null;
		}
	}

	public static void PauseTask()
	{
		if (m_instance != null)
		{
			m_instance.Pause();
		}
	}

	public static WorldMapTask Instance()
	{
		return m_instance;
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		RegisterEvent();
		Singleton<ProjectUGameStateMachine>.Instance._0024gOb(ProjectUGameStateMachine.E_GAMESTATE.E_WORLDMAP);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mapUITask != null && m_mapUITask.State != TaskState.Stopped)
		{
			m_mapUITask.Stop();
		}
		UnRegisterEvent();
		m_mapUITask = null;
		base.OnStop();
	}

	protected override void OnPause()
	{
		if (m_mapUITask != null)
		{
			m_mapUITask.Pause();
		}
		base.OnPause();
	}

	protected override void OnTick()
	{
		base.OnTick();
	}

	protected override bool IsNeedUpdateDataCache(MapSceneUpdatePipeLineCtxBase _1)
	{
		return true;
	}

	protected override bool IsNeedCollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase _1)
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase _1)
	{
		return new List<string>();
	}

	protected override void OnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		Debug.Log("~~~~~ WorldMapTask OnLoadAllResCompleted ~~~~~");
		LoadCompleteBae();
		if (m_worldStatemachine == null)
		{
			m_worldStatemachine = new WorldMapStateMachine();
			m_worldStatemachine.Initialize(this);
		}
		_ = (m_layerArray[0] as UnitySceneLayer).UnitySceneRootObjs;
		base.OnLoadAllResCompleted(_1);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		base.UpdateView(_1);
		if (m_pipeType == WorldMapPipeType.MazeAndMapChange || m_pipeType == WorldMapPipeType.StrangeAndMapChange)
		{
			RfcWorldMapMazeChange(m_pipeType);
		}
		else if (m_pipeType == WorldMapPipeType.MapChange || m_pipeType == WorldMapPipeType.WorldMapTime)
		{
			RfcWorldMapUITask();
		}
		m_worldStatemachine.UpdateToDefault();
		if (CommonUITask.Instance.IsFading())
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		}
		if (!m_skipPlayBgm)
		{
			PlayBgMusic();
		}
		m_pipeType = WorldMapPipeType.Running;
	}

	private void RfcWorldMapUITask()
	{
		if (m_mapUITask != null)
		{
			m_mapUITask.RfcWorldMapUITask();
		}
		if (m_pipeType == WorldMapPipeType.WorldMapTime)
		{
			WorldMapTimeUITask.StartTask(null, WorldMapTimeUIType.Tip);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	private void RfcWorldMapMazeChange(WorldMapPipeType _1)
	{
		WorldMapUITask.PipeLineStateMaskType pipeLineStateMaskType = ((_1 == WorldMapPipeType.MazeAndMapChange) ? WorldMapUITask.PipeLineStateMaskType.WorldMazeChange : WorldMapUITask.PipeLineStateMaskType.StrangeAndMapChange);
		if (m_mapUITask != null)
		{
			m_mapUITask.RfcWorldMapChange(pipeLineStateMaskType);
			if (_1 == WorldMapPipeType.StrangeAndMapChange && WorldMapUtil.IsCurMapWorldMap())
			{
				StartUnchartedUITask();
			}
		}
		if (_1 == WorldMapPipeType.MazeAndMapChange)
		{
			CommonUtility.FireWorldMapEnterEnd();
		}
	}

	private void RftByMapType()
	{
	}

	private void StartUnchartedUITask()
	{
		UnchartedUITask.StartTask(m_mapUITask.CurrentIntent, SecretsTopType.SecretsTopType_DailyLimit, () =>
		{
			m_mapUITask.Pause();
			UIManager.Instance.FindUITaskWithName(typeof(UnchartedUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		});
	}

	public WorldMapUITask StartWorldMapUITask()
	{
		m_mapUITask = UIManager.Instance.FindUITaskWithName(typeof(WorldMapUITask).Name) as WorldMapUITask;
		if (m_mapUITask == null)
		{
			m_mapUITask = WorldMapUITask.StartTask();
		}
		else
		{
			m_mapUITask.Resume();
		}
		return m_mapUITask;
	}

	public override void ShowUIState(WorldUIShowState _1, Action<UIProcess, bool> _1 = null, bool _1 = true, bool _1 = true)
	{
		if (m_mapUITask != null)
		{
			m_mapUITask.ShowUIState(_1, _1, _1, _1);
		}
	}

	protected override void CreateOrUpdateScenario()
	{
		base.CreateOrUpdateScenario();
		if (m_scenarioController != null)
		{
			m_scenarioController.gameObject.SetActiveSafely(_1: false);
		}
		int num = m_playerContext.GamePlayer._0024KDD();
		WorldMapWayPointBaseController wayPoint = GetWayPoint(num);
		if (!(wayPoint == null))
		{
			if (m_scenarioController == null)
			{
				m_scenarioController = WorldMapScenarioController.CreateScenario(wayPoint.transform.parent);
			}
			else
			{
				m_scenarioController.SetParentAndOffet(wayPoint.transform.parent, Vector3.zero);
			}
			m_scenarioController.gameObject.SetActiveSafely(_1: true);
		}
	}

	public override void LoadAndUpdateEventAndWayPoint(Action _1 = null)
	{
		base.LoadAndUpdateEventAndWayPoint(_1);
		if (m_mapUITask != null)
		{
			m_mapUITask.OnRandomEvtChange();
		}
	}

	protected override void UpdateAllEventActors()
	{
		base.UpdateAllEventActors();
		if (m_mapUITask != null)
		{
			m_mapUITask.OnRandomEvtChange();
			m_mapUITask.UpdateActiveEvent();
		}
	}

	protected override void RegisterEvent()
	{
		m_playerContext.GamePlayer._0024hOd(OnWayPointDailyRefreshEnd);
		Singleton<EventManager>.Instance._0024QNb<bool>(EventID.EnterScenario_Show, OnEnterScenarioShow);
		Singleton<EventManager>.Instance._0024qNb(EventID.EnterScenario_PeotryEnd, ChapterPeotryEnd);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.WprldMap_OnTreasureBoxOrEvent, CheckChapterCloudAniByEvent);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnEnterMapEnd, OnEnterMapEnd);
		Singleton<EventManager>.Instance._0024qNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		base.RegisterEvent();
	}

	protected override void UnRegisterEvent()
	{
		m_playerContext.GamePlayer._0024HOd(OnWayPointDailyRefreshEnd);
		Singleton<EventManager>.Instance._0024tNb<bool>(EventID.EnterScenario_Show, OnEnterScenarioShow);
		Singleton<EventManager>.Instance._0024SNb(EventID.EnterScenario_PeotryEnd, ChapterPeotryEnd);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.WprldMap_OnTreasureBoxOrEvent, CheckChapterCloudAniByEvent);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnEnterMapEnd, OnEnterMapEnd);
		Singleton<EventManager>.Instance._0024SNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		if (m_worldStatemachine != null)
		{
			m_worldStatemachine.UnRegiseterEvent();
		}
		base.UnRegisterEvent();
	}

	public void OnReconnectPlayerInfoInitEnd()
	{
		if (State != TaskState.Running)
		{
			return;
		}
		int num = 1;
		if (WorldMapUtil.GetCurMapInfo() != null)
		{
			num = WorldMapUtil.GetCurMapInfo().ID;
		}
		if (m_curMapInfo != null && m_curMapInfo.ID == num)
		{
			LoadAndUpdateEventAndWayPoint();
			return;
		}
		WorldMapType cType = ((m_curMapInfo == null) ? WorldMapType.WorldMapType_Normal : m_curMapInfo.Type);
		ChangeWorldMap(num, WorldMapPipeType.MazeAndMapChange, 0, () =>
		{
			if (cType == WorldMapType.WorldMapType_StrangeMaze)
			{
				UIUtility.StopUITask(typeof(WorldMapEventListUITask).Name);
				UIUtility.StopUITask(typeof(ActivityStoreExchangeUITask).Name);
				UIUtility.StopUITask(typeof(StoreItemBuyUITask).Name);
				UIUtility.StopUITask(typeof(SweepResultUITask).Name);
				UIUtility.StopUITask(typeof(XianJianChallengeUITask).Name);
			}
		});
	}

	protected void OnWayPointDailyRefreshEnd()
	{
		LoadAndUpdateEventAndWayPoint();
	}

	public override void EnterWorldAftLoading()
	{
		base.EnterWorldAftLoading();
		m_mapUITask.ShowUIState(WorldUIShowState.WorldMap);
		Singleton<FunctionAchTipManager>.Instance.ShowTip();
		RftByMapType();
	}

	private void OnEnterMapEnd()
	{
		if (State == TaskState.Running)
		{
			Singleton<TimerManager>.Instance.Start(0.6f, () =>
			{
				ShowCampUnLockWayPointCamAni();
			});
		}
	}

	public override void PlayBgMusic()
	{
		int num = m_playerContext.GamePlayer._0024LDD();
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(num);
		string text = m_curMapInfo.BackgroundMusic;
		if (configDataWayPointChapterInfo != null && m_curMapInfo.ID == configDataWayPointChapterInfo.WorldMapID && !string.IsNullOrEmpty(configDataWayPointChapterInfo.BackgroundMusic))
		{
			text = configDataWayPointChapterInfo.BackgroundMusic;
		}
		if (WorldMapUtil.IsWorldMapByType(m_curMapInfo.Type))
		{
			bool flag = m_playerContext.GamePlayer._0024dWD(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_SpiecalBGEvent1));
			bool flag2 = m_playerContext.GamePlayer._0024dWD(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_SpiecalBGEvent2));
			string text2 = ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_SpiecalEventBG);
			if (flag && !flag2 && !string.IsNullOrEmpty(text2))
			{
				text = text2;
			}
		}
		AudioPlayUtility.PlayBackGroundMusic(text);
	}

	private bool ShowCampUnLockWayPointCamAni()
	{
		if (CheckChapterCloudAni())
		{
			return true;
		}
		int campUnLockWayPointId = Singleton<HappeningManager>.Instance.MapVarContent.m_campUnLockWayPointId;
		WorldMapWayPointBaseController wayPoint = GetWayPoint(campUnLockWayPointId);
		if (campUnLockWayPointId != 0 && (bool)wayPoint)
		{
			SetCameraToScenario(campUnLockWayPointId, () =>
			{
				Singleton<TimerManager>.Instance.Start(2f, () =>
				{
					ResetCamera();
				});
			});
			Singleton<HappeningManager>.Instance.MapVarContent.m_campUnLockWayPointId = 0;
			return true;
		}
		return false;
	}

	public bool CheckChapterCloudAni(Action _1 = null)
	{
		bool result = false;
		if (Singleton<HappeningManager>.Instance.MapVarContent.GetAllWayPointChapterState().Count != 0)
		{
			UpdateAllEventActors();
			m_cloudGroupCtrl.ShowMazeCloudAni();
			result = true;
		}
		return result;
	}

	private void CheckChapterCloudAniByEvent(int _1)
	{
		CheckChapterCloudAni();
	}

	public void OnChapterPeotryShow(bool _1)
	{
		m_playerController.SetActiveSafely(_1);
		m_scenarioController.SetActiveSafely(_1);
		foreach (WorldMapEventActorController item in m_adventureEvt)
		{
			item.SetActiveSafely(_1);
		}
		foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
		{
			foreach (WorldMapWayPointBigController item2 in regionCtrl.WayBigPointLst)
			{
				if (_1)
				{
					item2.UpdateWayPointStatus();
				}
				else
				{
					item2.ShowWayPointName(_1: false);
				}
			}
		}
		if (!_1)
		{
			Singleton<TimerManager>.Instance.Start(0.1f, () =>
			{
				m_worldMapStageCtrl.SetCameraDepth(81);
			});
		}
		else
		{
			m_worldMapStageCtrl.ResumeCameraDepth();
		}
	}

	public void ChapterPeotryEnd()
	{
		m_worldMapStageCtrl.ResumeCameraDepth();
	}

	private void OnEnterScenarioShow(bool _1)
	{
		OnChapterPeotryShow(_1);
	}

	public void EnterScenarioEnd(int _1, Action _1)
	{
		OnChapterPeotryShow(_1: true);
		m_cloudGroupCtrl.ShowChapterCloud(_1, _1);
		PlayBgMusic();
	}

	public void ChangeToMirrorState()
	{
		if (m_worldStatemachine != null)
		{
			m_worldStatemachine.ChangeToMirrorState();
		}
	}

	public void ChangeToStrangeMaze()
	{
		ChangeWorldMap(StrangeMazeUtil.GetStrangeMazeMapId(), WorldMapPipeType.StrangeAndMapChange);
	}

	public void ChangeWorldMap(int _1, WorldMapPipeType _1 = WorldMapPipeType.MapChange, int _1 = 0, Action _1 = null)
	{
		m_worldStatemachine.ChangeMapChange(_1, _1, _1, _1);
	}

	public void HandleChangeWorldMap(WorldMapPipeType _1 = WorldMapPipeType.MapChange)
	{
		m_pipeType = _1;
		MonoSingleton<WorldMapCameraManager>.Instance.UnInitialize();
		StartUpdatePipeLine();
	}

	public void ChangeMapWithWayPoint(int _1, WorldMapPipeType _1 = WorldMapPipeType.MapChange)
	{
		int worldMapIdByWayPointId = WorldMapUtil.GetWorldMapIdByWayPointId(_1);
		if (worldMapIdByWayPointId != 0 && worldMapIdByWayPointId != m_curMapInfo.ID)
		{
			ChangeWorldMap(worldMapIdByWayPointId, WorldMapPipeType.MapChange, _1);
		}
	}

	public void WorldAndGhostChange()
	{
		int num = 1;
		if (m_curMapInfo.ID == num)
		{
			num = 2;
		}
		AudioPlayUtility.PlaySoundIndependently((num == 1) ? "UI_WorldMap_Infernal" : "UI_WorldMap_Human_world");
		ChangeWorldMap(num);
	}

	public void EnterWayPointByScenarid(int _1)
	{
		if (_1 != 0)
		{
			WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(_1, null);
			if (wayPointEventInfo.m_battleSceneId != 0 && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, wayPointEventInfo.m_battleSceneId))
			{
				return;
			}
		}
		int _2 = 0;
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (!m_playerContext.GamePlayer._0024JWD(configDataWayPointEventInfo.GetWayPointId(), _1, 0, out _2))
		{
			WorldMapUtil.HandlePlayerMoveError(_2, _1);
			return;
		}
		foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
		{
			foreach (WorldMapWayPointBaseController item in regionCtrl.WayPointLst)
			{
				int iD = item.WayPointConfig.ID;
				int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(iD);
				WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024cWD(iD);
				if (happeningEventIdOnWayPoint == _1 || wayPointInfo.m_completeEvents.Contains(_1))
				{
					WayPointInfo wayPointInfo2 = m_playerContext.GamePlayer._0024cWD(iD);
					OnWayPointClick(wayPointInfo2);
					break;
				}
			}
		}
	}
}
