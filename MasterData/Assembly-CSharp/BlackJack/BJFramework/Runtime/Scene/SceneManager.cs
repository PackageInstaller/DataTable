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

	public bool Initlize(int _1, int _1, int _1, int _1, Vector3 _1, bool _1 = false, bool _1 = false)
	{
		Debug.Log("SceneManager.Initlize start");
		m_designScreenWidth = _1;
		m_designScreenHeight = _1;
		m_trigerWidth2ShrinkScale = _1;
		m_trigerHeight2ShrinkScale = _1;
		m_layerOffset = _1;
		m_useOrthographicForUILayer = _1;
		m_enableLayerReserve = _1;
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

	public void CreateLayer(Type _1, string _1, string _1, Action<SceneLayerBase> _1, bool _1 = false)
	{
		if (string.IsNullOrEmpty(_1))
		{
			throw new Exception("CreateLayer need a name");
		}
		if (!m_enableLayerReserve)
		{
			_1 = false;
		}
		SceneLayerBase sceneLayerBase = FindLayerByName(_1);
		if (sceneLayerBase != null)
		{
			if (sceneLayerBase.IsReserve() && sceneLayerBase.State == SceneLayerBase.LayerState.Unused)
			{
				_1(sceneLayerBase);
				return;
			}
			Debug.LogError("CreateLayer oldLayer state error. LayerName:{0},LayerType:{1},respath:{2},IsReserve:{3},LayerState:{4}", _1, _1, _1, sceneLayerBase.IsReserve(), sceneLayerBase.State);
			_1(null);
		}
		else
		{
			if (m_layerDict.ContainsKey(_1))
			{
				throw new Exception($"CreateLayer name conflict {_1}");
			}
			if (_1 == typeof(UISceneLayer))
			{
				CreateUILayer(_1, _1, _1, _1);
			}
			else if (_1 == typeof(ThreeDSceneLayer))
			{
				Create3DLayer(_1, _1, _1, _1);
			}
			else if (_1 == typeof(UnitySceneLayer))
			{
				CreateUnitySceneLayer(_1, _1, _1);
			}
		}
	}

	private void CreateUILayer(string _1, string _1, Action<SceneLayerBase> _1, bool _1 = false)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_uiLayerRootPrefab);
		Util.RemoveCloneFromGameObjectName(gameObject);
		gameObject.name = _1 + "_LayerRoot";
		UISceneLayer layer = gameObject.GetComponent<UISceneLayer>();
		layer.SetName(_1);
		layer.SetReserve(_1);
		m_layerDict.Add(_1, layer);
		if (_1 == null)
		{
			AddLayerToUnused(layer);
			_1(layer);
			return;
		}
		AddLayerToLoading(layer);
		IEnumerator enumerator = ResourceManager.Instance.LoadAsset(_1, (string text, GameObject gameObject2) =>
		{
			if (layer.State == SceneLayerBase.LayerState.WaitForFree)
			{
				FreeLayer(layer);
			}
			else
			{
				OnLayerLoadAssetComplete(layer, gameObject2);
				_1((gameObject2 == null) ? null : layer);
			}
		});
		m_corutineHelper.StartCorutine(enumerator);
	}

	private void Create3DLayer(string _1, string _1, Action<SceneLayerBase> _1, bool _1 = false)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_3DLayerRootPrefab);
		if (gameObject == null)
		{
			Debug.LogError($"CreateUILayer fail to clone m_3DLayerRootPrefab name={_1}");
		}
		Util.RemoveCloneFromGameObjectName(gameObject);
		gameObject.name = _1 + "_LayerRoot";
		ThreeDSceneLayer layer = gameObject.GetComponent<ThreeDSceneLayer>();
		layer.SetName(_1);
		layer.SetReserve(_1);
		m_layerDict.Add(_1, layer);
		AddLayerToLoading(layer);
		IEnumerator enumerator = ResourceManager.Instance.LoadAsset(_1, (string text, GameObject gameObject2) =>
		{
			if (layer.State == SceneLayerBase.LayerState.WaitForFree)
			{
				FreeLayer(layer);
			}
			else
			{
				OnLayerLoadAssetComplete(layer, gameObject2);
				_1((gameObject2 == null) ? null : layer);
			}
		});
		m_corutineHelper.StartCorutine(enumerator);
	}

	private void CreateUnitySceneLayer(string _1, string _1, Action<SceneLayerBase> _1)
	{
		UnityEngine.SceneManagement.Scene? scene2;
		IEnumerator enumerator = ResourceManager.Instance.LoadUnityScene(_1, (string text, UnityEngine.SceneManagement.Scene? scene) =>
		{
			if (!scene.HasValue)
			{
				_1(null);
			}
			else
			{
				scene2 = scene;
				GameObject[] rootGameObjects = scene2.Value.GetRootGameObjects();
				if (rootGameObjects == null || rootGameObjects.Length == 0)
				{
					_1(null);
				}
				else
				{
					GameObject gameObject = new GameObject(_1);
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					UnitySceneLayer unitySceneLayer = gameObject.AddComponent<UnitySceneLayer>();
					unitySceneLayer.SetName(_1);
					unitySceneLayer.SetScene(scene2.Value);
					m_layerDict.Add(_1, unitySceneLayer);
					unitySceneLayer.State = SceneLayerBase.LayerState.Unused;
					m_unusedLayerList.Add(unitySceneLayer);
					PushLayer(unitySceneLayer);
					if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() != unitySceneLayer.Scene)
					{
						UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
					}
					_1(unitySceneLayer);
				}
			}
		});
		m_corutineHelper.StartCorutine(enumerator);
	}

	public void FreeLayer(SceneLayerBase _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.State == SceneLayerBase.LayerState.Loading)
		{
			_1.State = SceneLayerBase.LayerState.WaitForFree;
			return;
		}
		if (_1.State == SceneLayerBase.LayerState.InStack)
		{
			PopLayer(_1);
			if (_1.IsReserve())
			{
				return;
			}
		}
		m_layerDict.Remove(_1.LayerName);
		m_unusedLayerList.Remove(_1);
		m_loadingLayerList.Remove(_1);
		if (_1.GetType() != typeof(UnitySceneLayer))
		{
			UnityEngine.Object.Destroy(_1.gameObject);
			return;
		}
		UnitySceneLayer obj = _1 as UnitySceneLayer;
		UnityEngine.Object.Destroy(obj.gameObject);
		UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(obj.Scene);
	}

	public bool PushLayer(SceneLayerBase _1)
	{
		if (_1.State != SceneLayerBase.LayerState.Unused)
		{
			Debug.LogError($"PushLayer in wrong state layer={_1.name} state={_1.State}");
			return false;
		}
		m_unusedLayerList.Remove(_1);
		m_layerStack.Add(_1);
		_1.State = SceneLayerBase.LayerState.InStack;
		if (_1.GetType() == typeof(UISceneLayer))
		{
			_1.transform.SetParent(m_uiSceneGroup1RootCanvasGo.transform, worldPositionStays: false);
		}
		else if (_1.GetType() == typeof(ThreeDSceneLayer))
		{
			_1.transform.SetParent(m_3DSceneRootGo.transform, worldPositionStays: false);
		}
		else
		{
			_ = _1.GetType() == typeof(UnitySceneLayer);
		}
		if (_1.GetType() != typeof(UnitySceneLayer))
		{
			_1.gameObject.SetActive(value: true);
		}
		m_stackDirty = true;
		return true;
	}

	public void PopLayer(SceneLayerBase _1)
	{
		if (_1.State != SceneLayerBase.LayerState.InStack)
		{
			Debug.LogError($"PopLayer in wrong state layer={_1.name} state={_1.State}");
			return;
		}
		if (_1.GetType() != typeof(UnitySceneLayer))
		{
			_1.gameObject.SetActive(value: false);
		}
		m_layerStack.Remove(_1);
		m_unusedLayerList.Add(_1);
		if (_1.GetType() != typeof(UnitySceneLayer))
		{
			_1.gameObject.transform.SetParent(m_unusedLayerRootCanvasGo.transform, worldPositionStays: false);
		}
		_1.State = SceneLayerBase.LayerState.Unused;
		m_stackDirty = true;
	}

	public void BringLayerToTop(UISceneLayer _1)
	{
		if (_1.State != SceneLayerBase.LayerState.Unused && _1.State != SceneLayerBase.LayerState.InStack)
		{
			Debug.LogError($"PushLayer in wrong state layer={_1.name} state={_1.State}");
			return;
		}
		switch (_1.State)
		{
		case SceneLayerBase.LayerState.InStack:
			m_layerStack.Remove(_1);
			m_layerStack.Add(_1);
			m_stackDirty = true;
			break;
		case SceneLayerBase.LayerState.Unused:
			PushLayer(_1);
			break;
		}
	}

	public void Enable3DLayerBlur(bool _1)
	{
		if (_1 != m_is3DLayerBlurActive)
		{
			m_is3DLayerBlurActive = _1;
			m_stackDirty = true;
		}
	}

	public void SetLayerTransparentMask(List<string> _1, bool _1, float _1 = 0f)
	{
		Debug.LogWarning("[SceneManager]-隐藏当前栈内所有界面");
		foreach (SceneLayerBase item in m_layerStack)
		{
			UISceneLayer uISceneLayer = item as UISceneLayer;
			if (uISceneLayer != null)
			{
				bool flag = _1.Contains(uISceneLayer.LayerName);
				CanvasGroup layerCanvasGroup = uISceneLayer.LayerCanvasGroup;
				if ((!flag & _1) || (flag && !_1))
				{
					layerCanvasGroup.alpha = _1;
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

	private void AddLayerToLoading(SceneLayerBase _1)
	{
		if (!(_1.GetType() == typeof(UnitySceneLayer)))
		{
			_1.gameObject.transform.SetParent(m_loadingLayerRootGo.transform, worldPositionStays: false);
			_1.gameObject.transform.localPosition = Vector3.zero;
			_1.gameObject.transform.localScale = Vector3.one;
			_1.gameObject.transform.localRotation = Quaternion.identity;
			_1.gameObject.SetActive(value: false);
			m_loadingLayerList.Add(_1);
			_1.State = SceneLayerBase.LayerState.Loading;
		}
	}

	private void AddLayerToUnused(SceneLayerBase _1)
	{
		if (!(_1.GetType() == typeof(UnitySceneLayer)))
		{
			m_loadingLayerList.Remove(_1);
			m_layerStack.Remove(_1);
			_1.gameObject.transform.SetParent(m_unusedLayerRootCanvasGo.transform, worldPositionStays: false);
			_1.gameObject.transform.localPosition = Vector3.zero;
			_1.gameObject.transform.localScale = Vector3.one;
			_1.gameObject.transform.localRotation = Quaternion.identity;
			_1.gameObject.SetActive(value: false);
			m_unusedLayerList.Add(_1);
			_1.State = SceneLayerBase.LayerState.Unused;
		}
	}

	private void OnLayerLoadAssetComplete(SceneLayerBase _1, GameObject _1)
	{
		if (!(_1.GetType() == typeof(UnitySceneLayer)))
		{
			if (_1 == null)
			{
				Debug.LogError($"CreateUILayer LoadAsset fail name={_1.LayerName}");
				FreeLayer(_1);
				return;
			}
			GameObject go = GameObjectInstanteUtil.Instantiate(_1);
			Util.RemoveCloneFromGameObjectName(go);
			_1.AttachGameObject(go);
			AddLayerToUnused(_1);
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

	private void SortLayerStack(List<SceneLayerBase> _1)
	{
		for (int i = 1; i < _1.Count; i++)
		{
			int num = i;
			SceneLayerBase sceneLayerBase = _1.get_Item(i);
			while (num > 0 && sceneLayerBase.IsLowPriorityThan(_1.get_Item(num - 1)))
			{
				_1.set_Item(num, _1.get_Item(num - 1));
				num--;
			}
			_1.set_Item(num, sceneLayerBase);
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

	private void ApplyRenderSettingAsDefault(LayerRenderSettingDesc _1)
	{
		if (!(m_currRenderSetting == _1))
		{
			m_currRenderSetting = _1;
			ApplyRenderSettingImp(m_currRenderSetting);
		}
	}

	public void ApplyDefaultRenderSetting()
	{
		ApplyRenderSettingImp(m_currRenderSetting);
	}

	public void ApplyOverlayRenderSetting(LayerRenderSettingDesc _1)
	{
		ApplyRenderSettingImp(_1);
	}

	public LayerRenderSettingDesc GetCurrRenderSetting()
	{
		return m_currRenderSetting;
	}

	private void ApplyRenderSettingImp(LayerRenderSettingDesc _1)
	{
		RenderSettings.ambientMode = _1.enviornmentLighting.AmbientSource;
		if (_1.enviornmentLighting.AmbientSource == AmbientMode.Skybox)
		{
			RenderSettings.skybox = _1.enviornmentLighting.SkyBox;
			RenderSettings.ambientLight = _1.enviornmentLighting.AmbientColor;
		}
		else if (_1.enviornmentLighting.AmbientSource == AmbientMode.Flat)
		{
			RenderSettings.skybox = _1.enviornmentLighting.SkyBox;
			RenderSettings.ambientLight = _1.enviornmentLighting.AmbientColor;
		}
		RenderSettings.ambientIntensity = _1.enviornmentLighting.AmbientIntensity;
		RenderSettings.fog = _1.fog.EnableFog;
		RenderSettings.fogMode = _1.fog.FogMode;
		RenderSettings.fogColor = _1.fog.FogColor;
		if (_1.fog.FogMode == FogMode.Linear)
		{
			RenderSettings.fogStartDistance = _1.fog.FogStart;
			RenderSettings.fogEndDistance = _1.fog.FogEnd;
		}
		else
		{
			RenderSettings.fogDensity = _1.fog.FogDensity;
		}
		DynamicGI.UpdateEnvironment();
	}

	public GameObject GetRootCanvas(int _1 = 0)
	{
		if (_1 == 0)
		{
			return m_uiSceneGroup1RootCanvasGo;
		}
		return m_uiSceneGroup2RootCanvasGo;
	}

	public SceneLayerBase FindLayerByName(string _1)
	{
		m_layerDict.TryGetValue(_1, out var value);
		return value;
	}

	public SceneLayerBase FindUILayerUnderLayer(string _1, Func<SceneLayerBase, bool> _1)
	{
		int num = m_layerStack.FindIndex((SceneLayerBase sceneLayerBase) => sceneLayerBase.LayerName == _1);
		if (num == -1)
		{
			return null;
		}
		for (int num2 = num + 1; num2 < m_layerStack.Count; num2++)
		{
			if (m_layerStack.get_Item(num2) is UISceneLayer && (_1 == null || _1(m_layerStack.get_Item(num2))))
			{
				return m_layerStack.get_Item(num2);
			}
		}
		return null;
	}

	public Camera GetLayerCameraFromSceneByPath(string _1)
	{
		string[] array = _1.Split('/');
		if (array.Length == 0)
		{
			Debug.LogError("GetLayerCameraFromSceneByPath can't find Camera for " + _1);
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

	public RectTransform GetRectTransformFromSceneByPath(string _1)
	{
		string[] array = _1.Split('/');
		if (array.Length == 0)
		{
			Debug.LogError("GetRectTransformFromSceneByPath can't find rectRect for " + _1);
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
		Debug.LogError("GetRectTransformFromSceneByPath can't find rectRect for " + _1);
		return null;
	}

	public static string GetObjectPath(GameObject _1)
	{
		if (_1 == null)
		{
			return "";
		}
		if (_1.transform.parent == null)
		{
			return _1.name;
		}
		return $"{GetObjectPath(_1.transform.parent.gameObject)}/{_1.name}";
	}

	public void EnableEventSystem(bool _1)
	{
		m_eventSystem.enabled = _1;
	}

	public bool GetEventSystemActiveState()
	{
		return m_eventSystem.gameObject.activeInHierarchy;
	}

	public bool GetEventSystemEnableState()
	{
		return m_eventSystem.enabled;
	}

	public void SetEventSystemDpi(int _1)
	{
		m_eventSystem.pixelDragThreshold = _1;
	}

	public void HideSceneRootObjects(UnitySceneLayer _1)
	{
		int hashCode = _1.Scene.GetHashCode();
		if (!m_sceneRootObjectsVisible.ContainsKey(hashCode))
		{
			m_sceneRootObjectsVisible.set_Item(hashCode, new Dictionary<int, bool>());
		}
		foreach (GameObject unitySceneRootObj in _1.UnitySceneRootObjs)
		{
			int hashCode2 = unitySceneRootObj.GetHashCode();
			if (!m_sceneRootObjectsVisible.get_Item(hashCode).ContainsKey(hashCode2))
			{
				m_sceneRootObjectsVisible.get_Item(hashCode).set_Item(hashCode2, unitySceneRootObj.activeSelf);
			}
			unitySceneRootObj.SetActive(value: false);
		}
	}

	public void ShowSceneRootObjects(UnitySceneLayer _1)
	{
		bool flag = IsSceneLayerAnyRootActive(_1);
		int hashCode = _1.Scene.GetHashCode();
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() != _1.Scene)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(_1.Scene);
		}
		if (!m_sceneRootObjectsVisible.ContainsKey(hashCode) || flag)
		{
			return;
		}
		foreach (GameObject unitySceneRootObj in _1.UnitySceneRootObjs)
		{
			int hashCode2 = unitySceneRootObj.GetHashCode();
			unitySceneRootObj.SetActive(!m_sceneRootObjectsVisible.get_Item(hashCode).ContainsKey(hashCode2) || m_sceneRootObjectsVisible.get_Item(hashCode).get_Item(hashCode2));
		}
	}

	private bool IsSceneLayerAnyRootActive(UnitySceneLayer _1)
	{
		foreach (GameObject unitySceneRootObj in _1.UnitySceneRootObjs)
		{
			if (unitySceneRootObj.activeSelf)
			{
				return true;
			}
		}
		return false;
	}
}
