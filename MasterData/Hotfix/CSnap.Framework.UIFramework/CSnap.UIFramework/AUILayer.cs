using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CSnap.UIFramework;

public abstract class AUILayer<TScreen> : MonoBehaviour where TScreen : IUIScreenController
{
	protected Dictionary<string, TScreen> registeredScreens;

	protected UIFrame uiFrame;

	private List<TScreen> _screensToRemove = new List<TScreen>(30);

	public UIFrame UiFrame
	{
		set
		{
			uiFrame = value;
		}
	}

	public abstract void OpenScreen(TScreen screen, string parentIds = null, bool isImmediate = false);

	public abstract void OpenScreen<TProps>(TScreen screen, TProps properties, string parentIds = null, bool isImmediate = false) where TProps : IScreenProperties;

	public virtual void CloseScreen(TScreen screen)
	{
		screen.ClearAllChildPanel();
	}

	public virtual void Initialize()
	{
		registeredScreens = new Dictionary<string, TScreen>();
	}

	public virtual void ReparentScreen(IUIScreenController controller, Transform screenTransform)
	{
		screenTransform.SetParent(transform, worldPositionStays: false);
	}

	public void ReparentScreenToCache(Transform screenTransform)
	{
		screenTransform.SetParent(uiFrame.CacheTrans, worldPositionStays: false);
	}

	public void RegisterScreen(string screenId, TScreen controller)
	{
		if (!registeredScreens.ContainsKey(screenId))
		{
			ProcessScreenRegister(screenId, controller);
		}
		else
		{
			Debug.LogError("[AUILayerController] Screen controller already registered for id: " + screenId);
		}
	}

	public void UnregisterScreen(string screenId, TScreen controller)
	{
		if (registeredScreens.ContainsKey(screenId))
		{
			ProcessScreenUnregister(screenId, controller);
		}
		else
		{
			Debug.LogError("[AUILayerController] Screen controller not registered for id: " + screenId);
		}
	}

	public bool GetRegisteredScreen(string screenId, out TScreen ctl)
	{
		if (registeredScreens.TryGetValue(screenId, out ctl))
		{
			return true;
		}
		return false;
	}

	public void OpenScreenById(string screenId, string parentIds = null, bool isImmediate = false)
	{
		if (registeredScreens.TryGetValue(screenId, out var value))
		{
			OpenScreen(value, parentIds, isImmediate);
			APanelController aPanelController = value as APanelController;
			if (aPanelController != null)
			{
				parentIds = GetParentIds(parentIds, aPanelController.InGameUILayer);
			}
			if (!string.IsNullOrEmpty(parentIds) && uiFrame.GetRegisteredScreen(parentIds, out var ctl))
			{
				ctl.AddChildPanel(value);
			}
		}
		else
		{
			Debug.LogError("[AUILayerController] Screen ID " + screenId + " not registered to this layer!");
		}
	}

	public void OpenScreenById<T>(string screenId, T param, string parentIds = null, bool isImmediate = false) where T : IParameterData
	{
		if (registeredScreens.TryGetValue(screenId, out var value))
		{
			IScreenProperties properties;
			if (value is AWindowController aWindowController)
			{
				properties = new WindowProperties(aWindowController.WindowPriority, aWindowController.HideOnForegroundLost, aWindowController.IsPopup, aWindowController.IsUnique, aWindowController.SkipCloseEnStack, aWindowController.AlwaysPlayAnim, param);
			}
			else
			{
				if (!(value is APanelController aPanelController))
				{
					Debug.LogError("[AUILayerController] Screen ID " + screenId + " AScreenController is not Window or Panel!");
					return;
				}
				properties = new PanelProperties(aPanelController.Priority, aPanelController.AlwaysPlayAnim, param);
			}
			OpenScreen(value, properties, parentIds, isImmediate);
			APanelController aPanelController2 = value as APanelController;
			if (aPanelController2 != null)
			{
				parentIds = GetParentIds(parentIds, aPanelController2.InGameUILayer);
			}
			if (!string.IsNullOrEmpty(parentIds) && uiFrame.GetRegisteredScreen(parentIds, out var ctl))
			{
				ctl.AddChildPanel(value);
			}
		}
		else
		{
			Debug.LogError("[AUILayerController] Screen ID " + screenId + " not registered!");
		}
	}

	public void CloseScreenById(string screenId)
	{
		if (registeredScreens.TryGetValue(screenId, out var value))
		{
			CloseScreen(value);
		}
		else
		{
			Debug.LogError("[AUILayerController] Could not hide Screen ID " + screenId + " as it is not registered to this layer!");
		}
	}

	public bool IsScreenRegistered(string screenId)
	{
		return registeredScreens.ContainsKey(screenId);
	}

	public virtual void ShowAll()
	{
		foreach (KeyValuePair<string, TScreen> registeredScreen in registeredScreens)
		{
			if (registeredScreen.Value.IsVisible)
			{
				registeredScreen.Value.Show();
			}
		}
	}

	public virtual void HideAll()
	{
		foreach (KeyValuePair<string, TScreen> registeredScreen in registeredScreens)
		{
			if (registeredScreen.Value.IsVisible)
			{
				registeredScreen.Value.Hide();
			}
		}
	}

	public virtual void ResetAll()
	{
		foreach (KeyValuePair<string, TScreen> registeredScreen in registeredScreens)
		{
			if (registeredScreen.Value.IsVisible)
			{
				Debug.Log("****  " + registeredScreen.Value.ScreenId + " Reset!");
				registeredScreen.Value.Reset();
			}
		}
	}

	public virtual void CloseAll(string[] exceptions = null, bool shouldAnimateWhenHiding = false)
	{
		foreach (KeyValuePair<string, TScreen> registeredScreen in registeredScreens)
		{
			if (registeredScreen.Value.IsVisible && (exceptions == null || !exceptions.Contains(registeredScreen.Key)))
			{
				registeredScreen.Value.ClearAllChildPanel();
				registeredScreen.Value.Close(shouldAnimateWhenHiding);
			}
		}
	}

	public virtual void ClearAllCache()
	{
		_screensToRemove.Clear();
		foreach (KeyValuePair<string, TScreen> registeredScreen in registeredScreens)
		{
			if (!registeredScreen.Value.IsVisible)
			{
				_screensToRemove.Add(registeredScreen.Value);
			}
		}
		foreach (TScreen item in _screensToRemove)
		{
			item.Clear();
		}
	}

	public void ClearCacheScreenChild()
	{
		foreach (KeyValuePair<string, TScreen> registeredScreen in registeredScreens)
		{
			if (registeredScreen.Value.IsInCache)
			{
				registeredScreen.Value.ClearChildDic();
			}
		}
	}

	public void SwitchCacheScreensLanguage()
	{
		foreach (KeyValuePair<string, TScreen> registeredScreen in registeredScreens)
		{
			if (!registeredScreen.Value.IsVisible)
			{
				TScreen value = registeredScreen.Value;
				value.IsLanguageDirty = true;
			}
		}
	}

	public Transform FindUINodeByPath(string panelId, string path)
	{
		if (registeredScreens.TryGetValue(panelId, out var value))
		{
			MonoBehaviour monoBehaviour = value as MonoBehaviour;
			if (string.IsNullOrEmpty(path))
			{
				return monoBehaviour.transform;
			}
			return monoBehaviour.transform.Find(path);
		}
		return null;
	}

	protected virtual void ProcessScreenRegister(string screenId, TScreen controller)
	{
		controller.ScreenId = screenId;
		registeredScreens.Add(screenId, controller);
		Action<IUIScreenController> screenDestroyed = (Action<IUIScreenController>)Delegate.Combine(controller.ScreenDestroyed, new Action<IUIScreenController>(OnScreenDestroyed));
		controller.ScreenDestroyed = screenDestroyed;
		Action<IUIScreenController> closeRequest = (Action<IUIScreenController>)Delegate.Combine(controller.CloseRequest, new Action<IUIScreenController>(OnCloseRequested));
		controller.CloseRequest = closeRequest;
		Action<IHUDUpdateWithWorld> onBattleScreenRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(controller.OnBattleScreenRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenRegister));
		controller.OnBattleScreenRegister = onBattleScreenRegister;
		Action<IHUDUpdateWithWorld> onBattleScreenUnRegister = (Action<IHUDUpdateWithWorld>)Delegate.Combine(controller.OnBattleScreenUnRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenUnRegister));
		controller.OnBattleScreenUnRegister = onBattleScreenUnRegister;
		Action<IHUDUpdateWithWorld, bool> eCSWorldCompleted = (Action<IHUDUpdateWithWorld, bool>)Delegate.Combine(controller.ECSWorldCompleted, new Action<IHUDUpdateWithWorld, bool>(OnECSWorldCompletedChange));
		controller.ECSWorldCompleted = eCSWorldCompleted;
	}

	protected virtual void ProcessScreenUnregister(string screenId, TScreen controller)
	{
		Action<IUIScreenController> screenDestroyed = (Action<IUIScreenController>)Delegate.Remove(controller.ScreenDestroyed, new Action<IUIScreenController>(OnScreenDestroyed));
		controller.ScreenDestroyed = screenDestroyed;
		registeredScreens.Remove(screenId);
		Action<IUIScreenController> closeRequest = (Action<IUIScreenController>)Delegate.Remove(controller.CloseRequest, new Action<IUIScreenController>(OnCloseRequested));
		controller.CloseRequest = closeRequest;
		Action<IHUDUpdateWithWorld> onBattleScreenRegister = (Action<IHUDUpdateWithWorld>)Delegate.Remove(controller.OnBattleScreenRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenRegister));
		controller.OnBattleScreenRegister = onBattleScreenRegister;
		Action<IHUDUpdateWithWorld> onBattleScreenUnRegister = (Action<IHUDUpdateWithWorld>)Delegate.Remove(controller.OnBattleScreenUnRegister, new Action<IHUDUpdateWithWorld>(OnBattleScreenUnRegister));
		controller.OnBattleScreenUnRegister = onBattleScreenUnRegister;
		Action<IHUDUpdateWithWorld, bool> eCSWorldCompleted = (Action<IHUDUpdateWithWorld, bool>)Delegate.Remove(controller.ECSWorldCompleted, new Action<IHUDUpdateWithWorld, bool>(OnECSWorldCompletedChange));
		controller.ECSWorldCompleted = eCSWorldCompleted;
	}

	private void OnScreenDestroyed(IUIScreenController screen)
	{
		if (!string.IsNullOrEmpty(screen.ScreenId) && registeredScreens.ContainsKey(screen.ScreenId))
		{
			UnregisterScreen(screen.ScreenId, (TScreen)screen);
		}
	}

	private void OnInAnimationBegin(IUIScreenController screen)
	{
		AddTransition(screen);
	}

	private void OnOutAnimationBegin(IUIScreenController screen)
	{
		AddTransition(screen);
	}

	private void OnInAnimationFinished(IUIScreenController screen)
	{
		RemoveTransition(screen);
	}

	private void OnOutAnimationFinished(IUIScreenController screen)
	{
		RemoveTransition(screen);
	}

	protected void OnECSWorldCompletedChange(IHUDUpdateWithWorld screen, bool ecsInited)
	{
		screen.IsECSWorldInited = ecsInited;
	}

	protected void OnBattleScreenRegister(IHUDUpdateWithWorld screen)
	{
		screen.Add2ECSInited();
	}

	protected void OnBattleScreenUnRegister(IHUDUpdateWithWorld screen)
	{
		screen.Remove2ECSInited();
	}

	private void OnUIFrameECSWorldCompleted(bool isECSWorldComplete)
	{
		uiFrame.OnAllECSWorldCompleted(isECSWorldComplete);
	}

	private void OnCloseRequested(IUIScreenController screen)
	{
		if (screen is TScreen screen2)
		{
			CloseScreen(screen2);
		}
		else
		{
			Debug.LogError("Invaild UIScreenController Type!!!!!");
		}
	}

	protected void AddTransition(IUIScreenController screen)
	{
		uiFrame.AddTransition(screen);
	}

	protected void RemoveTransition(IUIScreenController screen)
	{
		uiFrame.RemoveTransition(screen);
	}

	protected string GetParentIds(string parentIds, InGameUILayer layer)
	{
		if (string.IsNullOrEmpty(parentIds))
		{
			switch (layer)
			{
			case InGameUILayer.HUD:
				parentIds = "InGameHudPanelController";
				break;
			case InGameUILayer.Hurt:
				parentIds = "InGameHurtPanelController";
				break;
			case InGameUILayer.Dynamic:
				parentIds = "InGameDynamicPanelController";
				break;
			case InGameUILayer.Info:
				parentIds = "InGameInfoPanelController";
				break;
			case InGameUILayer.Function:
				parentIds = "InGameFunctionPanelController";
				break;
			case InGameUILayer.Input:
				parentIds = "InGameInputPanelController";
				break;
			case InGameUILayer.Tips:
				parentIds = "InGameTipsPanelController";
				break;
			}
		}
		return parentIds;
	}
}
