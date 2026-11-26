using System.Collections.Generic;
using System.Diagnostics;
using Azur.Gameplay.Core.Asset;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class VisualizeDebugSystem : MonoManualUpdate
{
	private const string Debug_Panel_PREFAB_PATH = "UI/Pages/debugSystemPanel.prefab";

	public DebugSystemPanel debugSystemPanel;

	private VisualizeDebugSetting m_setting;

	private List<BaseDebugAction> m_actions;

	private static VisualizeDebugSystem m_instance;

	private bool m_active;

	private DrawDebugTools m_drawDebugTools;

	private Canvas[] m_canvas;

	private TriggerAction m_debugAction;

	private AssetOperation operation;

	private readonly LiteTimer _manualUpdateTimer = new LiteTimer();

	private bool _inputPollRegistered;

	public override string ClassName => "VisualizeDebugSystem";

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => true;

	public static VisualizeDebugSystem GetInstance()
	{
		if (m_instance != null)
		{
			return m_instance;
		}
		GameObject gameObject = GameObject.Find("[VisualizeDebugSystem]");
		if (gameObject == null)
		{
			gameObject = new GameObject("[VisualizeDebugSystem]");
			gameObject.AddComponent<VisualizeDebugSystem>();
		}
		m_instance = gameObject.GetComponent<VisualizeDebugSystem>();
		return m_instance;
	}

	public void OnStart()
	{
		operation = AssetManager.Instance.LoadAssetSync<GameObject>("UI/Pages/debugSystemPanel.prefab", EAssetOperationModule.UI);
		if (operation.Success)
		{
			GameObject gameObject = Object.Instantiate(operation.GetAsset<GameObject>(), transform);
			Canvas componentInChildren = gameObject.GetComponentInChildren<Canvas>(includeInactive: true);
			componentInChildren.renderMode = RenderMode.ScreenSpaceCamera;
			componentInChildren.worldCamera = GameObject.Find("[UI Camera]").GetComponent<Camera>();
			debugSystemPanel = gameObject.GetComponentInChildren<DebugSystemPanel>(includeInactive: true);
			debugSystemPanel.Init();
			m_drawDebugTools = gameObject.GetComponent<DrawDebugTools>();
			m_canvas = gameObject.GetComponentsInChildren<Canvas>(includeInactive: true);
		}
		else
		{
			UnityEngine.Debug.LogError("加载DebugPanel失败, Prefab路径: [UI/Pages/debugSystemPanel.prefab]");
		}
		m_actions = new List<BaseDebugAction>();
		m_setting = new VisualizeDebugSetting();
		m_setting.Init();
		m_active = false;
	}

	private void RegisterRuntimeDebug()
	{
	}

	public void SetActive(bool active)
	{
		m_active = active;
		CanvasGroup orAddComponent = debugSystemPanel.gameObject.GetOrAddComponent<CanvasGroup>();
		orAddComponent.alpha = (active ? 1 : 0);
		orAddComponent.interactable = active;
		orAddComponent.blocksRaycasts = active;
		CanvasFresh();
	}

	public void AfterRegister()
	{
		m_actions.Sort((BaseDebugAction action, BaseDebugAction debugAction) => (action.SubShortCut == KeyCode.None || debugAction.SubShortCut != KeyCode.None) ? 1 : (-1));
		CanvasFresh();
	}

	public override void ManualUpdate()
	{
	}

	private void CanvasFresh()
	{
		VisualizeDebugManager.baseCanvasLayer = (BattleManager.IsInBattle(EntityManager.MainPlayer) ? 10010 : 10000);
		if (m_canvas != null && m_canvas.Length != 0 && m_canvas[0].sortingOrder != VisualizeDebugManager.baseCanvasLayer)
		{
			for (int i = 0; i < m_canvas.Length; i++)
			{
				m_canvas[i].sortingOrder = VisualizeDebugManager.baseCanvasLayer + i;
			}
		}
	}

	public void SetActionActive(string _saveKey, bool _active)
	{
		if (m_actions == null)
		{
			return;
		}
		foreach (BaseDebugAction action in m_actions)
		{
			if (action.SaveKey == _saveKey)
			{
				SetActionActive(action, _active);
			}
		}
	}

	public bool GetActionActive(string _saveKey)
	{
		if (m_actions == null)
		{
			return false;
		}
		foreach (BaseDebugAction action in m_actions)
		{
			if (action.SaveKey == _saveKey)
			{
				return action.Active;
			}
		}
		UnityEngine.Debug.LogError("VisualizeDebugSystem -- SAVE KEY --- " + _saveKey + " 不存在");
		return false;
	}

	public void SetActionActive(BaseDebugAction action, bool _active)
	{
		action.Active = _active;
		action.OnActiveChanged?.Invoke(_active);
		if (action.extraPanelProvider is MonoBehaviour monoBehaviour)
		{
			monoBehaviour.gameObject.SetActive(action.Active);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("RELEASE_ENABLE_GM")]
	public void Register(BaseDebugAction action, bool needInvoke = true)
	{
		if (action.SubShortCut == KeyCode.LeftControl && action.ShortCut == KeyCode.F12)
		{
			debugSystemPanel.dragMenu.Init(action);
		}
		debugSystemPanel.RegisterFunction(action);
		m_actions.Add(action);
		if (needInvoke)
		{
			action.OnActiveChanged?.Invoke(action.Active);
		}
		if (action.extraPanelProvider is MonoBehaviour monoBehaviour)
		{
			monoBehaviour.gameObject.SetActive(action.Active);
		}
	}

	public static IPanelProvider GetTextProvider()
	{
		return m_instance.debugSystemPanel.GetExtraPanel();
	}

	public static DebugSystemPanel GetDebugSystemPanel()
	{
		return m_instance.debugSystemPanel;
	}

	public static IPanelProvider DPSRecordPanel()
	{
		return m_instance.debugSystemPanel.GetDPSRecordPanel();
	}

	public static IPanelProvider MovieCapturePanel()
	{
		return m_instance.debugSystemPanel.GetMovieCapturePanel();
	}

	public static IPanelProvider AOIPanel()
	{
		return m_instance.debugSystemPanel.GetAOIPanel();
	}

	public static IPanelProvider AssetPanel()
	{
		return m_instance.debugSystemPanel.GetAssetPanel();
	}

	public static IPanelProvider InputPanel()
	{
		return m_instance.debugSystemPanel.GetInputPanel();
	}

	public static IPanelProvider AssetLoadInfoPanel()
	{
		return m_instance.debugSystemPanel.GetAssetLoadInfoPanel();
	}

	public static IPanelProvider RogueDebugPanel()
	{
		return m_instance.debugSystemPanel.GetRogueDebugPanel();
	}

	public void Reset()
	{
		Object.Destroy(m_drawDebugTools.gameObject);
		debugSystemPanel = null;
		m_actions = null;
	}

	public void Dispose()
	{
		if (!operation.IsNull() && operation.IsValid)
		{
			operation.Dispose();
		}
		Object.Destroy(gameObject);
		m_instance = null;
	}

	protected override void OnEnable()
	{
		_manualUpdateTimer.OnReset();
		EnsureNativeFallbackDriver();
		RegisterToEveryFrameHost();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<VisualizeDebugSystem, VisualizeDebugSystemFallbackDriver>(this);
	}

	protected override void OnDisable()
	{
		UnregisterFromEveryFrameHost();
	}

	protected override bool CheckDirty()
	{
		return false;
	}
}
