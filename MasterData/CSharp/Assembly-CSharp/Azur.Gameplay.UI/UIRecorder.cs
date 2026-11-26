using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;
using MJUnionSDK;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public class UIRecorder
{
	private HashSet<string> maskLocker = new HashSet<string>();

	private InputSystemUIInputModule _inputModule;

	private StandaloneInputModule _standaloneInputModule;

	private AssetOperation m_inputActionsHandle;

	public Transform root { get; private set; }

	public GameObject mask { get; private set; }

	public Canvas canvas { get; private set; }

	public CanvasScaler canvasScaler { get; private set; }

	public PageConfigMap configMap { get; private set; } = new PageConfigMap();

	public GamepadConfigMap gamepadConfigMap { get; private set; } = new GamepadConfigMap();

	public ModuleConfigMap mouduleConfigMap { get; private set; } = new ModuleConfigMap();

	public ShortCutInputMap shorCutInputMap { get; private set; } = new ShortCutInputMap();

	public LRawImage waterMarkMask { get; private set; }

	public bool maskState { get; private set; }

	public void LoadInputActions()
	{
		string text = "Config/InputActions/InputActions.inputactions";
		AssetOperation inputActionsHandle = AssetManager.Instance.LoadAssetSync<ScriptableObject>(text, EAssetOperationModule.UI);
		if (!inputActionsHandle.Success)
		{
			MJLog.LogError("UIConfig.json资源加载失败: {0}", text);
			return;
		}
		InputActionAsset inputActionAsset = inputActionsHandle.GetAsset<ScriptableObject>() as InputActionAsset;
		EntityManager.LoadUIEntityLodConfig();
		GameObject gameObject = GameObject.Find("EventSystem");
		_inputModule = gameObject.GetComponent<InputSystemUIInputModule>();
		MJSDKManager.SetSendNavigationEvents(gameObject.GetComponent<EventSystem>(), InputManager.IsEnableGamePad);
		_inputModule.actionsAsset = inputActionAsset;
		InputManager.PlayerInput.actions = inputActionAsset;
		InputManager.ClearGamepadUICache();
		VirtualCameraInputProvider.ClearAllCachedActions();
		UIPageAreaStateMachine.RefreshSubmitStateListener();
		if (m_inputActionsHandle.IsValid)
		{
			m_inputActionsHandle.Dispose();
		}
		m_inputActionsHandle = inputActionsHandle;
		RuntimeConfigurationManager.OnRuntimeContextChanged -= RefreshInputConfiguration;
		RuntimeConfigurationManager.OnRuntimeContextChanged += RefreshInputConfiguration;
		RefreshInputConfiguration();
	}

	private void RefreshInputConfiguration()
	{
		if (ScreenTouch.IsCloudTouchMode)
		{
			if (_standaloneInputModule == null)
			{
				_standaloneInputModule = _inputModule.gameObject.GetComponent<StandaloneInputModule>();
				if (_standaloneInputModule == null)
				{
					_standaloneInputModule = _inputModule.gameObject.AddComponent<StandaloneInputModule>();
				}
				_standaloneInputModule.inputOverride = _inputModule.gameObject.AddComponent<CloudTouchBaseInput>();
			}
			_inputModule.enabled = false;
			_standaloneInputModule.enabled = true;
		}
		else
		{
			if (_standaloneInputModule != null)
			{
				_standaloneInputModule.enabled = false;
			}
			if (!MJSDKManager.IsUIInputModuleBlocked)
			{
				_inputModule.enabled = true;
			}
		}
	}

	public void Initialize()
	{
		LoadInputActions();
		configMap.ParseUIConfigJson();
		gamepadConfigMap.ParseUIConfigJson();
		root = GameObject.Find("[UI Root]").transform;
		Object.DontDestroyOnLoad(root);
		canvas = root.GetComponent<Canvas>();
		canvasScaler = root.GetComponent<CanvasScaler>();
		mask = root.Find("[TempTopMask]").gameObject;
		mask.name = "[UIMask]";
		mask.layer = LayerMask.NameToLayer("UI_TopLayer");
		mask.SetActive(value: false);
		Transform transform = root.Find("[WaterMark]");
		if (transform != null)
		{
			Transform transform2 = transform.Find("mask");
			if (transform2 != null)
			{
				waterMarkMask = transform2.GetComponent<LRawImage>();
			}
		}
	}

	public bool RefreshMask(string pageName, bool isShow)
	{
		bool flag = true;
		if (isShow)
		{
			maskLocker.Add(pageName);
		}
		else
		{
			maskLocker.Remove(pageName);
			if (maskLocker.Count == 0)
			{
				flag = false;
			}
		}
		bool result = maskState != flag;
		maskState = flag;
		return result;
	}

	public int GetMemoryWeight()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			if (DeviceGradeHelper.IsLowMemoryDevice())
			{
				return configMap.GetUIConfigData().memoryWeight.MobileLowMemory;
			}
			return configMap.GetUIConfigData().memoryWeight.Mobile;
		}
		if (DeviceGradeHelper.IsLowMemoryDevice())
		{
			return configMap.GetUIConfigData().memoryWeight.PCLowMemory;
		}
		return configMap.GetUIConfigData().memoryWeight.PC;
	}

	public int GetPageDefaultMemoryWeight()
	{
		return configMap.GetUIConfigData().memoryWeight.PageDefaultWeight;
	}

	public int GetSceneUIDefaultMemoryWeight()
	{
		return configMap.GetUIConfigData().memoryWeight.SceneUIDefaultWeight;
	}

	public int GetLayerRootBaseOrder(EUILayerOrder layerOrder)
	{
		return 0;
	}
}
