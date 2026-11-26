using System;
using System.Collections;
using System.Reflection;
using Azur;
using Azur.Core.MMap;
using Azur.Core.VM;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.World.MonoUpdateHostManager;
using Lens;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Streaming;
using Lens.Gameplay.UI;
using Lens.Tools.RuntimeDebug;
using Lens.Tools.RuntimeDebug.Systems;
using UnityEngine;
using YooAsset;

namespace GameStart.WithoutGameplay;

public class GameStartWithoutGameplay : MonoBehaviour
{
	public const string NO_GAMEPLAY_ENTER_MAP_ID = "simulator_no_gameplay_enter_map";

	private const string C_GAME_ROOT_PATH = "Scene/Prefab/[GameRootWithoutGameplay].prefab";

	private const string C_PURIFY_SCENE_NAME = "unity_purify_test";

	private static InstantiateHandle m_GameRootHandle;

	public string sceneName = "unity_forestfield_art";

	public Vector3 initPosition = Vector3.zero;

	public GameControlWithoutGameplay control;

	public Action OnFlowEnd;

	public bool IsUseSceneName;

	private GameConfig m_Config;

	private UpdateSource m_UpdateSource;

	private TimerMgr m_TimerMgr;

	private DeviceGradingManager m_DeviceGradingManager;

	private CoroutineManager m_CoroutineManager;

	private AzurLogManager m_LogManager;

	private AssetManager m_AssetMgr;

	private PrefabManager m_PrefabMgr;

	private GameFlow m_GameFlow;

	private LogicUpdateCtrl m_UpdateCtrl;

	private WorldSceneManager m_WorldSceneManager;

	private WorldSceneSoundManager m_worldSceneSoundManager;

	private SmartGC m_SmartGC;

	private GMToolWithoutGameplay m_GMTool;

	private TableMgr m_tableMgr;

	public static Camera mainCamera => Camera.main;

	public static void Startup()
	{
		VirtualMachineAfterHotfix.Init();
		PoolManager.CreateInstance();
		m_GameRootHandle = AzurAssets.InstantiateSync("Scene/Prefab/[GameRootWithoutGameplay].prefab");
		m_GameRootHandle.Result.name = m_GameRootHandle.Result.name.Replace("(Clone)", "");
		UnityEngine.Object.DontDestroyOnLoad(m_GameRootHandle.Result);
	}

	private void Awake()
	{
		LoginMovieHelper.StopLoginMovie();
		SetBasicSetting();
		CrateBasicManagers();
	}

	private void SetBasicSetting()
	{
		GameObject gameObject = GameObject.Find("AzurShell");
		if (gameObject != null)
		{
			m_Config = gameObject.GetComponent<AzurShell>().config;
		}
		Application.runInBackground = true;
		FrameworkEntry.Initialize(transform);
	}

	private void CrateBasicManagers()
	{
		m_UpdateCtrl = LogicUpdateCtrl.CreateInstance(transform);
		UpdateSourceManualUpdateBridge.Instance?.RegisterAllToLogicUpdateCtrl();
		m_GMTool = new GMToolWithoutGameplay();
		MMapManager.Initialize();
		m_TimerMgr = TimerMgr.CreateInstance();
		m_DeviceGradingManager = Singleton<DeviceGradingManager>.GetInstance();
		m_CoroutineManager = CoroutineManager.CreateInstance();
		m_AssetMgr = AssetManager.CreateInstance();
		m_PrefabMgr = PrefabManager.CreateInstance();
		m_tableMgr = Singleton<TableMgr>.GetInstance();
		m_GameFlow = Singleton<GameFlow>.GetInstance();
		m_UpdateSource = gameObject.GetComponentInChildren<UpdateSource>();
		m_SmartGC = SmartGC.CreateInstance();
		CreateGameManagers();
		StartCoroutine(InitManagers());
	}

	private void CreateGameManagers()
	{
		m_WorldSceneManager = Singleton<WorldSceneManager>.GetInstance();
		m_WorldSceneManager.SetBillboardInstanceEnable(m_Config.billboardInstance);
		m_worldSceneSoundManager = Singleton<WorldSceneSoundManager>.GetInstance();
	}

	private IEnumerator InitManagers()
	{
		PoolManager.Instance.Init();
		yield return Yielder.endOfFrame;
		m_TimerMgr.Init();
		yield return Yielder.endOfFrame;
		m_tableMgr.Initialize();
		m_tableMgr.LoadPreloadTable();
		m_AssetMgr.Initialize();
		yield return Yielder.endOfFrame;
		gameObject.AddComponent<RuntimeDebugSystem>();
		yield return Yielder.endOfFrame;
		yield return Yielder.endOfFrame;
		m_GMTool.Init(this);
		m_DeviceGradingManager.Initialize();
		m_CoroutineManager.Initialize(gameObject);
		yield return Yielder.endOfFrame;
		m_LogManager?.Ctor();
		yield return Yielder.endOfFrame;
		WorldSceneManager.WorldSceneManagerOptions worldSceneManagerOptions = new WorldSceneManager.WorldSceneManagerOptions();
		worldSceneManagerOptions.IsWithoutGameplayMode = true;
		m_WorldSceneManager.Initialize(worldSceneManagerOptions);
		yield return Yielder.endOfFrame;
		m_GameFlow.Ctor();
		EventAdapter<EWorldEvent>.CreateInstance();
		yield return Yielder.endOfFrame;
		m_worldSceneSoundManager.Initialize();
		yield return Yielder.endOfFrame;
		StartGameWithoutGameplay();
	}

	private void StartGameWithoutGameplay()
	{
		BindCameraManagerMainCameraForWithoutGameplay();
		BaseFlowArgs baseFlowArgs = GameFlow.pool.FetchFlowArgs<BaseFlowArgs>();
		baseFlowArgs.onFlowEnd = OnFlowEnd;
		LoadSceneTaskArgs loadSceneTaskArgs = GameFlow.pool.FetchTaskArgs<LoadSceneTaskArgs>();
		if (IsUseSceneName)
		{
			loadSceneTaskArgs.sceneName = sceneName;
		}
		else
		{
			loadSceneTaskArgs.worldId = GetMapId();
		}
		loadSceneTaskArgs.isNoGameplayLogic = true;
		baseFlowArgs.AddTaskArgs(loadSceneTaskArgs);
		GameFlow.flowEvent.Listen(EGameFlowEvent.ScenePrepared, ScenePrepared);
		GameFlow.StartFlow(EFlowType.ToGameWithoutGameplay, baseFlowArgs);
	}

	private static void BindCameraManagerMainCameraForWithoutGameplay()
	{
		Camera camera = mainCamera;
		if (!(camera == null) && !(CameraManager.mainCamera == camera))
		{
			FieldInfo field = typeof(CameraManager).GetField("<mainCamera>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic);
			if (field == null)
			{
				MJLog.LogError("[GameStartWithoutGameplay] CameraManager.mainCamera backing field not found");
			}
			else
			{
				field.SetValue(null, camera);
			}
		}
	}

	private void OnApplicationQuit()
	{
		m_WorldSceneManager?.Dispose();
		m_tableMgr?.Dispose();
		m_LogManager?.Dispose();
		m_UpdateSource.Shutdown();
	}

	private void ScenePrepared(EGameFlowEvent id, VarList args)
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.ScenePrepared, ScenePrepared);
		m_WorldSceneManager.SetCameraForGameWithoutGameplay(mainCamera);
		Vector3 pos = initPosition;
		int mapId = GetMapId();
		GetBorthPos(mapId, out pos);
		control.transform.position = pos;
		control?.SetCamera(mainCamera);
		RuntimeDebugActionHelper.SetTouchToggleActive(active: true);
	}

	private int GetMapId()
	{
		int simuLatorMapId = m_Config.options.simuLatorMapId;
		if (simuLatorMapId > 0)
		{
			PlayerPrefsUtility.DeleteKey("simulator_no_gameplay_enter_map");
			return simuLatorMapId;
		}
		return PlayerPrefsUtility.GetInt("simulator_no_gameplay_enter_map", 100, forceNoEncrypt: true);
	}

	private void GetBorthPos(int mapId, out Vector3 pos)
	{
		TDWorldBorthposTable.QueryBorthPos(mapId, out pos);
	}
}
