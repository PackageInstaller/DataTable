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

public class WorldMapTask(string p1) : WorldMapTaskBase(p1)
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

	public static WorldMapTask StartTask(bool p1 = false)
	{
		if (m_instance == null)
		{
			m_instance = new WorldMapTask("WorldMapTask");
			m_instance.m_skipPlayBgm = p1;
			m_instance.Start();
		}
		else
		{
			m_instance.m_skipPlayBgm = p1;
			m_instance.Resume();
		}
		return m_instance;
	}

	public static void ResumeMapTask(bool p1 = false)
	{
		if (m_instance != null)
		{
			m_instance.m_skipPlayBgm = p1;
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

	protected override bool OnStart(object p1, Action<bool> p2)
	{
		RegisterEvent();
		Singleton<ProjectUGameStateMachine>.Instance._0024Npb(ProjectUGameStateMachine.E_GAMESTATE.E_WORLDMAP);
		return base.OnStart(p1, p2);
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

	protected override bool IsNeedUpdateDataCache(MapSceneUpdatePipeLineCtxBase p1)
	{
		return true;
	}

	protected override bool IsNeedCollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase p1)
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase p1)
	{
		return new List<string>();
	}

	protected override void OnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		Debug.Log("~~~~~ WorldMapTask OnLoadAllResCompleted ~~~~~");
		LoadCompleteBae();
		if (m_worldStatemachine == null)
		{
			m_worldStatemachine = new WorldMapStateMachine();
			m_worldStatemachine.Initialize(this);
		}
		_ = (m_layerArray[0] as UnitySceneLayer).UnitySceneRootObjs;
		base.OnLoadAllResCompleted(p1);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.UpdateView(p1);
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

	private void RfcWorldMapMazeChange(WorldMapPipeType p1)
	{
		WorldMapUITask.PipeLineStateMaskType p2 = ((p1 == WorldMapPipeType.MazeAndMapChange) ? WorldMapUITask.PipeLineStateMaskType.WorldMazeChange : WorldMapUITask.PipeLineStateMaskType.StrangeAndMapChange);
		if (m_mapUITask != null)
		{
			m_mapUITask.RfcWorldMapChange(p2);
			if (p1 == WorldMapPipeType.StrangeAndMapChange && WorldMapUtil.IsCurMapWorldMap())
			{
				StartUnchartedUITask();
			}
		}
		if (p1 == WorldMapPipeType.MazeAndMapChange)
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

	public override void ShowUIState(WorldUIShowState p1, Action<UIProcess, bool> p2 = null, bool p3 = true, bool p4 = true)
	{
		if (m_mapUITask != null)
		{
			m_mapUITask.ShowUIState(p1, p2, p3, p4);
		}
	}

	protected override void CreateOrUpdateScenario()
	{
		base.CreateOrUpdateScenario();
		if (m_scenarioController != null)
		{
			m_scenarioController.gameObject.SetActiveSafely(p2: false);
		}
		int p = m_playerContext.GamePlayer._0024MED();
		WorldMapWayPointBaseController wayPoint = GetWayPoint(p);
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
			m_scenarioController.gameObject.SetActiveSafely(p2: true);
		}
	}

	public override void LoadAndUpdateEventAndWayPoint(Action p1 = null)
	{
		base.LoadAndUpdateEventAndWayPoint(p1);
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
		m_playerContext.GamePlayer._0024jPd(OnWayPointDailyRefreshEnd);
		Singleton<EventManager>.Instance._0024Wob<bool>(EventID.EnterScenario_Show, OnEnterScenarioShow);
		Singleton<EventManager>.Instance._0024wob(EventID.EnterScenario_PeotryEnd, ChapterPeotryEnd);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.WprldMap_OnTreasureBoxOrEvent, CheckChapterCloudAniByEvent);
		Singleton<EventManager>.Instance._0024wob(EventID.WorldMap_OnEnterMapEnd, OnEnterMapEnd);
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		base.RegisterEvent();
	}

	protected override void UnRegisterEvent()
	{
		m_playerContext.GamePlayer._0024JPd(OnWayPointDailyRefreshEnd);
		Singleton<EventManager>.Instance._0024zob<bool>(EventID.EnterScenario_Show, OnEnterScenarioShow);
		Singleton<EventManager>.Instance._0024Yob(EventID.EnterScenario_PeotryEnd, ChapterPeotryEnd);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.WprldMap_OnTreasureBoxOrEvent, CheckChapterCloudAniByEvent);
		Singleton<EventManager>.Instance._0024Yob(EventID.WorldMap_OnEnterMapEnd, OnEnterMapEnd);
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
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
		int p = m_playerContext.GamePlayer._0024NED();
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p);
		string p2 = m_curMapInfo.BackgroundMusic;
		if (configDataWayPointChapterInfo != null && m_curMapInfo.ID == configDataWayPointChapterInfo.WorldMapID && !string.IsNullOrEmpty(configDataWayPointChapterInfo.BackgroundMusic))
		{
			p2 = configDataWayPointChapterInfo.BackgroundMusic;
		}
		if (WorldMapUtil.IsWorldMapByType(m_curMapInfo.Type))
		{
			bool flag = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SpiecalBGEvent1));
			bool flag2 = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SpiecalBGEvent2));
			string text = ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_SpiecalEventBG);
			if (flag && !flag2 && !string.IsNullOrEmpty(text))
			{
				p2 = text;
			}
		}
		AudioPlayUtility.PlayBackGroundMusic(p2);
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

	public bool CheckChapterCloudAni(Action p1 = null)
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

	private void CheckChapterCloudAniByEvent(int p1)
	{
		CheckChapterCloudAni();
	}

	public void OnChapterPeotryShow(bool p1)
	{
		m_playerController.SetActiveSafely(p1);
		m_scenarioController.SetActiveSafely(p1);
		foreach (WorldMapEventActorController item in m_adventureEvt)
		{
			item.SetActiveSafely(p1);
		}
		foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
		{
			foreach (WorldMapWayPointBigController item2 in regionCtrl.WayBigPointLst)
			{
				if (p1)
				{
					item2.UpdateWayPointStatus();
				}
				else
				{
					item2.ShowWayPointName(p1: false);
				}
			}
		}
		if (!p1)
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

	private void OnEnterScenarioShow(bool p1)
	{
		OnChapterPeotryShow(p1);
	}

	public void EnterScenarioEnd(int p1, Action p2)
	{
		OnChapterPeotryShow(p1: true);
		m_cloudGroupCtrl.ShowChapterCloud(p1, p2);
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

	public void ChangeWorldMap(int p1, WorldMapPipeType p2 = WorldMapPipeType.MapChange, int p3 = 0, Action p4 = null)
	{
		m_worldStatemachine.ChangeMapChange(p1, p2, p3, p4);
	}

	public void HandleChangeWorldMap(WorldMapPipeType p1 = WorldMapPipeType.MapChange)
	{
		m_pipeType = p1;
		MonoSingleton<WorldMapCameraManager>.Instance.UnInitialize();
		StartUpdatePipeLine();
	}

	public void ChangeMapWithWayPoint(int p1, WorldMapPipeType p2 = WorldMapPipeType.MapChange)
	{
		int worldMapIdByWayPointId = WorldMapUtil.GetWorldMapIdByWayPointId(p1);
		if (worldMapIdByWayPointId != 0 && worldMapIdByWayPointId != m_curMapInfo.ID)
		{
			ChangeWorldMap(worldMapIdByWayPointId, WorldMapPipeType.MapChange, p1);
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

	public void EnterWayPointByScenarid(int p1)
	{
		if (p1 != 0)
		{
			WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(p1, null);
			if (wayPointEventInfo.m_battleSceneId != 0 && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, wayPointEventInfo.m_battleSceneId))
			{
				return;
			}
		}
		int p2 = 0;
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (!m_playerContext.GamePlayer._0024LXD(configDataWayPointEventInfo.GetWayPointId(), p1, 0, out p2))
		{
			WorldMapUtil.HandlePlayerMoveError(p2, p1);
			return;
		}
		foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
		{
			foreach (WorldMapWayPointBaseController item in regionCtrl.WayPointLst)
			{
				int iD = item.WayPointConfig.ID;
				int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(iD);
				WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024eXD(iD);
				if (happeningEventIdOnWayPoint == p1 || wayPointInfo.m_completeEvents.Contains(p1))
				{
					WayPointInfo p3 = m_playerContext.GamePlayer._0024eXD(iD);
					OnWayPointClick(p3);
					break;
				}
			}
		}
	}
}
