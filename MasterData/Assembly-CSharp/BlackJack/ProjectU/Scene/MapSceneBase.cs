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

public class MapSceneBase(string p1) : MapSceneTaskBase(p1)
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

	protected override bool OnStart(object p1, Action<bool> p2)
	{
		AnalyzeIntent(p1);
		Singleton<BattleSceneManager>.CreateInstance();
		Singleton<BattleSceneGridManager>.CreateInstance();
		return StartUpdatePipeLine();
	}

	protected virtual void AnalyzeIntent(object p1)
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

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase p1)
	{
		PreloadSceneResource();
		base.StartLoadStaticRes(p1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.InitLayerStateOnLoadAllResCompleted(p1);
		if (m_layerArray.Length != 0)
		{
			m_mainBattleLayer = m_layerArray[0] as UnitySceneLayer;
			if (m_mainBattleLayer == null)
			{
				Debug.LogError("战斗场景地图加载失败");
			}
		}
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		InitializeVirtualCameraComponent();
		InitializeSceneActorComponent();
		InitializeSceneGridComponent();
		InitializeSceneEffectComponent();
		InitializeFogOfWarComponent();
		InitializeSceneSceneContainer();
		base.UpdateView(p1);
	}

	protected override void PostUpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.PostUpdateView(p1);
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

	protected virtual void ResetBeforeChangeScene(bool p1 = false)
	{
		if (SceneFogOfWarHandler != null)
		{
			SceneFogOfWarHandler.UnInitialize();
			SceneFogOfWarHandler = null;
		}
	}

	public void ToggleScene(MapType p1, bool p2 = false)
	{
		if (!p2 && m_currentScene == p1)
		{
			return;
		}
		Singleton<BattleSceneEffectManager>.Instance.ToggleSceneEffect(p1);
		Singleton<BattleSceneGridManager>.Instance.AbsolutelyShowOrHideGridEffect(p1 == MapType.E_MAIN);
		foreach (KeyValuePair<MapType, List<GameObject>> item in m_mapObjectDic)
		{
			bool p3 = item.Key == p1;
			foreach (GameObject item2 in item.Value)
			{
				item2.SetActiveSafely(p3);
			}
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[(uint)p1] as UnitySceneLayer;
		if (unitySceneLayer != null)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
		}
		if (LightProbes[(uint)p1] != null)
		{
			LightProbes[(uint)p1]._0024YOb();
		}
		else
		{
			LightProbeBaker._0024ZOb();
		}
		Singleton<EventManager>.Instance._0024BOb(EventID.Change_BattleScene, p1);
		m_currentScene = p1;
	}

	public Transform GetSceneActorRootTransform()
	{
		return m_sceneActorRootTransform;
	}

	protected virtual void InitializeVirtualCameraComponent()
	{
		SceneOverlay = m_mainBattleLayer.LayerCamera.gameObject.GetOrAddComponent<BattleSceneOverlay>();
		string objName = "CinemachineCamera";
		GameObject gameObject = m_mainBattleLayer.UnitySceneRootObjs.Find((GameObject p1) => p1.name == objName);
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
		GameObject p = m_mainBattleLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "DecalsRoot");
		GameObject gameObject = m_mainBattleLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "DynamicGridRoot");
		if (gameObject == null)
		{
			gameObject = CreateGameObject("DynamicGridRoot");
		}
		UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(gameObject, m_mainBattleLayer.Scene);
		if (SceneOverlay != null && !string.IsNullOrEmpty(SceneOverlay.m_gridMatPathOfDangerRange))
		{
			ConstDefine.GridMatPathOfDangerRange = SceneOverlay.m_gridMatPathOfDangerRange;
		}
		Singleton<BattleSceneGridManager>.Instance.Initialize(p, gameObject);
	}

	protected void InitializeSceneEffectComponent()
	{
		if (SceneEffectRoot == null)
		{
			SceneEffectRoot = CreateGameObject("SceneEffectRoot", p2: true);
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
			if (m_mainBattleLayer.UnitySceneRootObjs.Find((GameObject p1) => p1.name == "SceneObjContainer") == null)
			{
				m_mainBattleLayer.UnitySceneRootObjs.Add(m_sceneObjContainer.gameObject);
			}
		}
	}

	protected virtual void PreloadSceneResource()
	{
	}

	protected GameObject CreateGameObject(string p1, bool p2 = false)
	{
		GameObject gameObject = new GameObject(p1);
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		m_mainBattleLayer.UnitySceneRootObjs.Add(gameObject);
		if (!p2)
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

	protected void CollectSceneObject(MapType p1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[(uint)p1] as UnitySceneLayer;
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
						unitySceneRootObj.SetActiveSafely(p2: true);
						SceneFogOfWarHandler = new SceneFogOfWarHandler();
						BJCustomRender component2 = unitySceneRootObj.GetComponent<BJCustomRender>();
						if (component2 != null)
						{
							component2.enabled = false;
						}
					}
				}
				if (p1 == MapType.E_MAIN && BJCustomShadow == null && unitySceneRootObj.name.Equals("Light"))
				{
					BJCustomShadow = unitySceneRootObj.GetComponentInChildren<BJCustomShadow>();
					if (BJCustomShadow != null)
					{
						BJCustomShadow.Init();
					}
				}
				if (SceneEclipses[(uint)p1] == null)
				{
					BattleSceneEclipse component3 = unitySceneRootObj.GetComponent<BattleSceneEclipse>();
					if (component3 != null)
					{
						SceneEclipses[(uint)p1] = component3;
					}
				}
				if (LightProbes[(uint)p1] == null)
				{
					if (p1 == MapType.E_MAIN)
					{
						if (unitySceneRootObj.name.Equals("LightProbeBaker"))
						{
							LightProbeBaker component4 = unitySceneRootObj.GetComponent<LightProbeBaker>();
							if (component4 != null)
							{
								LightProbes[(uint)p1] = component4;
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
								LightProbes[(uint)p1] = component5;
							}
						}
					}
				}
				if (!m_mapObjectDic.ContainsKey(p1))
				{
					m_mapObjectDic.set_Item(p1, new List<GameObject>());
				}
				m_mapObjectDic.get_Item(p1).Add(unitySceneRootObj);
			}
		}
		if (p1 != MapType.E_MAIN)
		{
			return;
		}
		if (SceneFogOfWarHandler != null && fogOfWarPass != null)
		{
			SceneFogOfWarHandler.Initialize(fogOfWarPass, m_mainCamera, Singleton<BattleSceneManager>.Instance.BattleMapInfo.Width, Singleton<BattleSceneManager>.Instance.BattleMapInfo.Height);
			SceneFogOfWarHandler.ShowOrHideFogOfWar(BattleStaticVar.HasPveWarFog);
			if (BattleStaticVar.HasPveWarFog)
			{
				SceneFogOfWarHandler.UpdateFogOfWar(Singleton<BattleManager>.Instance.mainBattle._0024Led(), p2: true);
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

	public virtual void ChangeSceneByIndex(int p1, Action p2 = null, bool p3 = false)
	{
	}

	public void UpdateSceneObjState(List<BattleSceneObjectInfo> p1, bool p2 = true)
	{
		if (m_sceneObjContainer == null || p1.IsNullOrEmpty())
		{
			return;
		}
		if (p2)
		{
			foreach (SceneObj sceneObj2 in m_sceneObjContainer.sceneObjList)
			{
				sceneObj2.ResetState();
			}
		}
		foreach (BattleSceneObjectInfo item in p1)
		{
			SceneObj sceneObj = GetSceneObj(item.ID);
			if (sceneObj != null)
			{
				sceneObj.view.SetActiveSafely(p2: true);
				Vector3 p3 = new Vector3(item.PosX, item.PosY, item.PosZ);
				Vector3 p4 = new Vector3(item.DirX, item.DirY, item.DirZ);
				Vector3 p5 = Vector3.one * item.Scale;
				sceneObj.UpdateState(p3, p4, p5);
			}
		}
	}

	public SceneObj GetSceneObj(int p1)
	{
		if (m_sceneObjContainer != null)
		{
			for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
			{
				if (m_sceneObjContainer.sceneObjList.get_Item(i).id == p1)
				{
					return m_sceneObjContainer.sceneObjList.get_Item(i);
				}
			}
		}
		return null;
	}

	public GameObject GetSceneObj(string p1)
	{
		if (m_sceneObjContainer != null)
		{
			for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
			{
				SceneObjView view = m_sceneObjContainer.sceneObjList.get_Item(i).view;
				if (view != null && view.name == p1)
				{
					return view.gameObject;
				}
			}
		}
		return null;
	}

	public void SetSceneObjActive(bool p1)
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
			if (p1)
			{
				if (sceneObj.isActive)
				{
					sceneObj.view.SetActive(p1: true);
				}
			}
			else
			{
				sceneObj.view.SetActive(p1: false);
			}
		}
	}

	public void SetSceneObjActive(int p1, bool p2)
	{
		if (!(m_sceneObjContainer != null))
		{
			return;
		}
		for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
		{
			SceneObj sceneObj = m_sceneObjContainer.sceneObjList.get_Item(i);
			if (sceneObj.view != null && sceneObj.id == p1)
			{
				sceneObj.view.SetActive(p2);
				sceneObj.isActive = p2;
			}
		}
	}

	public void SetSceneObjPostion(int p1, Vector3 p2)
	{
		if (!(m_sceneObjContainer != null))
		{
			return;
		}
		for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
		{
			SceneObj sceneObj = m_sceneObjContainer.sceneObjList.get_Item(i);
			if (sceneObj.view != null && sceneObj.id == p1)
			{
				sceneObj.view.transform.position = p2;
			}
		}
	}

	public void SetSceneObjRotation(int p1, Vector3 p2)
	{
		if (!(m_sceneObjContainer != null))
		{
			return;
		}
		for (int i = 0; i < m_sceneObjContainer.sceneObjList.Count; i++)
		{
			SceneObj sceneObj = m_sceneObjContainer.sceneObjList.get_Item(i);
			if (sceneObj.view != null && sceneObj.id == p1)
			{
				sceneObj.view.transform.eulerAngles = p2;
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
		UpdateSceneObjState(BattleSceneInfo.SceneObjectList, p2: false);
	}

	public void LoadSceneObjs(List<BattleSceneObjectInfo> p1 = null)
	{
		if (p1 == null)
		{
			p1 = ((BattleSceneInfo != null) ? BattleSceneInfo.SceneObjectList : null);
		}
		if (!p1.IsNullOrEmpty())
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
				foreach (BattleSceneObjectInfo item in p1)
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
