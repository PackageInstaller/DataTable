using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Battle;
using BlackJack.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.Scene;

public class SceneManager : ITickable
{
	private static SceneManager m_instance;

	private TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	private bool m_useOrthographicForUILayer;

	private int m_designScreenWidth;

	private int m_designScreenHeight;

	private int m_trigerWidth2ShrinkScale;

	private int m_trigerHeight2ShrinkScale;

	private Vector3 m_layerOffset;

	private GameObject m_sceneRootGo;

	private GameObject m_unusedLayerRootGo;

	private GameObject m_loadingLayerRootGo;

	private GameObject m_3DSceneRootGo;

	private GameObject m_uiSceneGroup1RootCanvasGo;

	private GameObject m_uiSceneGroup2RootCanvasGo;

	private GameObject m_unusedLayerRootCanvasGo;

	private EventSystem m_eventSystem;

	public Camera m_uiSceneGroup1Camera;

	public Camera m_uiSceneGroup2Camera;

	private Canvas m_uiSceneGroup1RootCanvas;

	private Canvas m_uiSceneGroup2RootCanvas;

	private Canvas m_unusedLayerRootCanvas;

	private CanvasScaler m_uiSceneGroup1RootCanvasScaler;

	private CanvasScaler m_uiSceneGroup2RootCanvasScaler;

	private CanvasScaler m_unusedLayerRootCanvasScaler;

	private GameObject m_3DLayerRootPrefab;

	private GameObject m_uiLayerRootPrefab;

	private Dictionary<string, SceneLayerBase> m_layerDict = new Dictionary<string, SceneLayerBase>();

	private readonly List<SceneLayerBase> m_unusedLayerList = new List<SceneLayerBase>();

	private readonly List<SceneLayerBase> m_loadingLayerList = new List<SceneLayerBase>();

	private readonly List<SceneLayerBase> m_layerStack = new List<SceneLayerBase>();

	private bool m_stackDirty;

	private bool m_is3DLayerBlurActive;

	private LayerRenderSettingDesc m_currRenderSetting;

	private LayerRenderSettingDesc m_defaultRenderSetting;

	private bool m_enableLayerReserve;

	private static string m_sceneRootAssetPath = "SceneRoot";

	private static string m_3DLayerRootAssetPath = "3DLayerRoot";

	private static string m_uiLayerRootAssetPath = "UILayerRoot";

	private static int m_cameraDepthMax = 80;

	private List<int> m_tempList = new List<int>();

	private List<int> m_tempList2 = new List<int>();

	private Dictionary<int, Dictionary<int, bool>> m_sceneRootObjectsVisible = new Dictionary<int, Dictionary<int, bool>>();

	public bool IsSkipSceneLayerAutoManage;

	public static SceneManager Instance => m_instance;

	private SceneManager()
	{
	}

	public static SceneManager CreateSceneManager()
	{
		if (m_instance == null)
		{
			m_instance = new SceneManager();
		}
		return m_instance;
	}

	public bool Initlize(int p1, int p2, int p3, int p4, Vector3 p5, bool p6 = false, bool p7 = false)
	{
		Debug.Log("SceneManager.Initlize start");
		m_designScreenWidth = p1;
		m_designScreenHeight = p2;
		m_trigerWidth2ShrinkScale = p3;
		m_trigerHeight2ShrinkScale = p4;
		m_layerOffset = p5;
		m_useOrthographicForUILayer = p7;
		m_enableLayerReserve = p6;
		if (!CreateSceneRoot())
		{
			Debug.LogError("SceneManager.Initlize CreateSceneRoot fail");
			return false;
		}
		m_uiLayerRootPrefab = Resources.Load<GameObject>(m_uiLayerRootAssetPath);
		m_3DLayerRootPrefab = Resources.Load<GameObject>(m_3DLayerRootAssetPath);
		if (m_uiLayerRootPrefab == null || m_3DLayerRootPrefab == null)
		{
			Debug.LogError("SceneManager.Initlize m_uiLayerRootPrefab == null || m_3DLayerRootPrefab == null");
			return false;
		}
		LayerRenderSettingDesc defaultRenderSetting = GetDefaultRenderSetting();
		if (defaultRenderSetting == null)
		{
			Debug.LogError("SceneManager.Initlize GetDefaultRenderSetting fail");
			return false;
		}
		ApplyRenderSettingAsDefault(defaultRenderSetting);
		return true;
	}

	public void Uninitlize()
	{
		Debug.Log("SceneManager.Uninitlize");
		m_corutineHelper.CancelAll();
		foreach (KeyValuePair<string, SceneLayerBase> item in m_layerDict)
		{
			if (item.Value != null)
			{
				UnityEngine.Object.Destroy(item.Value.gameObject);
			}
		}
		m_layerDict.Clear();
		m_loadingLayerList.Clear();
		m_unusedLayerList.Clear();
		m_layerStack.Clear();
	}

	private bool CreateSceneRoot()
	{
		Debug.Log("SceneManager.CreateSceneRoot start");
		GameObject gameObject = Resources.Load<GameObject>(m_sceneRootAssetPath);
		if (gameObject == null)
		{
			Debug.LogError("SceneManager.CreateSceneRoot fail sceneRootPrefab = null");
			return false;
		}
		m_sceneRootGo = GameObjectInstanteUtil.Instantiate(gameObject);
		if (m_sceneRootGo == null)
		{
			Debug.LogError("SceneManager.CreateSceneRoot fail sceneRootGo = null");
			return false;
		}
		Util.RemoveCloneFromGameObjectName(m_sceneRootGo);
		m_sceneRootGo.transform.localPosition = Vector3.zero;
		m_sceneRootGo.transform.localRotation = Quaternion.identity;
		m_sceneRootGo.transform.localScale = Vector3.one;
		m_eventSystem = m_sceneRootGo.GetComponentInChildren<EventSystem>(includeInactive: true);
		m_3DSceneRootGo = m_sceneRootGo.transform.Find("3DSceneRoot").gameObject;
		m_unusedLayerRootGo = m_sceneRootGo.transform.Find("UnusedLayerRoot").gameObject;
		m_loadingLayerRootGo = m_sceneRootGo.transform.Find("LoadingLayerRoot").gameObject;
		m_uiSceneGroup1RootCanvasGo = m_sceneRootGo.transform.Find("UISceneRoot/UILayerGroupRoot1/Canvas").gameObject;
		m_uiSceneGroup2RootCanvasGo = m_sceneRootGo.transform.Find("UISceneRoot/UILayerGroupRoot2/Canvas").gameObject;
		m_unusedLayerRootCanvasGo = m_sceneRootGo.transform.Find("UnusedLayerRoot/Canvas").gameObject;
		m_uiSceneGroup1Camera = m_sceneRootGo.transform.Find("UISceneRoot/UILayerGroupRoot1").gameObject.GetComponent<Camera>();
		m_uiSceneGroup2Camera = m_sceneRootGo.transform.Find("UISceneRoot/UILayerGroupRoot2").gameObject.GetComponent<Camera>();
		m_uiSceneGroup1RootCanvas = m_uiSceneGroup1RootCanvasGo.GetComponent<Canvas>();
		m_uiSceneGroup2RootCanvas = m_uiSceneGroup2RootCanvasGo.GetComponent<Canvas>();
		m_unusedLayerRootCanvas = m_unusedLayerRootCanvasGo.GetComponent<Canvas>();
		m_uiSceneGroup1RootCanvasScaler = m_uiSceneGroup1RootCanvasGo.GetComponent<CanvasScaler>();
		m_uiSceneGroup2RootCanvasScaler = m_uiSceneGroup2RootCanvasGo.GetComponent<CanvasScaler>();
		m_unusedLayerRootCanvasScaler = m_unusedLayerRootCanvasGo.GetComponent<CanvasScaler>();
		m_uiSceneGroup1RootCanvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		m_uiSceneGroup1RootCanvasScaler.referenceResolution = new Vector2(m_designScreenWidth, m_designScreenHeight);
		if (Screen.width < m_trigerWidth2ShrinkScale || Screen.height < m_trigerHeight2ShrinkScale)
		{
			m_uiSceneGroup1RootCanvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Shrink;
		}
		m_uiSceneGroup2RootCanvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		m_uiSceneGroup2RootCanvasScaler.referenceResolution = new Vector2(m_designScreenWidth, m_designScreenHeight);
		if (Screen.width < m_trigerWidth2ShrinkScale || Screen.height < m_trigerHeight2ShrinkScale)
		{
			m_uiSceneGroup2RootCanvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Shrink;
		}
		m_unusedLayerRootCanvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		m_unusedLayerRootCanvasScaler.referenceResolution = new Vector2(m_designScreenWidth, m_designScreenHeight);
		if (Screen.width < m_trigerWidth2ShrinkScale || Screen.height < m_trigerHeight2ShrinkScale)
		{
			m_unusedLayerRootCanvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Shrink;
		}
		if (m_useOrthographicForUILayer)
		{
			m_sceneRootGo.transform.Find("UISceneRoot/UILayerGroupRoot1").GetComponent<Camera>().orthographic = true;
			m_sceneRootGo.transform.Find("UISceneRoot/UILayerGroupRoot2").GetComponent<Camera>().orthographic = true;
		}
		return true;
	}

	public void CreateLayer(Type p1, string p2, string p3, Action<SceneLayerBase> p4, bool p5 = false)
	{
		if (string.IsNullOrEmpty(p2))
		{
			throw new Exception("CreateLayer need a name");
		}
		if (!m_enableLayerReserve)
		{
			p5 = false;
		}
		SceneLayerBase sceneLayerBase = FindLayerByName(p2);
		if (sceneLayerBase != null)
		{
			if (sceneLayerBase.IsReserve() && sceneLayerBase.State == SceneLayerBase.LayerState.Unused)
			{
				p4(sceneLayerBase);
				return;
			}
			Debug.LogError("CreateLayer oldLayer state error. LayerName:{0},LayerType:{1},respath:{2},IsReserve:{3},LayerState:{4}", p2, p1, p3, sceneLayerBase.IsReserve(), sceneLayerBase.State);
			p4(null);
		}
		else
		{
			if (m_layerDict.ContainsKey(p2))
			{
				throw new Exception($"CreateLayer name conflict {p2}");
			}
			if (p1 == typeof(UISceneLayer))
			{
				CreateUILayer(p2, p3, p4, p5);
			}
			else if (p1 == typeof(ThreeDSceneLayer))
			{
				Create3DLayer(p2, p3, p4, p5);
			}
			else if (p1 == typeof(UnitySceneLayer))
			{
				CreateUnitySceneLayer(p2, p3, p4);
			}
		}
	}

	private void CreateUILayer(string p1, string p2, Action<SceneLayerBase> p3, bool p4 = false)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_uiLayerRootPrefab);
		Util.RemoveCloneFromGameObjectName(gameObject);
		gameObject.name = p1 + "_LayerRoot";
		UISceneLayer layer = gameObject.GetComponent<UISceneLayer>();
		layer.SetName(p1);
		layer.SetReserve(p4);
		m_layerDict.Add(p1, layer);
		if (p2 == null)
		{
			AddLayerToUnused(layer);
			p3(layer);
			return;
		}
		AddLayerToLoading(layer);
		IEnumerator p5 = ResourceManager.Instance.LoadAsset(p2, (string text, GameObject gameObject2) =>
		{
			if (layer.State == SceneLayerBase.LayerState.WaitForFree)
			{
				FreeLayer(layer);
			}
			else
			{
				OnLayerLoadAssetComplete(layer, gameObject2);
				p3((gameObject2 == null) ? null : layer);
			}
		});
		m_corutineHelper.StartCorutine(p5);
	}

	private void Create3DLayer(string p1, string p2, Action<SceneLayerBase> p3, bool p4 = false)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_3DLayerRootPrefab);
		if (gameObject == null)
		{
			Debug.LogError($"CreateUILayer fail to clone m_3DLayerRootPrefab name={p1}");
		}
		Util.RemoveCloneFromGameObjectName(gameObject);
		gameObject.name = p1 + "_LayerRoot";
		ThreeDSceneLayer layer = gameObject.GetComponent<ThreeDSceneLayer>();
		layer.SetName(p1);
		layer.SetReserve(p4);
		m_layerDict.Add(p1, layer);
		AddLayerToLoading(layer);
		IEnumerator p5 = ResourceManager.Instance.LoadAsset(p2, (string text, GameObject gameObject2) =>
		{
			if (layer.State == SceneLayerBase.LayerState.WaitForFree)
			{
				FreeLayer(layer);
			}
			else
			{
				OnLayerLoadAssetComplete(layer, gameObject2);
				p3((gameObject2 == null) ? null : layer);
			}
		});
		m_corutineHelper.StartCorutine(p5);
	}

	private void CreateUnitySceneLayer(string p1, string p2, Action<SceneLayerBase> p3)
	{
		UnityEngine.SceneManagement.Scene? scene2;
		IEnumerator p4 = ResourceManager.Instance.LoadUnityScene(p2, (string text, UnityEngine.SceneManagement.Scene? scene) =>
		{
			if (!scene.HasValue)
			{
				p3(null);
			}
			else
			{
				scene2 = scene;
				GameObject[] rootGameObjects = scene2.Value.GetRootGameObjects();
				if (rootGameObjects == null || rootGameObjects.Length == 0)
				{
					p3(null);
				}
				else
				{
					GameObject gameObject = new GameObject(p1);
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					UnitySceneLayer unitySceneLayer = gameObject.AddComponent<UnitySceneLayer>();
					unitySceneLayer.SetName(p1);
					unitySceneLayer.SetScene(scene2.Value);
					m_layerDict.Add(p1, unitySceneLayer);
					unitySceneLayer.State = SceneLayerBase.LayerState.Unused;
					m_unusedLayerList.Add(unitySceneLayer);
					PushLayer(unitySceneLayer);
					if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() != unitySceneLayer.Scene)
					{
						UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
					}
					p3(unitySceneLayer);
				}
			}
		});
		m_corutineHelper.StartCorutine(p4);
	}

	public void FreeLayer(SceneLayerBase p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.State == SceneLayerBase.LayerState.Loading)
		{
			p1.State = SceneLayerBase.LayerState.WaitForFree;
			return;
		}
		if (p1.State == SceneLayerBase.LayerState.InStack)
		{
			PopLayer(p1);
			if (p1.IsReserve())
			{
				return;
			}
		}
		m_layerDict.Remove(p1.LayerName);
		m_unusedLayerList.Remove(p1);
		m_loadingLayerList.Remove(p1);
		if (p1.GetType() != typeof(UnitySceneLayer))
		{
			UnityEngine.Object.Destroy(p1.gameObject);
			return;
		}
		UnitySceneLayer obj = p1 as UnitySceneLayer;
		UnityEngine.Object.Destroy(obj.gameObject);
		UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(obj.Scene);
	}

	public bool PushLayer(SceneLayerBase p1)
	{
		if (p1.State != SceneLayerBase.LayerState.Unused)
		{
			Debug.LogError($"PushLayer in wrong state layer={p1.name} state={p1.State}");
			return false;
		}
		m_unusedLayerList.Remove(p1);
		m_layerStack.Add(p1);
		p1.State = SceneLayerBase.LayerState.InStack;
		if (p1.GetType() == typeof(UISceneLayer))
		{
			p1.transform.SetParent(m_uiSceneGroup1RootCanvasGo.transform, worldPositionStays: false);
		}
		else if (p1.GetType() == typeof(ThreeDSceneLayer))
		{
			p1.transform.SetParent(m_3DSceneRootGo.transform, worldPositionStays: false);
		}
		else
		{
			_ = p1.GetType() == typeof(UnitySceneLayer);
		}
		if (p1.GetType() != typeof(UnitySceneLayer))
		{
			p1.gameObject.SetActive(value: true);
		}
		m_stackDirty = true;
		return true;
	}

	public void PopLayer(SceneLayerBase p1)
	{
		if (p1.State != SceneLayerBase.LayerState.InStack)
		{
			Debug.LogError($"PopLayer in wrong state layer={p1.name} state={p1.State}");
			return;
		}
		if (p1.GetType() != typeof(UnitySceneLayer))
		{
			p1.gameObject.SetActive(value: false);
		}
		m_layerStack.Remove(p1);
		m_unusedLayerList.Add(p1);
		if (p1.GetType() != typeof(UnitySceneLayer))
		{
			p1.gameObject.transform.SetParent(m_unusedLayerRootCanvasGo.transform, worldPositionStays: false);
		}
		p1.State = SceneLayerBase.LayerState.Unused;
		m_stackDirty = true;
	}

	public void BringLayerToTop(UISceneLayer p1)
	{
		if (p1.State != SceneLayerBase.LayerState.Unused && p1.State != SceneLayerBase.LayerState.InStack)
		{
			Debug.LogError($"PushLayer in wrong state layer={p1.name} state={p1.State}");
			return;
		}
		switch (p1.State)
		{
		case SceneLayerBase.LayerState.InStack:
			m_layerStack.Remove(p1);
			m_layerStack.Add(p1);
			m_stackDirty = true;
			break;
		case SceneLayerBase.LayerState.Unused:
			PushLayer(p1);
			break;
		}
	}

	public void Enable3DLayerBlur(bool p1)
	{
		if (p1 != m_is3DLayerBlurActive)
		{
			m_is3DLayerBlurActive = p1;
			m_stackDirty = true;
		}
	}

	public void SetLayerTransparentMask(List<string> p1, bool p2, float p3 = 0f)
	{
		Debug.LogWarning("[SceneManager]-隐藏当前栈内所有界面");
		foreach (SceneLayerBase item in m_layerStack)
		{
			UISceneLayer uISceneLayer = item as UISceneLayer;
			if (uISceneLayer != null)
			{
				bool flag = p1.Contains(uISceneLayer.LayerName);
				CanvasGroup layerCanvasGroup = uISceneLayer.LayerCanvasGroup;
				if ((!flag & p2) || (flag && !p2))
				{
					layerCanvasGroup.alpha = p3;
					layerCanvasGroup.interactable = false;
					layerCanvasGroup.blocksRaycasts = false;
				}
			}
		}
	}

	public void ClearLayerTransparentMask()
	{
		Debug.LogWarning("[SceneManager]-显示当前栈内所有界面");
		foreach (SceneLayerBase item in m_layerStack)
		{
			UISceneLayer uISceneLayer = item as UISceneLayer;
			if (uISceneLayer != null)
			{
				CanvasGroup layerCanvasGroup = uISceneLayer.LayerCanvasGroup;
				layerCanvasGroup.alpha = 1f;
				layerCanvasGroup.interactable = true;
				layerCanvasGroup.blocksRaycasts = true;
			}
		}
	}

	private void AddLayerToLoading(SceneLayerBase p1)
	{
		if (!(p1.GetType() == typeof(UnitySceneLayer)))
		{
			p1.gameObject.transform.SetParent(m_loadingLayerRootGo.transform, worldPositionStays: false);
			p1.gameObject.transform.localPosition = Vector3.zero;
			p1.gameObject.transform.localScale = Vector3.one;
			p1.gameObject.transform.localRotation = Quaternion.identity;
			p1.gameObject.SetActive(value: false);
			m_loadingLayerList.Add(p1);
			p1.State = SceneLayerBase.LayerState.Loading;
		}
	}

	private void AddLayerToUnused(SceneLayerBase p1)
	{
		if (!(p1.GetType() == typeof(UnitySceneLayer)))
		{
			m_loadingLayerList.Remove(p1);
			m_layerStack.Remove(p1);
			p1.gameObject.transform.SetParent(m_unusedLayerRootCanvasGo.transform, worldPositionStays: false);
			p1.gameObject.transform.localPosition = Vector3.zero;
			p1.gameObject.transform.localScale = Vector3.one;
			p1.gameObject.transform.localRotation = Quaternion.identity;
			p1.gameObject.SetActive(value: false);
			m_unusedLayerList.Add(p1);
			p1.State = SceneLayerBase.LayerState.Unused;
		}
	}

	private void OnLayerLoadAssetComplete(SceneLayerBase p1, GameObject p2)
	{
		if (!(p1.GetType() == typeof(UnitySceneLayer)))
		{
			if (p2 == null)
			{
				Debug.LogError($"CreateUILayer LoadAsset fail name={p1.LayerName}");
				FreeLayer(p1);
				return;
			}
			GameObject go = GameObjectInstanteUtil.Instantiate(p2);
			Util.RemoveCloneFromGameObjectName(go);
			p1.AttachGameObject(go);
			AddLayerToUnused(p1);
		}
	}

	public void Tick()
	{
		m_corutineHelper.Tick();
		UpdateLayerStack();
	}

	private void UpdateLayerStack()
	{
		if (!m_stackDirty)
		{
			return;
		}
		m_stackDirty = false;
		SortLayerStack(m_layerStack);
		bool flag = false;
		int num = m_cameraDepthMax;
		bool flag2 = false;
		bool flag3 = false;
		Vector3 zero = Vector3.zero;
		UnitySceneLayer unitySceneLayer = null;
		bool flag4 = false;
		for (int num2 = m_layerStack.Count - 1; num2 >= 0; num2--)
		{
			SceneLayerBase sceneLayerBase = m_layerStack.get_Item(num2);
			if (sceneLayerBase.GetType() == typeof(UISceneLayer))
			{
				if (!flag)
				{
					sceneLayerBase.gameObject.transform.SetParent(m_uiSceneGroup1RootCanvasGo.transform, worldPositionStays: false);
					sceneLayerBase.gameObject.transform.localPosition = Vector3.zero;
					sceneLayerBase.gameObject.transform.localScale = Vector3.one;
					sceneLayerBase.gameObject.transform.SetAsFirstSibling();
					sceneLayerBase.LayerCamera.depth = ((!flag2) ? ((float)num) : sceneLayerBase.LayerCamera.depth);
					flag2 = true;
				}
				else
				{
					if (!m_uiSceneGroup2RootCanvasGo.activeSelf)
					{
						m_uiSceneGroup2RootCanvasGo.SetActive(value: true);
					}
					flag4 = true;
					sceneLayerBase.gameObject.transform.SetParent(m_uiSceneGroup2RootCanvasGo.transform, worldPositionStays: false);
					sceneLayerBase.gameObject.transform.localPosition = Vector3.zero;
					sceneLayerBase.gameObject.transform.SetAsFirstSibling();
					sceneLayerBase.LayerCamera.depth = ((!flag3) ? ((float)num) : sceneLayerBase.LayerCamera.depth);
					flag3 = true;
				}
			}
			else if (sceneLayerBase.GetType() == typeof(ThreeDSceneLayer))
			{
				sceneLayerBase.gameObject.transform.SetParent(m_3DSceneRootGo.transform, worldPositionStays: false);
				sceneLayerBase.gameObject.transform.localPosition = zero;
				zero += m_layerOffset;
				if (sceneLayerBase.LayerCamera != null)
				{
					sceneLayerBase.LayerCamera.depth = --num;
					num--;
					MonoBehaviour monoBehaviour = sceneLayerBase.LayerCamera.gameObject.GetComponent("UnityStandardAssets.ImageEffects.BlurOptimized") as MonoBehaviour;
					if (monoBehaviour != null)
					{
						monoBehaviour.enabled = m_is3DLayerBlurActive;
					}
				}
				flag = true;
			}
			else
			{
				unitySceneLayer = ((unitySceneLayer == null) ? ((UnitySceneLayer)sceneLayerBase) : unitySceneLayer);
				if (sceneLayerBase.LayerCamera != null)
				{
					sceneLayerBase.LayerCamera.depth = --num;
					num--;
				}
			}
		}
		if (!flag4 && m_uiSceneGroup2RootCanvasGo.activeSelf)
		{
			m_uiSceneGroup2RootCanvasGo.SetActive(value: false);
		}
		bool flag5 = false;
		LayerRenderSettingDesc layerRenderSettingDesc = null;
		for (int num3 = m_layerStack.Count - 1; num3 >= 0; num3--)
		{
			SceneLayerBase sceneLayerBase2 = m_layerStack.get_Item(num3);
			if (!(sceneLayerBase2 is UnitySceneLayer))
			{
				layerRenderSettingDesc = ((layerRenderSettingDesc == null) ? sceneLayerBase2.GetRenderSetting() : layerRenderSettingDesc);
				if (!flag5)
				{
					sceneLayerBase2.gameObject.SetActive(value: true);
				}
				else
				{
					sceneLayerBase2.gameObject.SetActive(value: false);
				}
				if (sceneLayerBase2.IsOpaque() && sceneLayerBase2.IsFullScreen())
				{
					flag5 = true;
				}
			}
		}
		if (layerRenderSettingDesc == null)
		{
			layerRenderSettingDesc = GetDefaultRenderSetting();
		}
		if (unitySceneLayer == null)
		{
			foreach (SceneLayerBase unusedLayer in m_unusedLayerList)
			{
				if (unusedLayer.GetType() == typeof(UnitySceneLayer))
				{
					unitySceneLayer = (UnitySceneLayer)unusedLayer;
					break;
				}
			}
		}
		if (!(unitySceneLayer != null))
		{
			ApplyRenderSettingAsDefault(layerRenderSettingDesc);
		}
		AfterUpdateLayerStack();
	}

	private void AfterUpdateLayerStack()
	{
		if (Singleton<BattleManager>.HasInstance || IsSkipSceneLayerAutoManage)
		{
			return;
		}
		UnitySceneLayer unitySceneLayer = null;
		m_tempList.Clear();
		for (int num = m_layerStack.Count - 1; num >= 0; num--)
		{
			SceneLayerBase sceneLayerBase = m_layerStack.get_Item(num);
			if (sceneLayerBase is UnitySceneLayer)
			{
				UnitySceneLayer unitySceneLayer2 = sceneLayerBase as UnitySceneLayer;
				int hashCode = unitySceneLayer2.Scene.GetHashCode();
				bool flag = IsSceneLayerAnyRootActive(unitySceneLayer2);
				m_tempList.Add(hashCode);
				if (unitySceneLayer == null)
				{
					unitySceneLayer = unitySceneLayer2;
					ShowSceneRootObjects(unitySceneLayer2);
				}
				else if (flag)
				{
					HideSceneRootObjects(unitySceneLayer2);
				}
			}
		}
		foreach (SceneLayerBase unusedLayer in m_unusedLayerList)
		{
			if (unusedLayer is UnitySceneLayer)
			{
				UnitySceneLayer unitySceneLayer3 = unusedLayer as UnitySceneLayer;
				int hashCode2 = unitySceneLayer3.Scene.GetHashCode();
				bool flag2 = IsSceneLayerAnyRootActive(unitySceneLayer3);
				m_tempList.Add(hashCode2);
				if (flag2)
				{
					HideSceneRootObjects(unitySceneLayer3);
				}
			}
		}
		m_tempList2.Clear();
		m_tempList2.AddRange(m_sceneRootObjectsVisible.Keys);
		foreach (int item in m_tempList2)
		{
			if (!m_tempList.Contains(item))
			{
				m_sceneRootObjectsVisible.Remove(item);
			}
		}
	}

	private void SortLayerStack(List<SceneLayerBase> p1)
	{
		for (int i = 1; i < p1.Count; i++)
		{
			int num = i;
			SceneLayerBase sceneLayerBase = p1.get_Item(i);
			while (num > 0 && sceneLayerBase.IsLowPriorityThan(p1.get_Item(num - 1)))
			{
				p1.set_Item(num, p1.get_Item(num - 1));
				num--;
			}
			p1.set_Item(num, sceneLayerBase);
		}
	}

	private LayerRenderSettingDesc GetDefaultRenderSetting()
	{
		if (m_defaultRenderSetting != null)
		{
			return m_defaultRenderSetting;
		}
		LayerRenderSettingDesc componentInChildren = m_sceneRootGo.GetComponentInChildren<LayerRenderSettingDesc>(includeInactive: true);
		m_defaultRenderSetting = componentInChildren;
		return m_defaultRenderSetting;
	}

	private void ApplyRenderSettingAsDefault(LayerRenderSettingDesc p1)
	{
		if (!(m_currRenderSetting == p1))
		{
			m_currRenderSetting = p1;
			ApplyRenderSettingImp(m_currRenderSetting);
		}
	}

	public void ApplyDefaultRenderSetting()
	{
		ApplyRenderSettingImp(m_currRenderSetting);
	}

	public void ApplyOverlayRenderSetting(LayerRenderSettingDesc p1)
	{
		ApplyRenderSettingImp(p1);
	}

	public LayerRenderSettingDesc GetCurrRenderSetting()
	{
		return m_currRenderSetting;
	}

	private void ApplyRenderSettingImp(LayerRenderSettingDesc p1)
	{
		RenderSettings.ambientMode = p1.enviornmentLighting.AmbientSource;
		if (p1.enviornmentLighting.AmbientSource == AmbientMode.Skybox)
		{
			RenderSettings.skybox = p1.enviornmentLighting.SkyBox;
			RenderSettings.ambientLight = p1.enviornmentLighting.AmbientColor;
		}
		else if (p1.enviornmentLighting.AmbientSource == AmbientMode.Flat)
		{
			RenderSettings.skybox = p1.enviornmentLighting.SkyBox;
			RenderSettings.ambientLight = p1.enviornmentLighting.AmbientColor;
		}
		RenderSettings.ambientIntensity = p1.enviornmentLighting.AmbientIntensity;
		RenderSettings.fog = p1.fog.EnableFog;
		RenderSettings.fogMode = p1.fog.FogMode;
		RenderSettings.fogColor = p1.fog.FogColor;
		if (p1.fog.FogMode == FogMode.Linear)
		{
			RenderSettings.fogStartDistance = p1.fog.FogStart;
			RenderSettings.fogEndDistance = p1.fog.FogEnd;
		}
		else
		{
			RenderSettings.fogDensity = p1.fog.FogDensity;
		}
		DynamicGI.UpdateEnvironment();
	}

	public GameObject GetRootCanvas(int p1 = 0)
	{
		if (p1 == 0)
		{
			return m_uiSceneGroup1RootCanvasGo;
		}
		return m_uiSceneGroup2RootCanvasGo;
	}

	public SceneLayerBase FindLayerByName(string p1)
	{
		m_layerDict.TryGetValue(p1, out var value);
		return value;
	}

	public SceneLayerBase FindUILayerUnderLayer(string p1, Func<SceneLayerBase, bool> p2)
	{
		int num = m_layerStack.FindIndex((SceneLayerBase sceneLayerBase) => sceneLayerBase.LayerName == p1);
		if (num == -1)
		{
			return null;
		}
		for (int num2 = num + 1; num2 < m_layerStack.Count; num2++)
		{
			if (m_layerStack.get_Item(num2) is UISceneLayer && (p2 == null || p2(m_layerStack.get_Item(num2))))
			{
				return m_layerStack.get_Item(num2);
			}
		}
		return null;
	}

	public Camera GetLayerCameraFromSceneByPath(string p1)
	{
		string[] array = p1.Split('/');
		if (array.Length == 0)
		{
			Debug.LogError("GetLayerCameraFromSceneByPath can't find Camera for " + p1);
			return null;
		}
		foreach (SceneLayerBase item in m_layerStack)
		{
			if (item.transform.Find(array[0]) != null)
			{
				return item.GetComponentInParent<Camera>();
			}
		}
		return null;
	}

	public RectTransform GetRectTransformFromSceneByPath(string p1)
	{
		string[] array = p1.Split('/');
		if (array.Length == 0)
		{
			Debug.LogError("GetRectTransformFromSceneByPath can't find rectRect for " + p1);
			return null;
		}
		int num = 0;
		RectTransform rectTransform = null;
		foreach (SceneLayerBase item in m_layerStack)
		{
			rectTransform = item.transform.Find(array[num]) as RectTransform;
			if (rectTransform != null)
			{
				break;
			}
		}
		num++;
		if (rectTransform != null)
		{
			RectTransform rectTransform2 = rectTransform;
			RectTransform rectTransform3 = null;
			for (; num < array.Length; num++)
			{
				rectTransform3 = rectTransform2.Find(array[num]) as RectTransform;
				if (!(rectTransform3 != null))
				{
					break;
				}
				rectTransform2 = rectTransform3;
			}
			if (rectTransform3 != null)
			{
				return rectTransform3;
			}
		}
		Debug.LogError("GetRectTransformFromSceneByPath can't find rectRect for " + p1);
		return null;
	}

	public static string GetObjectPath(GameObject p1)
	{
		if (p1 == null)
		{
			return "";
		}
		if (p1.transform.parent == null)
		{
			return p1.name;
		}
		return $"{GetObjectPath(p1.transform.parent.gameObject)}/{p1.name}";
	}

	public void EnableEventSystem(bool p1)
	{
		m_eventSystem.enabled = p1;
	}

	public bool GetEventSystemActiveState()
	{
		return m_eventSystem.gameObject.activeInHierarchy;
	}

	public bool GetEventSystemEnableState()
	{
		return m_eventSystem.enabled;
	}

	public void SetEventSystemDpi(int p1)
	{
		m_eventSystem.pixelDragThreshold = p1;
	}

	public void HideSceneRootObjects(UnitySceneLayer p1)
	{
		int hashCode = p1.Scene.GetHashCode();
		if (!m_sceneRootObjectsVisible.ContainsKey(hashCode))
		{
			m_sceneRootObjectsVisible.set_Item(hashCode, new Dictionary<int, bool>());
		}
		foreach (GameObject unitySceneRootObj in p1.UnitySceneRootObjs)
		{
			int hashCode2 = unitySceneRootObj.GetHashCode();
			if (!m_sceneRootObjectsVisible.get_Item(hashCode).ContainsKey(hashCode2))
			{
				m_sceneRootObjectsVisible.get_Item(hashCode).set_Item(hashCode2, unitySceneRootObj.activeSelf);
			}
			unitySceneRootObj.SetActive(value: false);
		}
	}

	public void ShowSceneRootObjects(UnitySceneLayer p1)
	{
		bool flag = IsSceneLayerAnyRootActive(p1);
		int hashCode = p1.Scene.GetHashCode();
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() != p1.Scene)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(p1.Scene);
		}
		if (!m_sceneRootObjectsVisible.ContainsKey(hashCode) || flag)
		{
			return;
		}
		foreach (GameObject unitySceneRootObj in p1.UnitySceneRootObjs)
		{
			int hashCode2 = unitySceneRootObj.GetHashCode();
			unitySceneRootObj.SetActive(!m_sceneRootObjectsVisible.get_Item(hashCode).ContainsKey(hashCode2) || m_sceneRootObjectsVisible.get_Item(hashCode).get_Item(hashCode2));
		}
	}

	private bool IsSceneLayerAnyRootActive(UnitySceneLayer p1)
	{
		foreach (GameObject unitySceneRootObj in p1.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.activeSelf)
			{
				return true;
			}
		}
		return false;
	}
}
