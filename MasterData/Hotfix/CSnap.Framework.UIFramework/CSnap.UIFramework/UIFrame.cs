#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.UIFramework;

public class UIFrame : MonoBehaviour
{
	[Tooltip("Set this to false if you want to manually initialize this UI Frame.")]
	[SerializeField]
	private bool initializeOnAwake = true;

	private PanelUILayer panelLayer;

	private WindowUILayer windowLayer;

	private BlockerLayer blockerLayer;

	private Canvas mainCanvas;

	private GraphicRaycaster graphicRaycaster;

	private uint nextUpdateId = 1u;

	private uint nextUIComponentUpdateId = 1u;

	[SerializeField]
	private Transform cacheTrans;

	[SerializeField]
	private Transform preloadTrans;

	[SerializeField]
	private Transform childPanelsTrans;

	[SerializeField]
	private Camera uiCamera;

	private Dictionary<string, WindowTickData> _dcUpdateUIScreen = new Dictionary<string, WindowTickData>();

	private Dictionary<string, WindowTickData> _dcLateUpdateUIScreen = new Dictionary<string, WindowTickData>();

	private Dictionary<string, WindowTickData> _dcFixedUpdateUIScreen = new Dictionary<string, WindowTickData>();

	[SerializeField]
	private List<string> _lstUpdateUIScreen = new List<string>();

	[SerializeField]
	private List<string> _lstLateUpdateUIScreen = new List<string>();

	[SerializeField]
	private List<string> _lstFixedUpdateUIScreen = new List<string>();

	private Dictionary<uint, ItemViewTickData> _dcUpdateUIItemView = new Dictionary<uint, ItemViewTickData>();

	private Dictionary<uint, ItemViewTickData> _dcLateUpdateUIItemView = new Dictionary<uint, ItemViewTickData>();

	private Dictionary<uint, ItemViewTickData> _dcFixedUpdateUIItemView = new Dictionary<uint, ItemViewTickData>();

	[SerializeField]
	private List<uint> _lstUpdateUIItemView = new List<uint>();

	[SerializeField]
	private List<uint> _lstLateUpdateUIItemView = new List<uint>();

	[SerializeField]
	private List<uint> _lstFixedUpdateUIItemView = new List<uint>();

	private Dictionary<uint, UIComponentTickData> _dcUpdateUIComponent = new Dictionary<uint, UIComponentTickData>();

	private Dictionary<uint, UIComponentTickData> _dcLateUpdateUIComponent = new Dictionary<uint, UIComponentTickData>();

	private Dictionary<uint, UIComponentTickData> _dcFixedUpdateUIComponent = new Dictionary<uint, UIComponentTickData>();

	[SerializeField]
	private List<uint> _lstUpdateUIComponent = new List<uint>();

	[SerializeField]
	private List<uint> _lstLateUpdateUIComponent = new List<uint>();

	[SerializeField]
	private List<uint> _lstFixedUpdateUIComponent = new List<uint>();

	private Dictionary<string, IHUDUpdateWithWorld> _dcIHUDUpdateWithWorld = new Dictionary<string, IHUDUpdateWithWorld>();

	private Dictionary<UILayer, int> _layerMaxOrders = new Dictionary<UILayer, int>();

	private const int OrderStep = 100;

	public static bool UpdateDisabled;

	private bool _inGame;

	private bool curIsECSWorldInited;

	public Canvas MainCanvas
	{
		get
		{
			if (mainCanvas == null)
			{
				mainCanvas = GetComponent<Canvas>();
			}
			return mainCanvas;
		}
	}

	public Camera UICamera
	{
		get
		{
			if (uiCamera != null)
			{
				return uiCamera;
			}
			return MainCanvas.worldCamera;
		}
	}

	public Transform CacheTrans
	{
		get
		{
			if (cacheTrans != null)
			{
				return cacheTrans;
			}
			return windowLayer.transform;
		}
	}

	public Transform PreLoadTrans
	{
		get
		{
			if (preloadTrans != null)
			{
				return preloadTrans;
			}
			return windowLayer.transform;
		}
	}

	public Transform ChildPanelsTrans
	{
		get
		{
			if (childPanelsTrans != null)
			{
				return childPanelsTrans;
			}
			return new GameObject().transform;
		}
	}

	private void Awake()
	{
		if (initializeOnAwake)
		{
			Initialize();
			CSnapLogInstance.Publish("[UI Frame] UI Frame Initialize by Awake!");
		}
	}

	public virtual void Initialize()
	{
		if (panelLayer == null)
		{
			panelLayer = gameObject.GetComponentInChildren<PanelUILayer>(includeInactive: true);
			if (panelLayer == null)
			{
				CSnapLogInstance.Error("[UI Frame] UI Frame lacks Panel Layer!");
			}
			else
			{
				panelLayer.Initialize();
				panelLayer.UiFrame = this;
			}
		}
		if (windowLayer == null)
		{
			windowLayer = gameObject.GetComponentInChildren<WindowUILayer>(includeInactive: true);
			if (windowLayer == null)
			{
				CSnapLogInstance.Error("[UI Frame] UI Frame lacks Window Layer!");
			}
			else
			{
				windowLayer.Initialize();
				windowLayer.UiFrame = this;
			}
		}
		if (blockerLayer == null)
		{
			blockerLayer = gameObject.GetComponentInChildren<BlockerLayer>(includeInactive: true);
			if (blockerLayer == null)
			{
				CSnapLogInstance.Error("[UI Frame] UI Frame lacks Blocker Layer!");
			}
			else
			{
				SetInGame(value: false);
			}
		}
		graphicRaycaster = MainCanvas.GetComponent<GraphicRaycaster>();
		foreach (UILayer value2 in Enum.GetValues(typeof(UILayer)))
		{
			int num = (int)Mathf.Log((float)value2, 2f);
			if (num > 0)
			{
				int value = num * 1000;
				_layerMaxOrders.set_Item(value2, value);
			}
		}
	}

	private void Update()
	{
		if (UpdateDisabled)
		{
			return;
		}
		for (int i = 0; i < _lstUpdateUIScreen.Count; i++)
		{
			string key = _lstUpdateUIScreen.get_Item(i);
			if (_dcUpdateUIScreen.TryGetValue(key, out var value))
			{
				value.curTick++;
				if (value.curTick >= value.interval)
				{
					value.screenController.UIUpdate();
					value.curTick = 0;
				}
			}
		}
		for (int j = 0; j < _lstUpdateUIItemView.Count; j++)
		{
			uint key2 = _lstUpdateUIItemView.get_Item(j);
			if (_dcUpdateUIItemView.TryGetValue(key2, out var value2))
			{
				value2.curTick++;
				if (value2.curTick >= value2.interval)
				{
					value2.itemView.UIUpdate();
					value2.curTick = 0;
				}
			}
		}
		for (int k = 0; k < _lstUpdateUIComponent.Count; k++)
		{
			uint key3 = _lstUpdateUIComponent.get_Item(k);
			if (_dcUpdateUIComponent.TryGetValue(key3, out var value3))
			{
				value3.curTick++;
				if (value3.curTick >= value3.interval)
				{
					value3.uiComponent.UIUpdate();
					value3.curTick = 0;
				}
			}
		}
	}

	private void LateUpdate()
	{
		if (UpdateDisabled)
		{
			return;
		}
		for (int i = 0; i < _lstLateUpdateUIScreen.Count; i++)
		{
			string key = _lstLateUpdateUIScreen.get_Item(i);
			if (_dcLateUpdateUIScreen.TryGetValue(key, out var value))
			{
				value.curTick++;
				if (value.curTick >= value.interval)
				{
					value.screenController.UILateUpdate();
					value.curTick = 0;
				}
			}
		}
		for (int j = 0; j < _lstLateUpdateUIItemView.Count; j++)
		{
			uint key2 = _lstLateUpdateUIItemView.get_Item(j);
			if (_dcLateUpdateUIItemView.TryGetValue(key2, out var value2))
			{
				value2.curTick++;
				if (value2.curTick >= value2.interval)
				{
					value2.itemView.UILateUpdate();
					value2.curTick = 0;
				}
			}
		}
		for (int k = 0; k < _lstLateUpdateUIComponent.Count; k++)
		{
			uint key3 = _lstLateUpdateUIComponent.get_Item(k);
			if (_dcLateUpdateUIComponent.TryGetValue(key3, out var value3))
			{
				value3.curTick++;
				if (value3.curTick >= value3.interval)
				{
					value3.uiComponent.UILateUpdate();
					value3.curTick = 0;
				}
			}
		}
	}

	private void FixedUpdate()
	{
		if (UpdateDisabled)
		{
			return;
		}
		for (int i = 0; i < _lstFixedUpdateUIScreen.Count; i++)
		{
			string key = _lstFixedUpdateUIScreen.get_Item(i);
			if (_dcFixedUpdateUIScreen.TryGetValue(key, out var value))
			{
				value.curTick++;
				if (value.curTick >= value.interval)
				{
					value.screenController.UIFixedUpdate();
					value.curTick = 0;
				}
			}
		}
		for (int j = 0; j < _lstFixedUpdateUIItemView.Count; j++)
		{
			uint key2 = _lstFixedUpdateUIItemView.get_Item(j);
			if (_dcFixedUpdateUIItemView.TryGetValue(key2, out var value2))
			{
				value2.curTick++;
				if (value2.curTick >= value2.interval)
				{
					value2.itemView.UIFixedUpdate();
					value2.curTick = 0;
				}
			}
		}
		for (int k = 0; k < _lstFixedUpdateUIComponent.Count; k++)
		{
			uint key3 = _lstFixedUpdateUIComponent.get_Item(k);
			if (_dcFixedUpdateUIComponent.TryGetValue(key3, out var value3))
			{
				value3.curTick++;
				if (value3.curTick >= value3.interval)
				{
					value3.uiComponent.UIFixedUpdate();
					value3.curTick = 0;
				}
			}
		}
	}

	private void OnDestroy()
	{
		_dcUpdateUIScreen.Clear();
		_dcLateUpdateUIScreen.Clear();
		_dcFixedUpdateUIScreen.Clear();
		_lstUpdateUIScreen.Clear();
		_lstLateUpdateUIScreen.Clear();
		_lstFixedUpdateUIScreen.Clear();
		_dcUpdateUIItemView.Clear();
		_dcLateUpdateUIItemView.Clear();
		_dcFixedUpdateUIItemView.Clear();
		_lstUpdateUIItemView.Clear();
		_lstLateUpdateUIItemView.Clear();
		_lstFixedUpdateUIItemView.Clear();
		_dcUpdateUIComponent.Clear();
		_dcLateUpdateUIComponent.Clear();
		_dcFixedUpdateUIComponent.Clear();
		_lstUpdateUIComponent.Clear();
		_lstLateUpdateUIComponent.Clear();
		_lstFixedUpdateUIComponent.Clear();
		_layerMaxOrders.Clear();
		_dcIHUDUpdateWithWorld.Clear();
	}

	public void OpenWindow(string screenId, bool isImmediate = false)
	{
		if (windowLayer.IsWindowVisible(screenId, out var isFadeIn, out var isFadeOut, out var ctl))
		{
			if (isFadeIn)
			{
				return;
			}
			if (!isFadeOut)
			{
				CSnapLogInstance.Error("Error! {0} already Visible!", screenId);
				return;
			}
			ctl.ForceClose();
		}
		windowLayer.OpenScreenById(screenId, null, isImmediate);
	}

	public void CloseWindow(string screenId)
	{
		windowLayer.CloseScreenById(screenId);
	}

	public void CloseCurrentWindow()
	{
		if (windowLayer.CurrentWindow != null)
		{
			CloseWindow(windowLayer.CurrentWindow.ScreenId);
		}
	}

	public string GetCurrentWindowByScreenId()
	{
		if ((bool)windowLayer)
		{
			return windowLayer.CurrentWindow.ScreenId;
		}
		return null;
	}

	public IUIScreenController GetPanelInstanceByScreenId(string screenId)
	{
		IUIScreenController iUIScreenController = null;
		if ((bool)windowLayer)
		{
			iUIScreenController = windowLayer.GetPanelEntityByScreenId(screenId);
		}
		if (iUIScreenController == null && (bool)panelLayer)
		{
			iUIScreenController = panelLayer.GetPanelEntityByScreenId(screenId);
		}
		return iUIScreenController;
	}

	public void OpenWindow<T>(string screenId, T param, bool isImmediate = false) where T : IParameterData
	{
		windowLayer.OpenScreenById(screenId, param, null, isImmediate);
	}

	public void RegisterWindow<TWindow>(string screenId, TWindow controller) where TWindow : IWindowController
	{
		windowLayer.RegisterScreen(screenId, controller);
	}

	public void UnregisterWindow<TWindow>(string screenId, TWindow controller) where TWindow : IWindowController
	{
		windowLayer.UnregisterScreen(screenId, controller);
	}

	public void ClearWindowStack()
	{
		windowLayer.ClearStack();
	}

	public void AddWindowHistoryEmpty(Action action)
	{
		if (windowLayer != null)
		{
			WindowUILayer windowUILayer = windowLayer;
			windowUILayer.InWindowHistotyEmpty = (Action)Delegate.Combine(windowUILayer.InWindowHistotyEmpty, action);
		}
	}

	public void OpenPanel(string screenId, string parentIds = null)
	{
		if (panelLayer.IsPanelVisible(screenId, out var isFadeIn, out var isFadeOut, out var ctl))
		{
			if (isFadeIn)
			{
				return;
			}
			if (!isFadeOut)
			{
				CSnapLogInstance.Warning("Error! {0} already Visible!", screenId);
				return;
			}
			ctl.ForceClose();
		}
		panelLayer.OpenScreenById(screenId, parentIds);
	}

	public void OpenPanel<T>(string screenId, T param, string parentIds = null) where T : IParameterData
	{
		panelLayer.OpenScreenById(screenId, param, parentIds);
	}

	public void ClosePanel(string screenId)
	{
		panelLayer.CloseScreenById(screenId);
	}

	public void RegisterPanel<TPanel>(string screenId, TPanel controller) where TPanel : IPanelController
	{
		panelLayer.RegisterScreen(screenId, controller);
	}

	public void UnregisterPanel<TPanel>(string screenId, TPanel controller) where TPanel : IPanelController
	{
		panelLayer.UnregisterScreen(screenId, controller);
	}

	public void OpenScreen<T>(string screenId, T param, string parentIds = null, bool isImmediate = false) where T : IParameterData
	{
		if (IsScreenRegistered(screenId, out var type))
		{
			if (type == typeof(IWindowController))
			{
				OpenWindow(screenId, param, isImmediate);
			}
			else if (type == typeof(IPanelController))
			{
				OpenPanel(screenId, param, parentIds);
			}
		}
		else
		{
			CSnapLogInstance.Error($"Tried to open Screen id {screenId} but it's not registered as Window or Panel!");
		}
	}

	public void OpenScreen(string screenId, string parentIds = null, bool isImmediate = false)
	{
		if (IsScreenRegistered(screenId, out var type))
		{
			if (type == typeof(IWindowController))
			{
				OpenWindow(screenId, isImmediate);
			}
			else if (type == typeof(IPanelController))
			{
				OpenPanel(screenId, parentIds);
			}
		}
		else
		{
			CSnapLogInstance.Error($"Tried to open Screen id {screenId} but it's not registered as Window or Panel!");
		}
	}

	public void CloseScreen(string screenId)
	{
		if (IsScreenRegistered(screenId, out var type))
		{
			if (type == typeof(IWindowController))
			{
				CloseWindow(screenId);
			}
			else if (type == typeof(IPanelController))
			{
				ClosePanel(screenId);
			}
		}
		else
		{
			CSnapLogInstance.Error($"Tried to Close Screen id {screenId} but it's not registered as Window or Panel!");
		}
	}

	public void RegisterScreen(string screenId, IUIScreenController controller)
	{
		if (controller is IWindowController controller2)
		{
			windowLayer.RegisterScreen(screenId, controller2);
		}
		else if (controller is IPanelController controller3)
		{
			panelLayer.RegisterScreen(screenId, controller3);
		}
	}

	public void ReparentScreen(IUIScreenController controller, Transform screenTransform)
	{
		controller.IsInCache = false;
		if (controller is IWindowController)
		{
			if (screenTransform != null)
			{
				windowLayer.ReparentScreen(controller, screenTransform);
			}
		}
		else if (controller is IPanelController && screenTransform != null)
		{
			panelLayer.ReparentScreen(controller, screenTransform);
		}
	}

	public void ReparentScreenToCache(IUIScreenController controller, Transform screenTransform)
	{
		controller.IsInCache = true;
		if (controller is IWindowController)
		{
			if (screenTransform != null)
			{
				windowLayer.ReparentScreenToCache(screenTransform);
			}
		}
		else if (controller is IPanelController && screenTransform != null)
		{
			panelLayer.ReparentScreenToCache(screenTransform);
		}
	}

	public bool IsScreenOpen(string screenId)
	{
		if (!panelLayer.IsPanelVisible(screenId))
		{
			return windowLayer.IsWindowVisible(screenId);
		}
		return true;
	}

	public bool IsScreenShow(string screenId)
	{
		if (!panelLayer.IsPanelShow(screenId))
		{
			return windowLayer.IsWindowShow(screenId);
		}
		return true;
	}

	public bool IsScreenHide(string screenId)
	{
		if (!panelLayer.IsPanelHide(screenId))
		{
			return windowLayer.IsWindowHide(screenId);
		}
		return true;
	}

	public Transform FindUINodeByPath(string screenId, string path)
	{
		if (windowLayer.IsScreenRegistered(screenId))
		{
			return windowLayer.FindUINodeByPath(screenId, path);
		}
		if (panelLayer.IsScreenRegistered(screenId))
		{
			return panelLayer.FindUINodeByPath(screenId, path);
		}
		return null;
	}

	public bool IsScreenRegistered(string screenId)
	{
		if (windowLayer.IsScreenRegistered(screenId))
		{
			return true;
		}
		if (panelLayer.IsScreenRegistered(screenId))
		{
			return true;
		}
		return false;
	}

	public bool IsScreenRegistered(string screenId, out Type type)
	{
		if (windowLayer.IsScreenRegistered(screenId))
		{
			type = typeof(IWindowController);
			return true;
		}
		if (panelLayer.IsScreenRegistered(screenId))
		{
			type = typeof(IPanelController);
			return true;
		}
		type = null;
		return false;
	}

	public bool GetRegisteredScreen(string screenId, out IUIScreenController ctl)
	{
		if (windowLayer.GetRegisteredScreen(screenId, out var ctl2))
		{
			ctl = ctl2;
			return true;
		}
		if (panelLayer.GetRegisteredScreen(screenId, out var ctl3))
		{
			ctl = ctl3;
			return true;
		}
		ctl = null;
		return false;
	}

	public void LockUITouch()
	{
		if (!(blockerLayer == null))
		{
			blockerLayer.LockUITouch();
		}
	}

	public void UnLockUITouch()
	{
		if (!(blockerLayer == null))
		{
			blockerLayer.UnLockUITouch();
		}
	}

	public void UnLockAllUITouch()
	{
		if (!(blockerLayer == null))
		{
			blockerLayer.UnLockAllUITouch();
		}
	}

	public void SetInGame(bool value)
	{
		_inGame = value;
		blockerLayer?.Reset();
	}

	public void AddTransition(IUIScreenController screen)
	{
		_ = _inGame;
	}

	public void RemoveTransition(IUIScreenController screen)
	{
		_ = _inGame;
	}

	public void ResetAllScreen()
	{
		windowLayer.ResetAll();
		panelLayer.ResetAll();
	}

	public int GetOrderByLayer(UILayer layer)
	{
		if (layer == UILayer.Window)
		{
			return (int)Mathf.Log((float)layer, 2f) * 1000 + 200;
		}
		if (ShouldResetLayer(layer))
		{
			ResetLayerOrders(layer);
		}
		int num = _layerMaxOrders.get_Item(layer) + 100;
		_layerMaxOrders.set_Item(layer, num);
		return num;
	}

	public void ReleaseOrder(UILayer layer, int order)
	{
		if (order >= _layerMaxOrders.get_Item(layer))
		{
			_layerMaxOrders.get_Item(layer) -= 100;
		}
	}

	private bool ShouldResetLayer(UILayer layer)
	{
		int num = _layerMaxOrders.get_Item(layer) + 100;
		int num2 = (int)Mathf.Log((float)layer, 2f) * 1000 + 1000;
		return num >= num2;
	}

	private void ResetLayerOrders(UILayer layer)
	{
		_layerMaxOrders.set_Item(layer, (int)Mathf.Log((float)layer, 2f) * 1000);
		switch (layer)
		{
		case UILayer.PopWindow:
			windowLayer.ResetPopWindowOrder();
			break;
		case UILayer.Panel:
		case UILayer.PopPanel:
		case UILayer.CompulsionPanel:
		case UILayer.TipsPanel:
		case UILayer.TutorialPanel:
		case UILayer.SystemPanel:
			panelLayer.ResetPanelLayerOrder(layer);
			break;
		}
	}

	public int GetOrderByLayerOld(UILayer uilayer)
	{
		int num = (int)Mathf.Log((float)uilayer, 2f);
		int num2 = 0;
		switch (uilayer)
		{
		case UILayer.Window:
			num2 = 2;
			break;
		case UILayer.Panel:
			num2 = panelLayer.GetPanelCount(uilayer);
			break;
		case UILayer.PopWindow:
			num2 = windowLayer.GetPopWindowCount();
			break;
		case UILayer.PopPanel:
			num2 = panelLayer.GetPanelCount(uilayer);
			break;
		case UILayer.TutorialPanel:
			num2 = panelLayer.GetPanelCount(uilayer);
			break;
		case UILayer.SystemPanel:
			num2 = panelLayer.GetPanelCount(uilayer);
			break;
		}
		return num * 1000 + num2 * 100;
	}

	public void HideScreen(string screenId)
	{
		if (GetRegisteredScreen(screenId, out var ctl) && ctl.IsVisible)
		{
			ctl.Hide();
		}
	}

	public void ShowScreen(string screenId)
	{
		if (GetRegisteredScreen(screenId, out var ctl) && ctl.IsVisible)
		{
			ctl.Show();
		}
	}

	public void HideAllScreen()
	{
		windowLayer.HideAll();
		panelLayer.HideAll();
	}

	public void ShowAllScreen()
	{
		windowLayer.ShowAll();
		panelLayer.ShowAll();
	}

	public void HideAllPanel()
	{
		panelLayer.HideAll();
	}

	public void ShowAllPanel()
	{
		panelLayer.ShowAll();
	}

	public void CloseAll(string[] exceptions = null, bool animate = false)
	{
		CloseAllWindows(exceptions, animate);
		CloseAllPanels(exceptions, animate);
	}

	public void CloseAllPanels(string[] exceptions = null, bool animate = false)
	{
		panelLayer.CloseAll(exceptions, animate);
	}

	public void ClosePanelByLayer(PanelPriority layer, bool animate = false)
	{
		panelLayer.ClosePanelByLayer(layer, animate);
	}

	public void HidePanelByLayer(PanelPriority layer)
	{
		panelLayer.HidePanelByLayer(layer);
	}

	public void ShowPanelByLayer(PanelPriority layer)
	{
		panelLayer.ShowPanelByLayer(layer);
	}

	public void CloseAllWindows(string[] exceptions = null, bool animate = false)
	{
		windowLayer.CloseAll(exceptions, animate);
	}

	public void CloseAllPopWindows(bool animate = false)
	{
		windowLayer.CloseAllPop(animate);
	}

	public void ClearAllCache()
	{
		ClearAllWindowsCache();
		ClearAllPanelsCache();
	}

	public void ClearAllWindowsCache()
	{
		windowLayer.ClearAllCache();
	}

	public void ClearAllPanelsCache()
	{
		panelLayer.ClearAllCache();
	}

	public void SwitchCacheScreensLanguage()
	{
		windowLayer.SwitchCacheScreensLanguage();
		panelLayer.SwitchCacheScreensLanguage();
	}

	public void OnUIBattleShutDown()
	{
		foreach (KeyValuePair<string, IHUDUpdateWithWorld> item in _dcIHUDUpdateWithWorld)
		{
			item.Value?.OnBattleUIShutDown();
		}
	}

	public void OnBattleUIDisconnect()
	{
		foreach (KeyValuePair<string, IHUDUpdateWithWorld> item in _dcIHUDUpdateWithWorld)
		{
			item.Value?.OnBattleUIDisconnect();
		}
	}

	public void OnECSWorldCompleted(bool isInited)
	{
		curIsECSWorldInited = isInited;
		foreach (KeyValuePair<string, IHUDUpdateWithWorld> item in _dcIHUDUpdateWithWorld)
		{
			item.Value?.ECSWorldCompleted(isInited);
		}
	}

	public void OnBattleUIReconnectSuccess()
	{
		foreach (KeyValuePair<string, IHUDUpdateWithWorld> item in _dcIHUDUpdateWithWorld)
		{
			item.Value?.OnBattleUIReconnectSuccess();
		}
	}

	public void OnBattleUIConnected()
	{
		foreach (KeyValuePair<string, IHUDUpdateWithWorld> item in _dcIHUDUpdateWithWorld)
		{
			item.Value?.OnBattleUIConnected();
		}
	}

	public void OnAllECSWorldCompleted(bool isECSWorldComplete)
	{
		foreach (KeyValuePair<string, IHUDUpdateWithWorld> item in _dcIHUDUpdateWithWorld)
		{
			item.Value.IsECSWorldInited = isECSWorldComplete;
		}
	}

	public void AddECSBattleUI(IHUDUpdateWithWorld ctl)
	{
		if (ctl != null && !_dcIHUDUpdateWithWorld.ContainsKey(ctl.GetScreenID))
		{
			ctl.IsECSWorldInited = curIsECSWorldInited;
			_dcIHUDUpdateWithWorld.Add(ctl.GetScreenID, ctl);
		}
	}

	public void RemoveECSBattleUI(IHUDUpdateWithWorld ctl)
	{
		if (ctl != null && _dcIHUDUpdateWithWorld.ContainsKey(ctl.GetScreenID))
		{
			ctl.IsECSWorldInited = false;
			_dcIHUDUpdateWithWorld.Remove(ctl.GetScreenID);
		}
	}

	public void AddUpdate(IUIScreenController ctl, int tick = 0)
	{
		if (_dcUpdateUIScreen.ContainsKey(ctl.ScreenId))
		{
			CSnapLogInstance.Error("[UI Frame] UI Frame Already Add UpdateUIScreen " + ctl.ScreenId + ", Please Check where Call It!");
			return;
		}
		_dcUpdateUIScreen.Add(ctl.ScreenId, new WindowTickData(ctl, tick));
		if (!_lstUpdateUIScreen.Contains(ctl.ScreenId))
		{
			_lstUpdateUIScreen.Add(ctl.ScreenId);
		}
	}

	public void RemoveUpdate(IUIScreenController ctl)
	{
		_dcUpdateUIScreen.Remove(ctl.ScreenId);
		_lstUpdateUIScreen.Remove(ctl.ScreenId);
	}

	public void AddLateUpdate(IUIScreenController ctl, int tick = 0)
	{
		if (_dcLateUpdateUIScreen.ContainsKey(ctl.ScreenId))
		{
			CSnapLogInstance.Error("[UI Frame] UI Frame Already Add LateUpdateUIScreen " + ctl.ScreenId + ", Please Check where Call It!");
			return;
		}
		_dcLateUpdateUIScreen.Add(ctl.ScreenId, new WindowTickData(ctl, tick));
		if (!_lstLateUpdateUIScreen.Contains(ctl.ScreenId))
		{
			_lstLateUpdateUIScreen.Add(ctl.ScreenId);
		}
	}

	public void RemoveLateUpdate(IUIScreenController ctl)
	{
		_dcLateUpdateUIScreen.Remove(ctl.ScreenId);
		_lstLateUpdateUIScreen.Remove(ctl.ScreenId);
	}

	public void AddFixedUpdate(IUIScreenController ctl, int tick = 0)
	{
		if (_dcFixedUpdateUIScreen.ContainsKey(ctl.ScreenId))
		{
			CSnapLogInstance.Error("[UI Frame] UI Frame Already Add FixedUpdateUIScreen " + ctl.ScreenId + ", Please Check where Call It!");
			return;
		}
		_dcFixedUpdateUIScreen.Add(ctl.ScreenId, new WindowTickData(ctl, tick));
		if (!_lstFixedUpdateUIScreen.Contains(ctl.ScreenId))
		{
			_lstFixedUpdateUIScreen.Add(ctl.ScreenId);
		}
	}

	public void RemoveFixedUpdate(IUIScreenController ctl)
	{
		_dcFixedUpdateUIScreen.Remove(ctl.ScreenId);
		_lstFixedUpdateUIScreen.Remove(ctl.ScreenId);
	}

	public uint AddUpdate(IUIItemView itemView, int tick = 0)
	{
		ItemViewTickData itemViewTickData = new ItemViewTickData(itemView, tick);
		itemViewTickData.updateId = GetNewUpdateId();
		_dcUpdateUIItemView.Add(itemViewTickData.updateId, itemViewTickData);
		_lstUpdateUIItemView.Add(itemViewTickData.updateId);
		return itemViewTickData.updateId;
	}

	public void RemoveUpdate(uint updateId)
	{
		_dcUpdateUIItemView.Remove(updateId);
		_lstUpdateUIItemView.Remove(updateId);
	}

	public uint AddLateUpdate(IUIItemView itemView, int tick = 0)
	{
		ItemViewTickData itemViewTickData = new ItemViewTickData(itemView, tick);
		itemViewTickData.updateId = GetNewUpdateId();
		_dcLateUpdateUIItemView.Add(itemViewTickData.updateId, itemViewTickData);
		_lstLateUpdateUIItemView.Add(itemViewTickData.updateId);
		return itemViewTickData.updateId;
	}

	public void RemoveLateUpdate(uint updateId)
	{
		_dcLateUpdateUIItemView.Remove(updateId);
		_lstLateUpdateUIItemView.Remove(updateId);
	}

	public uint AddFixedUpdate(IUIItemView itemView, int tick = 0)
	{
		ItemViewTickData itemViewTickData = new ItemViewTickData(itemView, tick);
		itemViewTickData.updateId = GetNewUpdateId();
		_dcFixedUpdateUIItemView.Add(itemViewTickData.updateId, itemViewTickData);
		_lstFixedUpdateUIItemView.Add(itemViewTickData.updateId);
		return itemViewTickData.updateId;
	}

	public void RemoveFixedUpdate(uint updateId)
	{
		_dcFixedUpdateUIItemView.Remove(updateId);
		_lstFixedUpdateUIItemView.Remove(updateId);
	}

	private uint GetNewUpdateId()
	{
		if (!_dcUpdateUIItemView.ContainsKey(++nextUpdateId))
		{
			return nextUpdateId;
		}
		for (uint num = 0u; num < 10000; num++)
		{
			if (!_dcUpdateUIItemView.ContainsKey(++nextUpdateId))
			{
				return nextUpdateId;
			}
		}
		return 0u;
	}

	public uint AddUpdate(IUIComponent uiComponent, int tick = 0)
	{
		UIComponentTickData uIComponentTickData = new UIComponentTickData(uiComponent, tick);
		uIComponentTickData.updateId = GetUIComponentUpdateId();
		_dcUpdateUIComponent.Add(uIComponentTickData.updateId, uIComponentTickData);
		_lstUpdateUIComponent.Add(uIComponentTickData.updateId);
		return uIComponentTickData.updateId;
	}

	public void RemoveUIComponentUpdate(uint updateId)
	{
		_dcUpdateUIComponent.Remove(updateId);
		_lstUpdateUIComponent.Remove(updateId);
	}

	public uint AddLateUpdate(IUIComponent uiComponent, int tick = 0)
	{
		UIComponentTickData uIComponentTickData = new UIComponentTickData(uiComponent, tick);
		uIComponentTickData.updateId = GetUIComponentUpdateId();
		_dcLateUpdateUIComponent.Add(uIComponentTickData.updateId, uIComponentTickData);
		_lstLateUpdateUIComponent.Add(uIComponentTickData.updateId);
		return uIComponentTickData.updateId;
	}

	public void RemoveUIComponentLateUpdate(uint updateId)
	{
		_dcLateUpdateUIComponent.Remove(updateId);
		_lstLateUpdateUIComponent.Remove(updateId);
	}

	public uint AddFixedUpdate(IUIComponent uiComponent, int tick = 0)
	{
		UIComponentTickData uIComponentTickData = new UIComponentTickData(uiComponent, tick);
		uIComponentTickData.updateId = GetUIComponentUpdateId();
		_dcFixedUpdateUIComponent.Add(uIComponentTickData.updateId, uIComponentTickData);
		_lstFixedUpdateUIComponent.Add(uIComponentTickData.updateId);
		return uIComponentTickData.updateId;
	}

	public void RemoveUIComponentFixedUpdate(uint updateId)
	{
		_dcFixedUpdateUIComponent.Remove(updateId);
		_lstFixedUpdateUIComponent.Remove(updateId);
	}

	private uint GetUIComponentUpdateId()
	{
		if (!_dcUpdateUIComponent.ContainsKey(++nextUIComponentUpdateId))
		{
			return nextUIComponentUpdateId;
		}
		for (uint num = 0u; num < 10000; num++)
		{
			if (!_dcUpdateUIComponent.ContainsKey(++nextUIComponentUpdateId))
			{
				return nextUIComponentUpdateId;
			}
		}
		return 0u;
	}
}
