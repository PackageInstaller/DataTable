using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapTaskBase(string _1) : MapSceneTaskBase(_1)
{
	protected WorldPathfinder m_pathfinder;

	protected List<int> m_movePath = new List<int>();

	protected ConfigDataWorldMapInfo m_curMapInfo;

	protected GameObject m_mapSceneRoot;

	protected GameObject m_sceneObj;

	protected GameObject m_cinemachineObj;

	protected GameObject m_cloudObj;

	protected Camera m_sceneCamera;

	protected BattleSceneOverlay m_sceneOverlay;

	protected WorldMapPlayerController m_playerController;

	protected List<WorldMapRegionController> m_regionCtrls = new List<WorldMapRegionController>();

	protected WorldMapScenarioController m_scenarioController;

	protected WorldMapStageController m_worldMapStageCtrl;

	protected List<WorldMapRegionDes> m_regionDeses = new List<WorldMapRegionDes>();

	protected WorldMapCloudGroupController m_cloudGroupCtrl;

	protected List<WorldMapEventActorController> m_adventureEvt = new List<WorldMapEventActorController>();

	protected SceneLayerBase m_worldStageLayer;

	protected WorldMapPipeType m_pipeType;

	protected LoaderBase m_pCommonLoader = new LoaderBase(123);

	protected bool m_isShowGridPosText;

	protected bool m_skipPlayBgm;

	protected WorldMapStateMachine m_worldStatemachine;

	public const string CinemachineCamera = "WorldMapCinemachineCamera";

	public const string CloudMap = "CloudMap";

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public ConfigDataWorldMapInfo CurMapInfo => m_curMapInfo;

	public GameObject SceneRoot => m_mapSceneRoot;

	public WorldMapPlayerController PlayerController => m_playerController;

	public WorldMapStageController MapStageController => m_worldMapStageCtrl;

	public WorldMapStateMachine StageStateMachine => m_worldStatemachine;

	public void ActiveScene(bool _1)
	{
		SceneRoot.SetActiveSafely(_1);
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (_1 && unitySceneLayer != null)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
		}
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		m_pathfinder = new WorldPathfinder();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		m_isShowGridPosText = false;
		Singleton<HappeningManager>.Instance.MapVarContent.ClearChapterState();
		if (m_pathfinder != null)
		{
			m_pathfinder.Dispose();
			m_pathfinder = null;
		}
		m_pCommonLoader.Clear();
		m_worldStatemachine = null;
		if (m_worldMapStageCtrl != null)
		{
			m_worldMapStageCtrl.UnInitialize();
		}
		MonoSingleton<WorldMapCameraManager>.Instance.UnInitialize();
		Singleton<LoaderManager>.Instance.Clear();
		MonoSingleton<CharacterResourceManager>.Instance.RemoveAllCharacter();
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<HappeningManager>.Instance.MapVarContent.ClearChapterState();
		MonoSingleton<WorldMapCameraManager>.Instance.UnInitialize();
		base.OnPause();
	}

	protected override bool OnResume(object _1 = null, Action<bool> _1 = null)
	{
		StartUpdatePipeLine();
		return base.OnResume(_1, _1);
	}

	protected override void OnTick()
	{
		if (m_worldStatemachine != null)
		{
			m_worldStatemachine.Update();
		}
		if (m_sceneCamera != null && m_sceneCamera.enabled)
		{
			foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
			{
				regionCtrl.Tick();
			}
			if ((bool)m_worldMapStageCtrl)
			{
				m_worldMapStageCtrl.Tick();
			}
		}
		base.OnTick();
	}

	protected override bool IsNeedUpdateDataCache(MapSceneUpdatePipeLineCtxBase _1)
	{
		return true;
	}

	protected override void UpdateDataCache(MapSceneUpdatePipeLineCtxBase _1)
	{
		int num = m_playerContext.GamePlayer._0024kDD();
		m_curMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		base.UpdateDataCache(_1);
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase _1)
	{
		PreloadSceneResource();
		base.StartLoadStaticRes(_1);
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (unitySceneLayer == null)
		{
			return;
		}
		if (m_mapSceneRoot == null)
		{
			m_mapSceneRoot = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject) => gameObject.name == "Root");
		}
		base.OnLoadStaticResCompleted(_1);
	}

	protected override bool IsNeedCollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase _1)
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase _1)
	{
		return new List<string>();
	}

	protected void PreloadSceneResource()
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(m_curMapInfo.ID);
		if (configDataWorldMapInfo == null)
		{
			Debug.LogError("找不到当前世界地图ID: " + m_curMapInfo.ID);
			return;
		}
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(m_playerContext.GamePlayer._0024bWD());
		if (configDataWayPointInfo == null)
		{
			Debug.LogError("找不到角色所在路点ID: " + m_playerContext.GamePlayer._0024bWD());
			return;
		}
		CollectPlayerRes();
		CollectCommonRes();
		m_pCommonLoader.AddResourcePath(configDataWorldMapInfo.WorldMap);
		CollectEffRes(10000025);
		CollectEffRes(800009001);
		m_pCommonLoader.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/CityNameBoard.prefab");
		CollectAddEventRes();
		CollectStageRes(configDataWayPointInfo.StageId);
		Singleton<LoaderManager>.Instance.AddLoader(m_pCommonLoader);
		Debug.Log("~~~~ WorldMapTaskBase startLoad ~~~~");
		m_pipeCtxDefault.m_loadingDynamicResCorutineCount = 1;
		Singleton<LoaderManager>.Instance.StartLoad(() =>
		{
			Debug.Log("~~~~ WorldMapTaskBase load end  ~~~~");
			m_pipeCtxDefault.m_loadingDynamicResCorutineCount = 0;
			if (IsLoadAllResCompleted(m_pipeCtxDefault))
			{
				OnLoadAllResCompleted(m_pipeCtxDefault);
			}
		});
	}

	protected virtual void CollectCommonRes()
	{
		m_pCommonLoader.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/MainGameIcon.prefab");
		m_pCommonLoader.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/WorldMap_Player.prefab");
		m_pCommonLoader.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/WorldMapScene/Prefabs/WorldMapChartacterShadow.prefab");
		m_pCommonLoader.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/SmallCity.prefab");
		m_pCommonLoader.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/EmptyCity.prefab");
		m_pCommonLoader.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/WorldMapScene/Prefabs/WorldMapHeroEvent.prefab");
		m_pCommonLoader.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/WorldMapScene/Prefabs/Worldmap_Treasure_01_Stc.prefab");
	}

	protected void CollectPlayerRes()
	{
		string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(m_playerContext.GamePlayer._0024WiD());
		m_pCommonLoader.AddResourcePath(playerSmallHeadIconImageName);
	}

	protected void CollectEffRes(int _1)
	{
		if (_1 > 0)
		{
			ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
			if (configDataCharacterEffectInfo != null)
			{
				m_pCommonLoader.AddResourcePath(configDataCharacterEffectInfo.ResPath);
			}
		}
	}

	protected void CollectAddEventRes()
	{
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in m_curMapInfo.ChapterId2Info)
		{
			foreach (ConfigDataWayPointInfo wayPoint in item.Value.WayPoints)
			{
				int iD = wayPoint.ID;
				IPointNode pointNode = m_playerContext.GamePlayer._0024jWD(iD);
				if (pointNode == null || pointNode._0024rME() < WayPointState.Display)
				{
					continue;
				}
				foreach (IPointEvent item2 in pointNode._0024wME())
				{
					if (item2._0024jME(out var _))
					{
						ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(item2._0024mME().ID);
						CollectEvent(configDataWayPointEventInfo);
					}
				}
			}
		}
	}

	protected void CollectEvent(ConfigDataWayPointEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(_1.MapIcon))
		{
			m_pCommonLoader.AddResourcePath(_1.MapIcon);
		}
		if (!string.IsNullOrEmpty(_1.TipIcon))
		{
			m_pCommonLoader.AddResourcePath(_1.TipIcon);
		}
		if (_1.CharId > 0)
		{
			int charId = _1.CharId;
			int num = 0;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
			if (configDataCharacterInfo != null)
			{
				num = configDataCharacterInfo.CharacterShowId;
			}
			Singleton<LoaderManager>.Instance.AddLoader(new LoaderCharacterBase(charId, 0, num));
		}
		else
		{
			m_pCommonLoader.AddResourcePath(_1.Model);
		}
		CollectWayPointShowRes(_1.DisplayShowStateId);
		CollectWayPointShowRes(_1.UnLockShowStateId);
		CollectWayPointShowRes(_1.CompleteShowStateId);
	}

	protected void CollectWayPointShowRes(int _1)
	{
		if (_1 != 0)
		{
			ConfigDataWayPointSpecialShow configDataWayPointSpecialShow = ConfigDataLoader.Instance.GetConfigDataWayPointSpecialShow(_1);
			if (configDataWayPointSpecialShow != null && configDataWayPointSpecialShow.CityEffectId != 0)
			{
				ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(configDataWayPointSpecialShow.CityEffectId);
				m_pCommonLoader.AddResourcePath(configDataCharacterEffectInfo.ResPath);
			}
		}
	}

	protected void CollectStageRes(int _1)
	{
		ConfigDataWorldMapStageInfo configDataWorldMapStageInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapStageInfo(_1);
		if (configDataWorldMapStageInfo != null && !string.IsNullOrEmpty(configDataWorldMapStageInfo.GroundRes))
		{
			m_pCommonLoader.AddResourcePath(configDataWorldMapStageInfo.GroundRes);
		}
		List<int> _2 = new List<int>();
		List<int> _3 = new List<int>();
		bool _4 = false;
		WorldMapUtil.GetCharacterLst(ref _2, ref _3, ref _4);
		foreach (int item in _2)
		{
			if (item == 0)
			{
				continue;
			}
			int num = 0;
			int num2 = 0;
			IStaticActor staticActor = m_playerContext.GamePlayer._0024qmD(item);
			if (staticActor != null)
			{
				num = staticActor._0024RiC();
				num2 = staticActor._0024NIC();
			}
			else
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
				if (configDataCharacterInfo != null)
				{
					num2 = configDataCharacterInfo.CharacterShowId;
				}
			}
			Singleton<LoaderManager>.Instance.AddLoader(new LoaderCharacterBase(item, num, num2));
		}
	}

	protected void LoadCompleteBae()
	{
		if (m_pipeType == WorldMapPipeType.HeroChange)
		{
			ClearWolrdPlayer();
			CreatePlayerActor();
		}
		else
		{
			ClearWoldMapSceneObj();
			CreateSceneObj();
			if (m_sceneObj == null)
			{
				Debug.LogError("in worldMapSceneTask,OnLoadAllResCompleted, createScene error !");
				return;
			}
			InitSceneObj();
			InitlizeRegionList();
			InitCameraManager();
			CreatePlayerActor();
		}
		CreateOrUpdateScenario();
		InitCloudCtrl();
		UpdateAllEventActors();
		CreateWorldStage();
		MonoSingleton<WorldMapCameraManager>.Instance.SetCameraLookAtPos(m_playerController.transform.position, null, _1: true);
		MonoSingleton<WorldMapCameraManager>.Instance.SetFollowActor(null);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		base.UpdateView(_1);
		if (m_mainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PushLayer(m_mainLayer);
		}
		SceneRoot.SetActiveSafely(_1: true);
		UnityEngine.SceneManagement.SceneManager.SetActiveScene((m_mainLayer as UnitySceneLayer).Scene);
		if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
	}

	protected override void PostUpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		ResourceManager.Instance.UnloadUnusedAssets();
		base.PostUpdateView(_1);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	public void EnableUIInput(bool _1)
	{
		if (!_1)
		{
			LockUITask.ShowLockUI(LockUIType.GameLock);
		}
		else
		{
			LockUITask.HideLockUI();
		}
	}

	protected void CreateSceneObj()
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(m_curMapInfo.ID);
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataWorldMapInfo.WorldMap);
		if ((bool)resource)
		{
			m_sceneObj = GameObjectInstanteUtil.Instantiate(resource);
			m_sceneObj.name = m_sceneObj.name.Replace("(Clone)", "");
			m_sceneObj.transform.SetParent(m_mapSceneRoot.transform, worldPositionStays: false);
			m_sceneObj.SetActiveSafely(_1: true);
			m_sceneObj.transform.localPosition = Vector3.zero;
			m_sceneObj.transform.localScale = Vector3.one;
		}
	}

	protected void InitSceneObj()
	{
		m_sceneCamera = m_mapSceneRoot.GetComponentInChildren<Camera>(includeInactive: true);
		if (m_sceneCamera != null)
		{
			m_sceneOverlay = m_sceneCamera.GetComponent<BattleSceneOverlay>();
		}
		m_cinemachineObj = m_sceneObj.transform.Find("WorldMapCinemachineCamera").gameObject;
		m_cloudObj = m_sceneObj.transform.Find("CloudMap").gameObject;
	}

	protected void InitCameraManager()
	{
		if (!MonoSingleton<WorldMapCameraManager>.Instance.IsInit && m_cinemachineObj != null)
		{
			int num = m_playerContext.GamePlayer._0024kDD();
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
			if (!MonoSingleton<WorldMapCameraManager>.Instance.Initialize(m_cinemachineObj, configDataWorldMapInfo, m_mapSceneRoot))
			{
				Debug.LogError("in worldScene Task, get worldMap error !");
			}
		}
	}

	protected void InitCloudCtrl()
	{
		if (m_cloudGroupCtrl == null)
		{
			m_cloudGroupCtrl = WorldMapCloudGroupController.CreateCloudGroupCtrl(m_cloudObj, this);
		}
		else
		{
			m_cloudGroupCtrl.UpdateCloudGroup();
		}
	}

	protected void InitlizeRegionList()
	{
		m_regionDeses.Clear();
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo())
		{
			ConfigDataWayPointChapterInfo value = item.Value;
			if (value != null && !string.IsNullOrEmpty(value.RegionRes) && value.WorldMapID == m_curMapInfo.ID)
			{
				Transform transform = m_sceneObj.transform.Find(value.RegionRes);
				if ((bool)transform)
				{
					WorldMapRegionDes orAddComponent = transform.gameObject.GetOrAddComponent<WorldMapRegionDes>();
					orAddComponent.Initlize(value.ID);
					m_regionDeses.Add(orAddComponent);
				}
			}
		}
		InitlizeRegionArea();
	}

	protected void InitlizeRegionArea()
	{
		foreach (WorldMapRegionDes regionDese in m_regionDeses)
		{
			ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = null;
			foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item2 in m_curMapInfo.ChapterId2Info)
			{
				if (item2.Value.ID == regionDese.m_id)
				{
					configDataWayPointChapterInfo = item2.Value;
					break;
				}
			}
			if (configDataWayPointChapterInfo != null)
			{
				WorldMapRegionController item = WorldMapRegionController.CreateRegion(configDataWayPointChapterInfo, regionDese);
				m_regionCtrls.Add(item);
			}
		}
	}

	protected virtual void CreateOrUpdateScenario()
	{
	}

	public virtual void LoadAndUpdateEventAndWayPoint(Action _1 = null)
	{
		CollectAddEventRes();
		UpdateWaypointState();
		CreateOrUpdateScenario();
		m_pCommonLoader.LoadState = LoaderBase.LoaderState.Init;
		Singleton<LoaderManager>.Instance.AddLoader(m_pCommonLoader);
		Singleton<LoaderManager>.Instance.StartLoad(() =>
		{
			UpdateAllEventActors();
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public WorldMapWayPointBaseController GetWayPoint(int _1, int _1)
	{
		foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
		{
			if (regionCtrl.ChapterInfo != null && regionCtrl.ChapterInfo.ID == _1)
			{
				return regionCtrl.GetWayPoint(_1);
			}
		}
		return null;
	}

	public WorldMapWayPointBaseController GetWayPoint(int _1)
	{
		foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
		{
			WorldMapWayPointBaseController wayPoint = regionCtrl.GetWayPoint(_1);
			if (wayPoint != null)
			{
				return wayPoint;
			}
		}
		return null;
	}

	public Vector3 GetWayPointStayPoint(int _1)
	{
		Vector3 result = Vector3.zero;
		if (ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1) != null)
		{
			WorldMapWayPointBaseController wayPoint = GetWayPoint(_1);
			if ((bool)wayPoint)
			{
				result = wayPoint.GetDescStayPoint();
			}
		}
		return result;
	}

	public void UpdateWaypointState()
	{
		foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
		{
			regionCtrl.UpdateWaypointState();
		}
	}

	protected virtual void UpdateAllEventActors()
	{
		foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
		{
			foreach (WorldMapWayPointBaseController item in regionCtrl.WayPointLst)
			{
				UpdateEventActor(item);
			}
		}
	}

	protected void UpdateEventActor(WorldMapWayPointBaseController _1)
	{
		int iD = _1.WayPointConfig.ID;
		if (m_playerContext.GamePlayer._0024jWD(iD) != null)
		{
			if (GetEventActorCtrlById(_1.WayPointConfig.ID) != null)
			{
				RemoveEventActorById(iD);
			}
			int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(iD);
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint);
			if (happeningEventIdOnWayPoint != 0 && configDataWayPointEventInfo != null)
			{
				RandomEvent randomEvent = m_playerContext.GamePlayer._0024pDD(iD, happeningEventIdOnWayPoint);
				CreateAdventureEvent(iD, configDataWayPointEventInfo, randomEvent);
			}
		}
	}

	public bool CreateAdventureEvent(int _1, ConfigDataWayPointEventInfo _1, RandomEvent _1 = null)
	{
		WorldMapWayPointBaseController wayPoint = GetWayPoint(_1);
		Vector3 wayPointStayPoint = GetWayPointStayPoint(_1);
		if (wayPoint == null)
		{
			return false;
		}
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024cWD(_1);
		if (wayPointInfo == null)
		{
			return false;
		}
		if (wayPointInfo.m_state < WayPointState.Display)
		{
			return false;
		}
		WorldChapterState chapterState = WorldMapUtil.GetChapterState(wayPointInfo.Config.Chapter);
		if (chapterState != WorldChapterState.Completed && chapterState != WorldChapterState.Unlock && _1 == null)
		{
			Debug.LogWarning("wayPoint id is ", _1, "   event id is ", _1.ID, "   chapterState is ", chapterState);
			return false;
		}
		if (!m_playerContext.GamePlayer._0024LWD(_1, out var _))
		{
			return false;
		}
		WorldMapEventActorController worldMapEventActorController = WorldMapEventActorController.CreateEventActor(wayPoint, wayPointStayPoint, _1, _1);
		if (worldMapEventActorController != null)
		{
			m_adventureEvt.Add(worldMapEventActorController);
			return true;
		}
		return false;
	}

	public void RemoveEventActorById(int _1)
	{
		for (int i = 0; i < m_adventureEvt.Count; i++)
		{
			WorldMapEventActorController worldMapEventActorController = m_adventureEvt.get_Item(i);
			if (worldMapEventActorController.WayPointConfig.ID == _1)
			{
				UnityEngine.Object.Destroy(worldMapEventActorController.gameObject);
				m_adventureEvt.Remove(worldMapEventActorController);
			}
		}
	}

	public WorldMapEventActorController GetEventActorCtrlById(int _1)
	{
		foreach (WorldMapEventActorController item in m_adventureEvt)
		{
			if (item.WayPointConfig.ID == _1)
			{
				return item;
			}
		}
		return null;
	}

	protected void OnRandomEventDelete(List<RandomEvent> _1)
	{
		LoadAndUpdateEventAndWayPoint();
	}

	protected void AddRandomEvent(RandomEvent _1)
	{
		LoadAndUpdateEventAndWayPoint();
	}

	protected void UpdateRandomEvent(int _1, int _1, int _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, ProFriendAidRewardInfo _1)
	{
		foreach (WorldMapEventActorController item in m_adventureEvt)
		{
			if (item.WayPointConfig.ID != _1)
			{
				continue;
			}
			IPointNode pointNode = m_playerContext.GamePlayer._0024jWD(_1);
			bool flag = false;
			if (pointNode != null)
			{
				foreach (IPointEvent item2 in pointNode._0024wME())
				{
					if (item2._0024jME(out var _))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				m_adventureEvt.Remove(item);
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
	}

	public bool FindPath(int _1, int _1, List<int> _1, bool _1)
	{
		return m_pathfinder.FindPath(this, _1, _1, _1, _1);
	}

	public void ResetCamera(Action _1 = null)
	{
		MonoSingleton<WorldMapCameraManager>.Instance.SetCameraLookAtPos(m_playerController.transform.position, _1);
	}

	public void SetCameraToScenario(int _1, Action _1 = null)
	{
		WorldMapWayPointBaseController wayPoint = GetWayPoint(_1);
		if (wayPoint == null)
		{
			_1?.Invoke();
		}
		else
		{
			MonoSingleton<WorldMapCameraManager>.Instance.SetCameraLookAtPos(wayPoint.transform.position, _1);
		}
	}

	public void LoadResAndUpdate(List<string> _1, Action _1 = null)
	{
		foreach (string item in _1)
		{
			m_pCommonLoader.AddResourcePath(item);
		}
		m_pCommonLoader.LoadState = LoaderBase.LoaderState.Init;
		Singleton<LoaderManager>.Instance.AddLoader(m_pCommonLoader);
		Singleton<LoaderManager>.Instance.StartLoad(() =>
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	protected virtual void CreatePlayerActor()
	{
		int num = m_playerContext.GamePlayer._0024WiD();
		m_playerController = WorldMapPlayerController.CreateMapPlayerController(num, m_mapSceneRoot.transform, this);
	}

	protected void UpdatePlayerInfo()
	{
		int num = m_playerContext.GamePlayer._0024bWD();
		WorldMapWayPointBaseController wayPoint = GetWayPoint(num);
		m_playerController.UpdatePlayController(wayPoint);
	}

	protected void WorldPlayerChg()
	{
		if (State == TaskState.Running)
		{
			if ((bool)m_playerController)
			{
				UpdatePlayerInfo();
			}
			m_worldMapStageCtrl.UpdateStageActors();
			m_worldStatemachine.UpdateToDefault();
		}
	}

	protected void OnMoveToWayPointEnd()
	{
		if (StageStateMachine != null)
		{
			StageStateMachine.StageEventEnd();
		}
	}

	protected void OnWayPointAndEventUpdate()
	{
		LoadAndUpdateEventAndWayPoint();
	}

	protected void WorldPetChg()
	{
		if (State == TaskState.Running)
		{
			if ((bool)m_playerController)
			{
				UpdatePlayerInfo();
			}
			m_worldMapStageCtrl.UpdateKinteActor();
		}
	}

	private void ClearWoldMapSceneObj()
	{
		ClearWolrdPlayer();
		m_regionCtrls.Clear();
		m_adventureEvt.Clear();
		if ((bool)m_sceneObj)
		{
			UnityEngine.Object.DestroyImmediate(m_sceneObj);
		}
		m_sceneObj = null;
	}

	private void ClearWolrdPlayer()
	{
		if ((bool)m_playerController)
		{
			UnityEngine.Object.DestroyImmediate(m_playerController.gameObject);
		}
		m_playerController = null;
	}

	protected virtual void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024QNb<WayPointInfo>(EventID.WolrdMap_OnRoadPointClick, OnWayPointClick);
		Singleton<EventManager>.Instance._0024QNb<bool>(EventID.WorldMap_OnMoveToPreWayPoint, MoveToPreWayPoint);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnHeroChg, WorldPlayerChg);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnPetChg, WorldPetChg);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnMoveToWayPointEnd, OnMoveToWayPointEnd);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnWayPointAndEventUpdate, OnWayPointAndEventUpdate);
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().EventOnRandomEvent += AddRandomEvent;
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().EventOnWayPointEventBattleFinishedAck += UpdateRandomEvent;
		m_playerContext.GamePlayer._0024bOd(OnRandomEventDelete);
	}

	protected virtual void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024tNb<WayPointInfo>(EventID.WolrdMap_OnRoadPointClick, OnWayPointClick);
		Singleton<EventManager>.Instance._0024tNb<bool>(EventID.WorldMap_OnMoveToPreWayPoint, MoveToPreWayPoint);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnHeroChg, WorldPlayerChg);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnPetChg, WorldPetChg);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnMoveToWayPointEnd, OnMoveToWayPointEnd);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnWayPointAndEventUpdate, OnWayPointAndEventUpdate);
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().EventOnRandomEvent -= AddRandomEvent;
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().EventOnWayPointEventBattleFinishedAck -= UpdateRandomEvent;
		m_playerContext.GamePlayer._0024BOd(OnRandomEventDelete);
		if (m_worldStatemachine != null)
		{
			m_worldStatemachine.UnRegiseterEvent();
		}
	}

	public virtual void EnterWorldMapNextStep()
	{
		Singleton<HappeningManager>.Instance.NextHappeningStep();
		m_worldMapStageCtrl.InitStartPos();
		m_worldMapStageCtrl.SetCameraEnable(_1: true);
	}

	public virtual void EnterWorldAftLoading()
	{
		m_worldMapStageCtrl.ShowInAni();
	}

	public virtual void PlayBgMusic()
	{
	}

	public virtual void ShowUIState(WorldUIShowState _1, Action<UIProcess, bool> _1 = null, bool _1 = true, bool _1 = true)
	{
	}

	public void SetCloundActive(int _1, bool _1)
	{
		m_cloudGroupCtrl.SetCloudActive(_1, _1);
	}

	public void SetCameraEnable(bool _1)
	{
		if (m_sceneCamera != null)
		{
			m_sceneCamera.enabled = _1;
		}
		if ((m_sceneOverlay != null) & _1)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
		if ((bool)m_worldMapStageCtrl)
		{
			m_worldMapStageCtrl.SetCameraEnable(_1);
		}
	}

	protected void CreateWorldStage()
	{
		if (m_layerArray.Length > 1)
		{
			m_worldStageLayer = m_layerArray[1];
			if (m_worldMapStageCtrl == null)
			{
				LayerLayoutDesc desc = m_worldStageLayer.GetDesc();
				m_worldMapStageCtrl = WorldMapStageController.CreateStageCtrl(this, desc.gameObject, m_playerContext.GamePlayer._0024bWD());
				m_worldMapStageCtrl.SetCameraEnable(_1: false);
			}
			else
			{
				m_worldMapStageCtrl.UpdateStage(m_playerContext.GamePlayer._0024bWD());
			}
		}
	}

	public void StartWayPointMoveNetTask(int _1, Action<WorldMapPlayerChangeCurrentWayPointReq> _1 = null, Action<WorldMapPlayerChangeCurrentWayPointReq> _1 = null)
	{
		WorldMapPlayerChangeCurrentWayPointReq worldMapPlayerChangeCurrentWayPointReq = new WorldMapPlayerChangeCurrentWayPointReq(_1);
		worldMapPlayerChangeCurrentWayPointReq.EventOnStop += (Task task) =>
		{
			if (task is WorldMapPlayerChangeCurrentWayPointReq { IsNetworkError: false } worldMapPlayerChangeCurrentWayPointReq2)
			{
				if (worldMapPlayerChangeCurrentWayPointReq2.Result == 0 || worldMapPlayerChangeCurrentWayPointReq2.Result == 3119)
				{
					if (_1 != null)
					{
						_1(worldMapPlayerChangeCurrentWayPointReq2);
					}
				}
				else
				{
					if (_1 != null)
					{
						_1(worldMapPlayerChangeCurrentWayPointReq2);
					}
					CommonUtility.ShowErrorCodeStringInfo(worldMapPlayerChangeCurrentWayPointReq2.Result);
				}
			}
		};
		worldMapPlayerChangeCurrentWayPointReq.Start();
	}

	public void SwitchShowPositionText()
	{
		m_isShowGridPosText = !m_isShowGridPosText;
		foreach (WorldMapRegionController regionCtrl in m_regionCtrls)
		{
			regionCtrl.ShowOrHidePositionText(m_isShowGridPosText);
		}
	}

	public virtual void OnWayPointClick(WayPointInfo _1)
	{
		if (_1 == null || m_playerController.IsMoving || m_worldStatemachine.CurrentState is WorldMapHappenStateBase { State: not E_WorldMap_STATE.E_PLAYER_STAND, State: not E_WorldMap_STATE.E_WORLD_HAPPENED, State: not E_WorldMap_STATE.E_WORLD_CHANGE_MAP, State: not E_WorldMap_STATE.E_WORLD_MIRROR })
		{
			return;
		}
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1.m_id);
		int num = m_playerContext.GamePlayer._0024bWD();
		if (configDataWayPointInfo.WayPointType == WayPointType.WayPointType_Empty)
		{
			Debug.Log("Empty wayPoint or curwayPoint  can not click!");
			return;
		}
		m_movePath.Clear();
		if (!FindPath(num, _1.m_id, m_movePath, _1: true))
		{
			FindPath(num, _1.m_id, m_movePath, _1: false);
		}
		if (m_movePath.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointCanNotReach);
			return;
		}
		if (_1.m_id == m_playerContext.GamePlayer._0024bWD())
		{
			PlayerMovePath(_1, _1, _1.m_id);
			return;
		}
		if (_1.m_state <= WayPointState.Unlock)
		{
			if (!WorldMapUtil.HaveEventInPath(m_movePath) && CanHanlePathEvent(_1))
			{
				return;
			}
			HandleMovePath(ref _1);
		}
		else
		{
			HandleMovePath(ref _1);
		}
		if (!CanHanlePathEvent(_1, _1: false))
		{
			if (m_movePath.Count <= 1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointCanNotReach);
				return;
			}
			int num2 = m_movePath.get_Item(m_movePath.Count - 1);
			WayPointInfo preWayPointInfo = GetPreWayPointInfo();
			PlayerMovePath(_1, preWayPointInfo, num2);
		}
	}

	private WayPointInfo GetPreWayPointInfo()
	{
		WayPointInfo result = null;
		if (m_movePath.Count > 1)
		{
			for (int i = 0; i < m_movePath.Count - 1; i++)
			{
				int num = m_movePath.get_Item(i);
				WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024cWD(num);
				if (m_playerContext.GamePlayer._0024jWD(num)._0024RME())
				{
					result = wayPointInfo;
				}
			}
		}
		return result;
	}

	private bool CanHanlePathEvent(WayPointInfo _1, bool _1 = true)
	{
		int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(_1.m_id);
		int _2 = 0;
		if (happeningEventIdOnWayPoint > 0)
		{
			bool flag = WorldMapUtil.CanStartWayPointEventWithOption(_1.m_id, happeningEventIdOnWayPoint, 0, out _2);
			WayPointEventType eventType = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint).EventType;
			if (!flag)
			{
				if ((eventType == WayPointEventType.WayPointEventType_Fortuitous || eventType == WayPointEventType.WayPointEventType_Branch) & _1)
				{
					return false;
				}
				WorldMapUtil.HandlePlayerMoveError(_2, happeningEventIdOnWayPoint);
				return true;
			}
		}
		else if (_1.m_state <= WayPointState.Unlock)
		{
			foreach (ConfigDataWayPointEventInfo @event in _1.Config.Events)
			{
				if (!((@event.EventType == WayPointEventType.WayPointEventType_Fortuitous || @event.EventType == WayPointEventType.WayPointEventType_Branch) & _1) && !m_playerContext.GamePlayer._0024aPD(@event.UnlockCondition, out _2))
				{
					WorldMapUtil.HandlePlayerMoveError(_2, @event.ID);
					return true;
				}
			}
		}
		return false;
	}

	private void HandleMovePath(ref WayPointInfo _1)
	{
		for (int i = 0; i < m_movePath.Count; i++)
		{
			WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024cWD(m_movePath.get_Item(i));
			if (wayPointInfo != null && wayPointInfo.m_state >= WayPointState.Unlock)
			{
				continue;
			}
			if (i > 0)
			{
				WayPointInfo wayPointInfo2 = m_playerContext.GamePlayer._0024cWD(m_movePath.get_Item(i - 1));
				if (wayPointInfo2 != null)
				{
					_1 = wayPointInfo2;
				}
			}
			m_movePath.RemoveRange(i, m_movePath.Count - i);
			break;
		}
		for (int j = 0; j < m_movePath.Count; j++)
		{
			int num = m_movePath.get_Item(j);
			WayPointInfo wayPointInfo3 = m_playerContext.GamePlayer._0024cWD(num);
			int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(num);
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint);
			if (j > 0 && wayPointInfo3 != null && configDataWayPointEventInfo != null && !configDataWayPointEventInfo.FindPathSkip)
			{
				_1 = wayPointInfo3;
				if (j < m_movePath.Count)
				{
					m_movePath.RemoveRange(j + 1, m_movePath.Count - j - 1);
				}
				break;
			}
		}
	}

	private void PlayerMovePath(WayPointInfo _1, WayPointInfo _1, int _1)
	{
		List<int> list = new List<int>();
		int num = 0;
		foreach (int item in m_movePath)
		{
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(item);
			list.Add(configDataWayPointInfo.ID);
			if (configDataWayPointInfo.WayPointType != WayPointType.WayPointType_Empty)
			{
				num++;
			}
		}
		int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(_1.m_id);
		if (happeningEventIdOnWayPoint != 0)
		{
			WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(happeningEventIdOnWayPoint, _1);
			if (wayPointEventInfo.m_battleSceneId != 0 && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, wayPointEventInfo.m_battleSceneId))
			{
				return;
			}
		}
		m_worldStatemachine.PlayerStartMove(_1, _1, list, num);
	}

	public void OnPlayerArriveEventCb(WayPointInfo _1, WayPointInfo _1)
	{
		MonoSingleton<WorldMapCameraManager>.Instance.LockCamera(_1: false);
		if (ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1.m_id) == null)
		{
			return;
		}
		WayPointState state = _1.m_state;
		if (state == WayPointState.Hide || state == WayPointState.Display)
		{
			Debug.LogError("in PlayerArriveRoadPointCb , wayPoint state error ! ", _1.m_id);
			return;
		}
		int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(_1.m_id);
		if ((state == WayPointState.Unlock || state == WayPointState.Completed) && happeningEventIdOnWayPoint > 0)
		{
			Singleton<HappeningManager>.Instance.StartWaypointEvent(happeningEventIdOnWayPoint, _1, _1);
			return;
		}
		Debug.LogError("OnPlayerArriveEventCb , event State is error", state, "  eventId is ", happeningEventIdOnWayPoint);
	}

	public void MoveToPreWayPoint(bool _1 = false)
	{
		WayPointInfo preWayPointInfo = Singleton<HappeningManager>.Instance.Happening.m_preWayPointInfo;
		if (preWayPointInfo != null)
		{
			StartWayPointMoveNetTask(preWayPointInfo.m_id, delegate
			{
				int num = m_playerContext.GamePlayer._0024bWD();
				WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024cWD(num);
				if (m_playerController != null)
				{
					m_playerController.SetPositionAndDirection(wayPointInfo, m_playerController.Direction);
				}
				if (_1)
				{
					MonoSingleton<WorldMapCameraManager>.Instance.SetCameraLookAtPos(m_playerController.transform.position, null, _1: true);
				}
			});
		}
		StageStateMachine.StageEventEnd();
	}
}
