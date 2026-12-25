using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

internal class BaoQingTianMapTask(string p1) : WorldMapTaskBase(p1)
{
	private BaoQTMapUITask m_mapUITask;

	private static BaoQingTianMapTask m_instance;

	private LayerDesc[] m_layerDes = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BaoQungTian_layer",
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

	public BaoQTMapUITask MapUITask => m_mapUITask;

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public static BaoQingTianMapTask StartTask(bool p1 = false)
	{
		if (m_instance == null)
		{
			m_instance = new BaoQingTianMapTask("BaoQingTianMap");
			m_instance.Start();
		}
		else
		{
			m_instance.Resume();
		}
		return m_instance;
	}

	public static void StopTask()
	{
		if (m_instance != null)
		{
			m_instance.Stop();
			m_instance = null;
		}
	}

	public BaoQTMapUITask StartBaoQTMapUITask()
	{
		m_mapUITask = UIManager.Instance.FindUITaskWithName(typeof(BaoQTMapUITask).Name) as BaoQTMapUITask;
		if (m_mapUITask == null)
		{
			m_mapUITask = BaoQTMapUITask.StartUITask();
		}
		else
		{
			m_mapUITask.Resume();
		}
		return m_mapUITask;
	}

	protected override bool OnStart(object p1, Action<bool> p2)
	{
		RegisterEvent();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.XianJianMap);
		}
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mapUITask != null)
		{
			m_mapUITask.Stop();
		}
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.XianJianMap);
		}
		m_mapUITask = null;
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		if (m_mapUITask != null)
		{
			m_mapUITask.Pause();
		}
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.XianJianMap);
		}
		base.OnPause();
	}

	protected override bool OnResume(object p1 = null, Action<bool> p2 = null)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.XianJianMap);
		}
		return base.OnResume(p1, p2);
	}

	protected override void OnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		LoadCompleteBae();
		if (m_worldStatemachine == null)
		{
			m_worldStatemachine = new WorldMapStateMachine();
			m_worldStatemachine.Initialize(this);
		}
		base.OnLoadAllResCompleted(p1);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.UpdateView(p1);
		m_worldStatemachine.UpdateToDefault();
		PlayBgMusic();
		m_pipeType = WorldMapPipeType.Running;
	}

	public override void EnterWorldAftLoading()
	{
		base.EnterWorldAftLoading();
		m_mapUITask.ShowUIState(WorldUIShowState.WorldMap);
		CheckChapterCloudAni();
		EnterFirstEvent();
	}

	private void EnterFirstEvent()
	{
		int p = 5201100;
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p);
		bool flag = m_playerContext.GamePlayer._0024fXD(p);
		Debug.LogWarning(" firstWatEventId is " + p + "  isComplete is " + flag);
		if (!flag)
		{
			int wayPointId = configDataWayPointEventInfo.GetWayPointId();
			WayPointInfo p2 = m_playerContext.GamePlayer._0024eXD(wayPointId);
			Singleton<HappeningManager>.Instance.StartWaypointEvent(p, p2, null);
		}
	}

	protected override void CreatePlayerActor()
	{
		int p = m_playerContext.GamePlayer._0024YjD();
		m_playerController = BaoQingTianPlayerController.CreateMapPlayerController(p, m_mapSceneRoot.transform, this);
	}

	protected override void CreateOrUpdateScenario()
	{
		base.CreateOrUpdateScenario();
		if (m_scenarioController != null)
		{
			m_scenarioController.gameObject.SetActiveSafely(p2: false);
		}
		int num = m_playerContext.GamePlayer._0024nED(m_curMapInfo.ID);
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
			m_scenarioController.SetWayPointId(num);
			m_scenarioController.SetActiveSafely(p2: true);
		}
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

	protected override void UpdateAllEventActors()
	{
		base.UpdateAllEventActors();
		if (m_mapUITask != null)
		{
			m_mapUITask.UpdateEvents();
		}
	}

	public override void PlayBgMusic()
	{
		int p = m_playerContext.GamePlayer._0024oED(m_curMapInfo.ID);
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p);
		string backgroundMusic = m_curMapInfo.BackgroundMusic;
		if (configDataWayPointChapterInfo != null && m_curMapInfo.ID == configDataWayPointChapterInfo.WorldMapID && !string.IsNullOrEmpty(configDataWayPointChapterInfo.BackgroundMusic))
		{
			backgroundMusic = configDataWayPointChapterInfo.BackgroundMusic;
		}
		AudioPlayUtility.PlayBackGroundMusic(backgroundMusic);
	}

	protected override void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.WprldMap_OnTreasureBoxOrEvent, CheckChapterCloudAniByEvent);
		base.RegisterEvent();
	}

	protected override void UnRegisterEvent()
	{
		if (m_worldStatemachine != null)
		{
			m_worldStatemachine.UnRegiseterEvent();
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.WprldMap_OnTreasureBoxOrEvent, CheckChapterCloudAniByEvent);
		base.UnRegisterEvent();
	}

	public void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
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
			StopTask();
			UIUtility.StopUITask(typeof(WorldMapEventListUITask).Name);
			UIUtility.StopUITask(typeof(SweepResultUITask).Name);
			CommonUITask.Instance.EnterCamp();
		}
	}

	private void CheckChapterCloudAniByEvent(int p1)
	{
		CheckChapterCloudAni();
	}

	public static BaoQingTianMapTask Instance()
	{
		return m_instance;
	}
}
