using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class WorldSceneMgr : MonoBehaviour
{
	public class WorldSceneInitParam
	{
		public string toMarker = string.Empty;

		public Vector3 bornPos = Vector3.zero;

		public Quaternion bornRotation = Quaternion.identity;

		public WorldMode startMode;
	}

	private class World
	{
		public GameData_World data;

		public ArtScene[] artScenes = new ArtScene[2];

		public GameScene[] gameScenes = new GameScene[2];

		public WorldMode activeMode;

		public ArtScene ActiveArtScene => artScenes[(int)activeMode] ?? artScenes[0];

		public GameScene ActiveGameScene => gameScenes[(int)activeMode] ?? gameScenes[0];

		public int ActiveArtSceneIndex
		{
			get
			{
				if (artScenes[(int)activeMode] != null)
				{
					return (int)activeMode;
				}
				return 0;
			}
		}

		public Camera ActiveMainCamera => (artScenes[(int)activeMode] ?? artScenes[0])?.mainCamera;

		public Camera ActiveLastCamera => (artScenes[(int)activeMode] ?? artScenes[0])?.LastCamera;

		public Camera[] ActiveCameras => (artScenes[(int)activeMode] ?? artScenes[0])?.cameras;

		public Light[] ActiveLight => (artScenes[(int)activeMode] ?? artScenes[0])?.light;

		public MeshRenderer[] AbyssArea => (artScenes[(int)activeMode] ?? artScenes[0])?.abyssArea;

		public Volume RenderVolume => (artScenes[(int)activeMode] ?? artScenes[0])?.volume;

		public int StartRouter
		{
			get
			{
				GameScene gameScene = gameScenes[(int)activeMode] ?? gameScenes[0];
				if (gameScene != null)
				{
					if (!(gameScene.cameraRouterArray != null))
					{
						return 0;
					}
					return gameScene.cameraRouterArray.initRouter;
				}
				return 0;
			}
		}

		public WorldCameraRouter[] Routers
		{
			get
			{
				GameScene gameScene = gameScenes[(int)activeMode] ?? gameScenes[0];
				if (gameScene != null)
				{
					if (!(gameScene.cameraRouterArray != null))
					{
						return null;
					}
					return gameScene.cameraRouterArray.Routers;
				}
				return null;
			}
		}

		public Light[] Lights
		{
			get
			{
				if (artScenes[1] == null)
				{
					return artScenes[0].light;
				}
				return GLMisc.MergeArray(artScenes[0].light, artScenes[1].light);
			}
		}

		public Light CharacterLight => (artScenes[(int)activeMode] ?? artScenes[0]).characterLight;

		public Camera[] MainCameras
		{
			get
			{
				if (artScenes[1] != null)
				{
					return new Camera[2]
					{
						artScenes[0].mainCamera,
						artScenes[1].mainCamera
					};
				}
				return new Camera[1] { artScenes[0].mainCamera };
			}
		}

		public WorldMarkerArray MarkerArray => (gameScenes[(int)activeMode] ?? gameScenes[0])?.markerArray;

		public WorldTriggerArray TriggerArray => (gameScenes[(int)activeMode] ?? gameScenes[0])?.triggerArray;

		public World(GameData_World worldData)
		{
			data = worldData;
			if (!string.IsNullOrEmpty(data.gameScene[0]) && MonoSingleton<VGMain>.Valid())
			{
				MonoSingleton<VGMain>.Get().ClearGameScene();
				string path = _PATH_GAME_SCENE_PREFAB + data.gameScene[0];
				GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
				if (gameObject != null)
				{
					UnityEngine.Object.Instantiate(gameObject, MonoSingleton<VGMain>.Get().GameScenePrefab);
					gameScenes[0] = CreateGameScene(this, data.gameScene[0]);
				}
				else
				{
					Debug.LogError("load game scene prefab fail: " + data.gameScene[0]);
				}
			}
		}

		public bool IsType(WorldType type)
		{
			return data.type == (int)type;
		}

		public void Deactivate()
		{
			if (artScenes[0] != null)
			{
				artScenes[0].mainCamera.transform.parent = null;
				SceneManager.MoveGameObjectToScene(artScenes[0].mainCamera.gameObject, artScenes[0].scene);
				artScenes[0].Activate(value: false);
			}
			if (artScenes[1] != null)
			{
				artScenes[1].mainCamera.transform.parent = null;
				SceneManager.MoveGameObjectToScene(artScenes[1].mainCamera.gameObject, artScenes[1].scene);
				artScenes[1].Activate(value: false);
			}
			gameScenes[0]?.Activate(value: false);
			gameScenes[1]?.Activate(value: false);
		}

		public void LoadScene(string sceneName)
		{
			if (data.mainScene[0] == sceneName)
			{
				artScenes[0] = CreateArtScene(this, sceneName);
			}
			else if (data.mainScene[1] == sceneName)
			{
				artScenes[1] = CreateArtScene(this, sceneName);
			}
		}

		public void ChangeWorldMode(WorldMode mode, WorldChangeMode changeMode)
		{
			if ((changeMode & WorldChangeMode.Scene) != 0)
			{
				ArtScene artScene = artScenes[(int)mode];
				ArtScene artScene2 = artScenes[(mode == WorldMode.WorldA) ? 1u : 0u];
				if (artScene == null)
				{
					artScene = artScenes[0];
				}
				GameScene gameScene = gameScenes[(int)mode];
				GameScene gameScene2 = gameScenes[(mode == WorldMode.WorldA) ? 1u : 0u];
				if (gameScene == null)
				{
					gameScene = gameScenes[0];
				}
				artScene2?.Activate(value: false);
				gameScene2?.Activate(value: false);
				artScene?.Activate(value: true);
				gameScene?.Activate(value: true);
			}
			Singleton<SignalManager>.Get().Find<Signal_World__ModeChangeResponse>()?.Invoke(mode, changeMode);
			activeMode = mode;
		}

		public static ArtScene CreateArtScene(World world, string sceneName)
		{
			ArtScene artScene = new ArtScene
			{
				world = world,
				scene = SceneManager.GetSceneByName(sceneName)
			};
			GameObject[] rootGameObjects = artScene.scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				if (rootGameObjects[i].CompareTag("MainCamera"))
				{
					artScene.mainCamera = rootGameObjects[i].GetComponent<Camera>();
					artScene.mainCamera.fieldOfView = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_FOV);
					artScene.mainCamera.nearClipPlane = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_CLIPPINGPLANES_NEAR);
					artScene.mainCamera.farClipPlane = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_CLIPPINGPLANES_FAR);
					artScene.mainCamera.cullingMask = LayerMask.GetMask(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_CULLINGMASK).Split(';'));
				}
				else if (rootGameObjects[i].CompareTag("SceneLight"))
				{
					List<Light> list = new List<Light>();
					Light[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<Light>();
					if (componentsInChildren != null)
					{
						for (int j = 0; j < componentsInChildren.Length; j++)
						{
							if (componentsInChildren[j].CompareTag("CharacterLight"))
							{
								artScene.characterLight = componentsInChildren[j];
								list.Add(componentsInChildren[j]);
							}
							else if (componentsInChildren[j].CompareTag("SceneLight"))
							{
								list.Add(componentsInChildren[j]);
							}
						}
					}
					artScene.light = list.ToArray();
				}
				else if (rootGameObjects[i].CompareTag("RenderVolume"))
				{
					artScene.volume = rootGameObjects[i].GetComponent<Volume>();
				}
				artScene.gameObjectState.Add(rootGameObjects[i], rootGameObjects[i].activeSelf);
				rootGameObjects[i].SetActive(value: false);
			}
			if (artScene.mainCamera != null)
			{
				artScene.cameras = artScene.mainCamera.GetComponentsInChildren<Camera>(includeInactive: true);
				Array.Sort(artScene.cameras, (Camera a, Camera b) => (int)(a.depth - b.depth));
				Camera[] cameras = artScene.cameras;
				for (int num = 0; num < cameras.Length; num++)
				{
					cameras[num].fieldOfView = artScene.mainCamera.fieldOfView;
				}
			}
			return artScene;
		}

		public static GameScene CreateGameScene(World world, string sceneName)
		{
			GameObject gameObject = null;
			if (MonoSingleton<VGMain>.Valid())
			{
				gameObject = MonoSingleton<VGMain>.Get().GetGameScene();
			}
			GameScene gameScene = new GameScene
			{
				world = world
			};
			if (gameObject != null)
			{
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					GameObject gameObject2 = gameObject.transform.GetChild(i).gameObject;
					if (gameScene.cameraRouterArray == null)
					{
						gameScene.cameraRouterArray = gameObject2.GetComponentInChildren<WorldCameraRouterArray>();
					}
					if (gameScene.markerArray == null)
					{
						gameScene.markerArray = gameObject2.GetComponentInChildren<WorldMarkerArray>();
					}
					if (gameScene.triggerArray == null)
					{
						gameScene.triggerArray = gameObject2.GetComponentInChildren<WorldTriggerArray>();
					}
					gameScene.gameObjectState.Add(gameObject2, gameObject2.activeSelf);
					gameObject2.SetActive(value: false);
				}
			}
			return gameScene;
		}
	}

	private class BaseScene
	{
		public World world;

		public readonly Dictionary<GameObject, bool> gameObjectState = new Dictionary<GameObject, bool>();

		private bool _enabled;

		public void Activate(bool value)
		{
			if (_enabled != value)
			{
				Enable(value);
				_enabled = value;
			}
		}

		protected virtual void Enable(bool value)
		{
			foreach (KeyValuePair<GameObject, bool> item in gameObjectState)
			{
				if (item.Key != null)
				{
					item.Key.SetActive(value && item.Value);
				}
			}
		}
	}

	private class ArtScene : BaseScene
	{
		public Scene scene;

		public Camera mainCamera;

		public MirrorCamera mirrorCamera;

		public ShadowCamera shadowCamera;

		public Camera[] cameras;

		public Light[] light;

		public Light characterLight;

		public MeshRenderer[] abyssArea;

		public Volume volume;

		public Camera LastCamera => cameras[cameras.Length - 1];

		protected override void Enable(bool value)
		{
			base.Enable(value);
			if (value)
			{
				Singleton<SignalManager>.Get().Find<Signal_World__ArtSceneEnable>()?.Invoke(world.data, scene.name);
				SceneManager.SetActiveScene(scene);
			}
		}
	}

	private class GameScene : BaseScene
	{
		public WorldMarkerArray markerArray;

		public WorldTriggerArray triggerArray;

		public WorldCameraRouterArray cameraRouterArray;
	}

	private class MirrorCameraObserver : MonoBehaviour
	{
		private List<CommonModel> _models = new List<CommonModel>();

		private List<Renderer> _renderers = new List<Renderer>();

		private void OnBeforeRender(MirrorCamera mc)
		{
			_models.Clear();
			_renderers.Clear();
			MonoSingleton<ModelMgr>.Get().QueryActiveModel(_models);
			for (int i = 0; i < _models.Count; i++)
			{
				_models.get_Item(i).QueryLowModelRenderer(_renderers);
			}
			for (int j = 0; j < _renderers.Count; j++)
			{
				mc.DrawRendererToCB(_renderers.get_Item(j));
			}
		}
	}

	private class ShadowCameraObserver : MonoBehaviour
	{
		private List<CommonModel> _models = new List<CommonModel>();

		private List<Renderer> _renderers = new List<Renderer>();

		private void OnBeforeRender(ShadowCamera sc)
		{
			Character target = Singleton<CharacterManager>.Get().Target;
			if (target != null)
			{
				sc.FollowPosition(target.Position);
				_models.Clear();
				_renderers.Clear();
				MonoSingleton<ModelMgr>.Get().QueryActiveModel(_models);
				for (int i = 0; i < _models.Count; i++)
				{
					_models.get_Item(i).QueryLowModelRenderer(_renderers);
				}
				for (int j = 0; j < _renderers.Count; j++)
				{
					sc.DrawRendererToCB(_renderers.get_Item(j));
				}
			}
		}
	}

	private class WorldSceneTask
	{
		public bool load;

		public int worldID;

		public WorldSceneInitParam initParam;

		public int taskID;

		public World stagedWorld;

		public void Load(LoadSceneMode mode)
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(stagedWorld.data.mainScene[0]))
			{
				list.Add(stagedWorld.data.mainScene[0]);
			}
			if (!string.IsNullOrEmpty(stagedWorld.data.mainScene[1]))
			{
				list.Add(stagedWorld.data.mainScene[1]);
			}
			taskID = Singleton<GameSceneManager>.Get().Load(list.ToArray(), mode);
		}
	}

	public static readonly string _PATH_GAME_SCENE_PREFAB = "Prefab/Scenes/";

	public DailyDungeonType beforeDailyType = DailyDungeonType.Exp;

	public int beforeDramaChapter;

	private const int MAXCACHEDWORLD = 1;

	private List<WorldSceneTask> _loadingTask = new List<WorldSceneTask>();

	private WorldSceneTask _currentTask;

	private Coroutine _changeWorldModeTask;

	private List<World> _worldPool = new List<World>();

	private World _currentWorld;

	private string _mgrScene;

	private int _quitType;

	private int _mainCameraDisableCounter;

	public int CurrentWorldID => _currentWorld?.data.ID ?? 0;

	public WorldType CurrentWorldType => (WorldType)(_currentWorld?.data.type ?? 0);

	public WorldMode CurrentWorldMode => _currentWorld?.activeMode ?? WorldMode.Invalid;

	public Camera CurrentWorldActiveMainCamera => _currentWorld?.ActiveMainCamera;

	public Camera CurrentWorldActiveLastCamera => _currentWorld?.ActiveLastCamera;

	public Camera[] CurrentWorldActiveCameras => _currentWorld?.ActiveCameras;

	public GameData_World CurrentWorldData => _currentWorld?.data;

	public Camera[] CurrentWorldMainCameras => _currentWorld?.MainCameras;

	public Light[] CurrentWorldActiveLight => _currentWorld?.ActiveLight;

	public Light[] CurrentWorldLights => _currentWorld?.Lights;

	public Light CurrentWorldCharacterLight => _currentWorld?.CharacterLight;

	public MeshRenderer[] CurrentWorldAbyssArea => _currentWorld?.AbyssArea;

	public Volume CurrentWorldRenderVolume => _currentWorld?.RenderVolume;

	public int CurrentWorldStartRouter => _currentWorld?.StartRouter ?? 0;

	public WorldCameraRouter[] CurrentWorldRouters => _currentWorld?.Routers;

	public WorldMarkerArray CurrentWorldMarkerArray => _currentWorld?.MarkerArray;

	public WorldTriggerArray CurrentWorldTriggerArray => _currentWorld?.TriggerArray;

	public void ToggleMainCamera(bool value, UnityEngine.Object instigator)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraToggle>()?.Invoke(value, instigator);
	}

	public bool IsLoadingWorld()
	{
		return _currentTask?.load ?? false;
	}

	public void CacheWorld(int id)
	{
		GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(id);
		if (data != null)
		{
			WorldSceneTask currentTask = _currentTask;
			if (currentTask == null || !currentTask.load)
			{
				_loadingTask.Add(new WorldSceneTask
				{
					load = true,
					worldID = id,
					initParam = null,
					stagedWorld = new World(data)
				});
			}
		}
	}

	public void LoadWorld(int id)
	{
		LoadWorld(id, Vector3.zero, Quaternion.identity, "", WorldMode.WorldA);
	}

	public void LoadWorld(int id, string toMarker)
	{
		LoadWorld(id, Vector3.zero, Quaternion.identity, toMarker, WorldMode.WorldA);
	}

	public void LoadWorld(int id, Vector3 bornPos, Quaternion bornRotation, string toMarker, WorldMode toMode)
	{
		GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(id);
		if (data == null)
		{
			return;
		}
		bool flag = _currentTask?.load ?? false;
		if (!flag)
		{
			for (int i = 0; i < _loadingTask.Count; i++)
			{
				if (_loadingTask.get_Item(i).load)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			WorldSceneTask item = new WorldSceneTask
			{
				load = true,
				worldID = id,
				initParam = new WorldSceneInitParam
				{
					toMarker = toMarker,
					bornPos = bornPos,
					bornRotation = bornRotation,
					startMode = toMode
				},
				stagedWorld = new World(data)
			};
			_loadingTask.Add(item);
		}
	}

	public void UnloadWorld(int id)
	{
		if (Singleton<DataHub>.Get().GetData<GameData_World>(id) != null)
		{
			_loadingTask.Add(new WorldSceneTask
			{
				load = false,
				worldID = id,
				initParam = null,
				stagedWorld = null
			});
		}
	}

	public void UnloadAllWorld()
	{
		Singleton<GameSceneManager>.Get().UnloadAll();
		_loadingTask.Clear();
		_currentTask = null;
		if (_changeWorldModeTask != null)
		{
			GameMain.StopTask(_changeWorldModeTask);
		}
		_worldPool.Clear();
		_currentWorld = null;
		_mgrScene = null;
	}

	public void AddWorldSwitchEffect(float timeLast)
	{
	}

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_SceneTaskLoadBegin>(Callback_SceneTaskLoadBegin);
		Singleton<SignalManager>.Get().Subscribe<Signal_SceneTaskLoadEnd>(Callback_SceneTaskLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_SceneLoadBegin>(Callback_SceneLoadBegin);
		Singleton<SignalManager>.Get().Subscribe<Signal_SceneLoadEnd>(Callback_SceneLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__ModeChangeRequest>(Callback_WorldModeChangeRequest);
		FN_PreRenderNotify.onRenderCamera = (Camera cam) =>
		{
			MonoSingleton<RenderMgr>.Get().SetupCamera(cam);
		};
		CommonEffect.MainCameraToggleHandler = ToggleMainCamera;
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneTaskLoadBegin>(Callback_SceneTaskLoadBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneTaskLoadEnd>(Callback_SceneTaskLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneLoadBegin>(Callback_SceneLoadBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneLoadEnd>(Callback_SceneLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__ModeChangeRequest>(Callback_WorldModeChangeRequest);
		FN_PreRenderNotify.onRenderCamera = null;
	}

	private void Update()
	{
		if (_currentTask != null || _loadingTask.Count == 0)
		{
			return;
		}
		WorldSceneTask worldSceneTask = _loadingTask.get_Item(0);
		if (worldSceneTask.load)
		{
			worldSceneTask.Load(LoadSceneMode.Single);
			if (worldSceneTask.taskID != -1)
			{
				_loadingTask.RemoveAt(0);
				_currentTask = worldSceneTask;
			}
			return;
		}
		World world = GetWorld(worldSceneTask.worldID);
		if (world != null)
		{
			worldSceneTask.stagedWorld = world;
			_loadingTask.RemoveAt(0);
			_currentTask = worldSceneTask;
			_worldPool.Remove(world);
			GameMain.RunTask(Task_UnloadWorld());
		}
	}

	public void ReplaceActiveArtScene(string sceneName)
	{
		if (_currentWorld != null)
		{
			ArtScene activeArtScene = _currentWorld.ActiveArtScene;
			if (activeArtScene != null)
			{
				activeArtScene.mainCamera.transform.parent = null;
				SceneManager.MoveGameObjectToScene(activeArtScene.mainCamera.gameObject, activeArtScene.scene);
				activeArtScene.Activate(value: false);
				SceneManager.UnloadSceneAsync(activeArtScene.scene);
			}
			int activeArtSceneIndex = _currentWorld.ActiveArtSceneIndex;
			_currentWorld.artScenes[activeArtSceneIndex] = World.CreateArtScene(_currentWorld, sceneName);
			_currentWorld.artScenes[activeArtSceneIndex].Activate(value: true);
		}
	}

	public void DeactivateActiveArtScene()
	{
		_currentWorld?.ActiveArtScene?.Activate(value: false);
	}

	public void SetMainCameraEnable(bool in_enable)
	{
		_mainCameraDisableCounter += ((!in_enable) ? 1 : (-1));
		Camera currentWorldActiveMainCamera = CurrentWorldActiveMainCamera;
		if (!(currentWorldActiveMainCamera != null))
		{
			return;
		}
		if (_mainCameraDisableCounter > 0)
		{
			if (currentWorldActiveMainCamera.gameObject.activeSelf)
			{
				currentWorldActiveMainCamera.gameObject.SetActive(value: false);
			}
		}
		else if (!currentWorldActiveMainCamera.gameObject.activeSelf)
		{
			currentWorldActiveMainCamera.gameObject.SetActive(value: true);
		}
	}

	private void PrepareChangeWorldInTaskLoad(string loadingTex, Action cb)
	{
		_quitType = ((_currentWorld != null && _currentWorld.data != null) ? _currentWorld.data.quitType : 0);
		MonoSingleton<VGMain>.Get().DoTransition(enable: true, _quitType, loadingTex, () =>
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().StopBGM();
				MonoSingleton<WwiseAudioMgr>.Get().SetState("GameRate", "Normal");
			}
			Singleton<SignalManager>.Get().Find<Signal_World__LoadBegin>()?.Invoke(_currentTask.stagedWorld.data.ID);
			Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: false);
			if (!string.IsNullOrEmpty(_mgrScene))
			{
				_currentWorld?.Deactivate();
				_currentWorld = null;
				Singleton<GameSceneManager>.Get().UnloadScene(_mgrScene, (string _) =>
				{
					MonoSingleton<EffectMgr>.Get().ClearCache();
					MonoSingleton<ModelMgr>.Get().ClearCache();
					cb?.Invoke();
				});
				_mgrScene = null;
			}
			else
			{
				MonoSingleton<EffectMgr>.Get().ClearCache();
				MonoSingleton<ModelMgr>.Get().ClearCache();
				cb?.Invoke();
			}
		});
	}

	private void ChangeWorldInTaskLoad(Action cb)
	{
		_mainCameraDisableCounter = 0;
		_currentWorld = _currentTask.stagedWorld;
		_worldPool.Remove(_currentWorld);
		_worldPool.Insert(0, _currentWorld);
		WorldType type = (WorldType)_currentTask.stagedWorld.data.type;
		_mgrScene = type.ToString() + "main";
		Singleton<GameSceneManager>.Get().LoadScene(_mgrScene, LoadSceneMode.Additive, sync: false, (Scene scene) =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: true);
			Singleton<SignalManager>.Get().Find<Signal_World__LoadEnd>()?.Invoke(_currentTask.stagedWorld.data.ID, _currentTask.initParam);
			MonoSingleton<VGMain>.Get().DoTransition(enable: false, _quitType, "", () =>
			{
				_currentTask = null;
				cb?.Invoke();
			});
		});
	}

	private World GetWorld(int id)
	{
		World result = null;
		for (int i = 0; i < _worldPool.Count; i++)
		{
			if (_worldPool.get_Item(i).data.ID == id)
			{
				result = _worldPool.get_Item(i);
				break;
			}
		}
		return result;
	}

	private IEnumerator Task_ChangeWorldMode(WorldMode mode, WorldChangeMode changeMode)
	{
		yield return new WaitForSeconds(0.2f);
		AddWorldSwitchEffect(0.5f);
		yield return new WaitForSeconds(0.2f);
		_currentWorld?.ChangeWorldMode(mode, changeMode);
		_changeWorldModeTask = null;
	}

	private IEnumerator Task_UnloadWorld()
	{
		GameData_World worldData = _currentTask.stagedWorld.data;
		if (!string.IsNullOrEmpty(worldData.mainScene[0]))
		{
			yield return SceneManager.UnloadSceneAsync(worldData.mainScene[0]);
		}
		if (!string.IsNullOrEmpty(worldData.mainScene[1]))
		{
			yield return SceneManager.UnloadSceneAsync(worldData.mainScene[1]);
		}
		if (MonoSingleton<VGMain>.Valid())
		{
			MonoSingleton<VGMain>.Get().ClearGameScene();
		}
		MonoSingleton<VGMain>.Get().Purge(unloadUnusedResources: false, () =>
		{
			_currentTask = null;
		});
	}

	private void Callback_SceneTaskLoadBegin(int id)
	{
		if (_currentTask != null && _currentTask.taskID == id && _currentTask.initParam != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_SceneTaskSetFence>()?.Invoke(value: true);
			string loadingTex = _currentTask.stagedWorld.data.loadingTex;
			PrepareChangeWorldInTaskLoad(loadingTex, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_SceneTaskSetFence>()?.Invoke(value: false);
			});
		}
	}

	private void Callback_SceneTaskLoadEnd(int id)
	{
		if (_currentTask == null || _currentTask.taskID != id)
		{
			return;
		}
		_worldPool.Add(_currentTask.stagedWorld);
		if (_currentTask.initParam == null)
		{
			return;
		}
		ChangeWorldInTaskLoad(() =>
		{
			if (_worldPool.Count == 2)
			{
				UnloadWorld(_worldPool.get_Item(1).data.ID);
			}
		});
	}

	private void Callback_SceneLoadBegin(string sceneName, LoadSceneMode mode)
	{
		if (mode == LoadSceneMode.Single)
		{
			_worldPool.Clear();
		}
	}

	private void Callback_SceneLoadEnd(string sceneName)
	{
		_currentTask?.stagedWorld.LoadScene(sceneName);
	}

	private void Callback_WorldModeChangeRequest(WorldMode mode, WorldChangeMode changeMode, bool immediate)
	{
		if (immediate)
		{
			_currentWorld?.ChangeWorldMode(mode, changeMode);
			return;
		}
		if (_changeWorldModeTask != null)
		{
			GameMain.StopTask(_changeWorldModeTask);
		}
		_changeWorldModeTask = GameMain.RunTask(Task_ChangeWorldMode(mode, changeMode));
	}
}
