using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using EZ_Pooling;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.Scene;

public class MapSceneBase(string _1) : MapSceneTaskBase(_1)
{
	protected Transform m_sceneActorRootTransform;

	protected Camera m_mainCamera;

	protected UnitySceneLayer m_mainBattleLayer;

	public MapType m_currentScene;

	protected readonly Dictionary<MapType, List<GameObject>> m_mapObjectDic = new Dictionary<MapType, List<GameObject>>();

	public BattleSceneEclipse[] SceneEclipses = new BattleSceneEclipse[2];

	public LightProbeBaker[] LightProbes = new LightProbeBaker[2];

	private SceneObjContainer m_sceneObjContainer;

	public const string mcsLightProbeBakerName = "LightProbeBaker";

	protected GameObject m_sceneActorRoot;

	protected LayerDesc[] m_layerDescs = new LayerDesc[0];

	public bool IsMultiScene
	{
		get
		{
			if (BattleSceneInfo != null)
			{
				return BattleSceneInfo.Maps.Count > 1;
			}
			return false;
		}
	}

	protected ConfigDataBattleSceneInfo BattleSceneInfo { get; set; }

	protected ConfigDataBattleMapInfo BattleMapInfo { get; set; }

	protected ProjectUPlayerContext PlayerContext => (ProjectUPlayerContext)GameManager.Instance.PlayerContext;

	public BattleSceneOverlay SceneOverlay { get; private set; }

	public SceneFogOfWarHandler SceneFogOfWarHandler { get; private set; }

	public NewCharacterPass NewCharacterPass { get; private set; }

	public BJCustomRender BJCustomRender { get; private set; }

	public BJCustomShadow BJCustomShadow { get; private set; }

	public GameObject SceneEffectRoot { get; private set; }

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		AnalyzeIntent(_1);
		Singleton<BattleSceneManager>.CreateInstance();
		Singleton<BattleSceneGridManager>.CreateInstance();
		return StartUpdatePipeLine();
	}

	protected virtual void AnalyzeIntent(object _1)
	{
	}

	protected override void OnStop()
	{
		MonoSingleton<BattleSceneCameraManager>.Instance.Clear();
		Singleton<BattleSceneGridManager>.DestroyInstance();
		MonoSingleton<TimelineManager>.DestroyInstance();
		if (BattleSceneActorManager.Instance != null)
		{
			BattleSceneActorManager.Instance.Clear();
		}
		if (BattleActorInfoManager.Instance != null)
		{
			BattleActorInfoManager.Instance.Clear();
		}
		if (MonoSingleton<CharacterPrefabPoolManager>.HasInstance())
		{
			MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanAllPool();
		}
		Singleton<LoaderManager>.Instance.Clear();
		if (Singleton<BattleResourceScheduler>.HasInstance)
		{
			Singleton<BattleResourceScheduler>.Instance.Clear();
			Singleton<BattleResourceScheduler>.DestroyInstance();
		}
		MonoSingleton<CharacterResourceManager>.Instance.RemoveAllCharacter();
		Singleton<EZ_PoolManager>.DestroyInstance();
		AssetUtility.Clear();
		Singleton<ClassPoolManager>.Instance.Clear();
		Singleton<BattleSceneManager>.DestroyInstance();
		if (SceneFogOfWarHandler != null)
		{
			SceneFogOfWarHandler.UnInitialize();
			SceneFogOfWarHandler = null;
		}
		if (NewCharacterPass != null)
		{
			NewCharacterPass = null;
		}
		if (BJCustomRender != null)
		{
			BJCustomRender.UnInit();
			BJCustomRender = null;
		}
		if (BJCustomShadow != null)
		{
			BJCustomShadow.UnInit();
			BJCustomShadow = null;
		}
		if (ResourceManager.Instance != null)
		{
			ResourceManager.Instance.UnloadAllBundle("BattleSceneBase.OnStop");
			ResourceManager.Instance.UnloadUnusedResourceAll();
		}
		base.OnStop();
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase _1)
	{
		PreloadSceneResource();
		base.StartLoadStaticRes(_1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		base.InitLayerStateOnLoadAllResCompleted(_1);
		if (m_layerArray.Length != 0)
		{
			m_mainBattleLayer = m_layerArray[0] as UnitySceneLayer;
			if (m_mainBattleLayer == null)
			{
				Debug.LogError("战斗场景地图加载失败");
			}
		}
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		InitializeVirtualCameraComponent();
		InitializeSceneActorComponent();
		InitializeSceneGridComponent();
		InitializeSceneEffectComponent();
		InitializeFogOfWarComponent();
		InitializeSceneSceneContainer();
		base.UpdateView(_1);
	}

	protected override void PostUpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		base.PostUpdateView(_1);
		if (ResourceManager.Instance != null)
		{
			ResourceManager.Instance.UnloadAllBundle("BattleSceneBase.PostUpdateView");
			ResourceManager.Instance.UnloadUnusedResourceAll();
		}
	}

	protected override void OnTick()
	{
		Singleton<BattleSceneGridManager>.Instance.Tick();
		Singleton<BattleSceneEffectManager>.Instance.Tick();
		if (SceneFogOfWarHandler != null)
		{
			SceneFogOfWarHandler.Tick();
		}
		base.OnTick();
	}

	protected virtual void ResetBeforeChangeScene(bool _1 = false)
	{
		if (SceneFogOfWarHandler != null)
		{
			SceneFogOfWarHandler.UnInitialize();
			SceneFogOfWarHandler = null;
		}
	}

	public void ToggleScene(MapType _1, bool _1 = false)
	{
		if (!_1 && m_currentScene == _1)
		{
			return;
		}
		Singleton<BattleSceneEffectManager>.Instance.ToggleSceneEffect(_1);
		Singleton<BattleSceneGridManager>.Instance.AbsolutelyShowOrHideGridEffect(_1 == MapType.E_MAIN);
		foreach (KeyValuePair<MapType, List<GameObject>> item in m_mapObjectDic)
		{
			bool flag = item.Key == _1;
			foreach (GameObject item2 in item.Value)
			{
				item2.SetActiveSafely(flag);
			}
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[(uint)_1] as UnitySceneLayer;
		if (unitySceneLayer != null)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
		}
		if (LightProbes[(uint)_1] != null)
		{
			LightProbes[(uint)_1]._0024pob();
		}
		else
		{
			LightProbeBaker._0024qob();
		}
		Singleton<EventManager>.Instance._0024sNb(EventID.Change_BattleScene, _1);
		m_currentScene = _1;
	}

	public Transform GetSceneActorRootTransform()
	{
		return m_sceneActorRootTransform;
	}

	protected virtual void InitializeVirtualCameraComponent()
	{
		SceneOverlay = m_mainBattleLayer.LayerCamera.gameObject.GetOrAddComponent<BattleSceneOverlay>();
		string objName = "CinemachineCamera";
		GameObject gameObject = m_mainBattleLayer.UnitySceneRootObjs.Find((GameObject gameObject3) => gameObject3.name == objName);
		if (gameObject == null)
		{
			GameObject gameObject2 = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/Scenes/CommonPrefab_ABS/CinemachineCameraPrefab.prefab") as GameObject;
			if (gameObject2 == null)
			{
				Debug.LogError("加载摄像机预制失败！");
				return;
			}
			gameObject = GameObjectInstanteUtil.Instantiate(gameObject2);
			gameObject.name = objName;
			UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(gameObject, m_mainBattleLayer.Scene);
		}
		if (!MonoSingleton<BattleSceneCameraManager>.Instance.Initialize(gameObject))
		{
			throw new NullReferenceException("Initialize Cinemachine Manager Error.");
		}
		if (!MonoSingleton<VirtualCameraShake>.HasInstance())
		{
			MonoSingleton<VirtualCameraShake>.CreateInstance();
		}
	}

	protected void InitializeSceneActorComponent()
	{
		if (m_sceneActorRoot == null)
		{
			m_sceneActorRoot = CreateGameObject("SceneActorRoot");
			BattleSceneActorManager.CreateBattleSceneManager(m_sceneActorRoot);
			m_sceneActorRootTransform = m_sceneActorRoot.transform;
		}
		else
		{
			m_mainBattleLayer.UnitySceneRootObjs.Add(m_sceneActorRoot);
		}
		UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(m_sceneActorRoot, m_mainBattleLayer.Scene);
	}

	protected void InitializeSceneGridComponent()
	{
		GameObject gameObject = m_mainBattleLayer.UnitySceneRootObjs.Find((GameObject gameObject3) => gameObject3.name == "DecalsRoot");
		GameObject gameObject2 = m_mainBattleLayer.UnitySceneRootObjs.Find((GameObject gameObject3) => gameObject3.name == "DynamicGridRoot");
		if (gameObject2 == null)
		{
			gameObject2 = CreateGameObject("DynamicGridRoot");
		}
		UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(gameObject2, m_mainBattleLayer.Scene);
		if (SceneOverlay != null && !string.IsNullOrEmpty(SceneOverlay.m_gridMatPathOfDangerRange))
		{
			ConstDefine.GridMatPathOfDangerRange = SceneOverlay.m_gridMatPathOfDangerRange;
		}
		Singleton<BattleSceneGridManager>.Instance.Initialize(gameObject, gameObject2);
	}

	protected void InitializeSceneEffectComponent()
	{
		if (SceneEffectRoot == null)
		{
			SceneEffectRoot = CreateGameObject("SceneEffectRoot", _1: true);
		}
		else
		{
			m_mainBattleLayer.UnitySceneRootObjs.Add(SceneEffectRoot);
		}
		UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(SceneEffectRoot, m_mainBattleLayer.Scene);
	}

	protected virtual void InitializeFogOfWarComponent()
	{
		if (BattleStaticVar.HasPveWarFog && SceneFogOfWarHandler != null && SceneFogOfWarHandler.FogOfWarPass != null)
		{
			GameObject gameObject = SceneFogOfWarHandler.FogOfWarPass.gameObject;
			if (gameObject != null)
			{
				gameObject.transform.SetAsLastSibling();
			}
		}
	}

	protected virtual void InitializeSceneSceneContainer()
	{
		if (!(m_sceneObjContainer == null) && !(m_sceneObjContainer.gameObject.scene == m_mainBattleLayer.Scene))
		{
			UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(m_sceneObjContainer.gameObject, m_mainBattleLayer.Scene);
			if (m_mainBattleLayer.UnitySceneRootObjs.Find((GameObject gameObject) => gameObject.name == "SceneObjContainer") == null)
			{
				m_mainBattleLayer.UnitySceneRootObjs.Add(m_sceneObjContainer.gameObject);
			}
		}
	}

	protected virtual void PreloadSceneResource()
	{
	}

	protected GameObject CreateGameObject(string _1, bool _1 = false)
	{
		GameObject gameObject = new GameObject(_1);
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		m_mainBattleLayer.UnitySceneRootObjs.Add(gameObject);
		if (!_1)
		{
			return gameObject;
		}
		if (m_mapObjectDic.get_Item(MapType.E_MAIN) == null)
		{
			m_mapObjectDic.set_Item(MapType.E_MAIN, new List<GameObject>());
		}
		m_mapObjectDic.get_Item(MapType.E_MAIN).Add(gameObject);
		return gameObject;
	}

	protected void CollectSceneObject(MapType _1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[(uint)_1] as UnitySceneLayer;
		if (!(unitySceneLayer != null))
		{
			return;
		}
		FogOfWarPass fogOfWarPass = null;
		foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.CompareTag("MainCamera"))
			{
				m_mainCamera = unitySceneRootObj.GetComponent<Camera>();
			}
			else
			{
				if (unitySceneRootObj.name.Equals("CinemachineCamera"))
				{
					continue;
				}
				SceneObjContainer component = unitySceneRootObj.GetComponent<SceneObjContainer>();
				if (component != null)
				{
					if (m_sceneObjContainer == null)
					{
						m_sceneObjContainer = unitySceneRootObj.GetComponent<SceneObjContainer>();
						continue;
					}
					m_sceneObjContainer.sceneObjList.Clear();
					m_sceneObjContainer.sceneObjList.AddRange(component.sceneObjList);
					continue;
				}
				if (SceneFogOfWarHandler == null)
				{
					fogOfWarPass = unitySceneRootObj.GetComponent<FogOfWarPass>();
					if (fogOfWarPass != null)
					{
						unitySceneRootObj.SetActiveSafely(_1: true);
						SceneFogOfWarHandler = new SceneFogOfWarHandler();
						BJCustomRender component2 = unitySceneRootObj.GetComponent<BJCustomRender>();
						if (component2 != null)
						{
							component2.enabled = false;
						}
					}
				}
				if (_1 == MapType.E_MAIN && BJCustomShadow == null && unitySceneRootObj.name.Equals("Light"))
				{
					BJCustomShadow = unitySceneRootObj.GetComponentInChildren<BJCustomShadow>();
					if (BJCustomShadow != null)
					{
						BJCustomShadow.Init();
					}
				}
				if (SceneEclipses[(uint)_1] == null)
				{
					BattleSceneEclipse component3 = unitySceneRootObj.GetComponent<BattleSceneEclipse>();
					if (component3 != null)
					{
						SceneEclipses[(uint)_1] = component3;
					}
				}
				if (LightProbes[(uint)_1] == null)
				{
					if (_1 == MapType.E_MAIN)
					{
						if (unitySceneRootObj.name.Equals("LightProbeBaker"))
						{
							LightProbeBaker component4 = unitySceneRootObj.GetComponent<LightProbeBaker>();
							if (component4 != null)
							{
								LightProbes[(uint)_1] = component4;
							}
						}
					}
					else
					{
						Transform transform = unitySceneRootObj.transform.Find("LightProbeBaker");
						if (transform != null)
						{
							LightProbeBaker component5 = transform.GetComponent<LightProbeBaker>();
							if (component5 != null)
							{
								LightProbes[(uint)_1] = component5;
							}
						}
					}
				}
				if (!m_mapObjectDic.ContainsKey(_1))
				{
					m_mapObjectDic.set_Item(_1, new List<GameObject>());
				}
				m_mapObjectDic.get_Item(_1).Add(unitySceneRootObj);
			}
		}
		if (_1 != MapType.E_MAIN)
		{
			return;
		}
		if (SceneFogOfWarHandler != null && fogOfWarPass != null)
		{
			SceneFogOfWarHandler.Initialize(fogOfWarPass, m_mainCamera, Singleton<BattleSceneManager>.Instance.BattleMapInfo.Width, Singleton<BattleSceneManager>.Instance.BattleMapInfo.Height);
			SceneFogOfWarHandler.ShowOrHideFogOfWar(BattleStaticVar.HasPveWarFog);
			if (BattleStaticVar.HasPveWarFog)
			{
				SceneFogOfWarHandler.UpdateFogOfWar(Singleton<BattleManager>.Instance.mainBattle._0024HYC(), _1: true);
			}
		}
		if (m_newCharacterManager == null)
		{
			m_newCharacterManager = new NewCharacterManager();
			m_newCharacterManager.Init(null, m_mainCamera);
		}
		PostProcessLayer postProcessLayer = ((m_mainCamera != null) ? m_mainCamera.GetComponent<PostProcessLayer>() : null);
		if (SceneFogOfWarHandler != null || NewCharacterPass != null || Singleton<QualityManager>.Instance.FSR || (postProcessLayer != null && postProcessLayer.ehf != null && postProcessLayer.ehf.NeedEHF))
		{
			Camera camera = m_mainCamera ?? Camera.main;
			BJCustomRender = camera.gameObject.GetOrAddComponent<BJCustomRender>();
			BJCustomRender.NeedFogOfWar = SceneFogOfWarHandler != null;
			BJCustomRender.NeedNewCharacterDraw = NewCharacterPass != null;
			BJCustomRender.Init(camera);
		}
	}

	public virtual void ChangeSceneByIndex(int _1, Action _1 = null, bool _1 = false)
	{
	}

	public void UpdateSceneObjState(List<BattleSceneObjectInfo> _1, bool _1 = true)
	{
		if (m_sceneObjContainer == null || _1.IsNullOrEmpty())
		{
			return;
		}
		if (_1)
		{
			foreach (SceneObj sceneObj2 in m_sceneObjContainer.sceneObjList)
			{
				sceneObj2.ResetState();
			}
		}
		foreach (BattleSceneObjectInfo item in _1)
		{
			SceneObj sceneObj = GetSceneObj(item.ID);
			if (sceneObj != null)
			{
				sceneObj.view.SetActiveSafely(_1: true);
				Vector3 vector = new Vector3(item.PosX, item.PosY, item.PosZ);
				Vector3 vector2 = new Vector3(item.DirX, item.DirY, item.DirZ);
				Vector3 vector3 = Vector3.one * item.Scale;
				sceneObj.UpdateState(vector, vector2, vector3);
			}
		}
	}

	public SceneObj GetSceneObj(int _1)
	{
		if (m_sceneObjContainer != null)
		{
			for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
			{
				if (m_sceneObjContainer.sceneObjList.get_Item(i).id == _1)
				{
					return m_sceneObjContainer.sceneObjList.get_Item(i);
				}
			}
		}
		return null;
	}

	public GameObject GetSceneObj(string _1)
	{
		if (m_sceneObjContainer != null)
		{
			for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
			{
				SceneObjView view = m_sceneObjContainer.sceneObjList.get_Item(i).view;
				if (view != null && view.name == _1)
				{
					return view.gameObject;
				}
			}
		}
		return null;
	}

	public void SetSceneObjActive(bool _1)
	{
		if (!(m_sceneObjContainer != null))
		{
			return;
		}
		for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
		{
			SceneObj sceneObj = m_sceneObjContainer.sceneObjList.get_Item(i);
			if (!(sceneObj.view != null))
			{
				continue;
			}
			if (_1)
			{
				if (sceneObj.isActive)
				{
					sceneObj.view.SetActive(_1: true);
				}
			}
			else
			{
				sceneObj.view.SetActive(_1: false);
			}
		}
	}

	public void SetSceneObjActive(int _1, bool _1)
	{
		if (!(m_sceneObjContainer != null))
		{
			return;
		}
		for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
		{
			SceneObj sceneObj = m_sceneObjContainer.sceneObjList.get_Item(i);
			if (sceneObj.view != null && sceneObj.id == _1)
			{
				sceneObj.view.SetActive(_1);
				sceneObj.isActive = _1;
			}
		}
	}

	public void SetSceneObjPostion(int _1, Vector3 _1)
	{
		if (!(m_sceneObjContainer != null))
		{
			return;
		}
		for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
		{
			SceneObj sceneObj = m_sceneObjContainer.sceneObjList.get_Item(i);
			if (sceneObj.view != null && sceneObj.id == _1)
			{
				sceneObj.view.transform.position = _1;
			}
		}
	}

	public void SetSceneObjRotation(int _1, Vector3 _1)
	{
		if (!(m_sceneObjContainer != null))
		{
			return;
		}
		for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
		{
			SceneObj sceneObj = m_sceneObjContainer.sceneObjList.get_Item(i);
			if (sceneObj.view != null && sceneObj.id == _1)
			{
				sceneObj.view.transform.eulerAngles = _1;
			}
		}
	}

	public void ResetAllSceneObjs()
	{
		ChangeSceneByIndex(0);
		int postProcessIndex = BattleSceneInfo.PostProcessIndex;
		MonoSingleton<BattleSceneCameraManager>.Instance.ChangePostProfileByIndex(postProcessIndex);
		if (m_sceneObjContainer != null)
		{
			for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
			{
				m_sceneObjContainer.sceneObjList.get_Item(i).ResetState();
			}
		}
		UpdateSceneObjState(BattleSceneInfo.SceneObjectList, _1: false);
	}

	public void LoadSceneObjs(List<BattleSceneObjectInfo> _1 = null)
	{
		if (_1 == null)
		{
			_1 = ((BattleSceneInfo != null) ? BattleSceneInfo.SceneObjectList : null);
		}
		if (!_1.IsNullOrEmpty())
		{
			if (m_sceneObjContainer == null)
			{
				GameObject gameObject = CreateGameObject("SceneObjContainer");
				m_sceneObjContainer = gameObject.AddComponent<SceneObjContainer>();
			}
			if (!(m_sceneObjContainer != null))
			{
				return;
			}
			foreach (SceneObj sceneObj2 in m_sceneObjContainer.sceneObjList)
			{
				sceneObj2.Init();
				sceneObj2.ResetState();
			}
			{
				foreach (BattleSceneObjectInfo item in _1)
				{
					SceneObj sceneObj = GetSceneObj(item.ID);
					if (sceneObj == null)
					{
						ConfigDataSceneObjectInfo configDataSceneObjectInfo = ConfigDataLoader.Instance.GetConfigDataSceneObjectInfo(item.SceneObjectID);
						GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(configDataSceneObjectInfo.ResPath), m_sceneObjContainer.transform);
						gameObject2.name = gameObject2.name.Substring(0, gameObject2.name.Length - "(Clone)".Length);
						sceneObj = new SceneObj();
						sceneObj.id = item.ID;
						sceneObj.view = gameObject2.GetOrAddComponent<SceneObjView>();
						sceneObj.Init(new Vector3(item.PosX, item.PosY, item.PosZ), new Vector3(item.DirX, item.DirY, item.DirZ), Vector3.one * item.Scale, gameObject2.activeSelf);
						m_sceneObjContainer.sceneObjList.Add(sceneObj);
					}
					sceneObj.ResetState();
				}
				return;
			}
		}
		if (!(m_sceneObjContainer != null))
		{
			return;
		}
		foreach (SceneObj sceneObj3 in m_sceneObjContainer.sceneObjList)
		{
			sceneObj3.Init();
			sceneObj3.ResetState();
		}
	}
}
