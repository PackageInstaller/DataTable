#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.UIFramework;

public class WindowUILayer : AUILayer<IWindowController>
{
	[SerializeField]
	private WindowParaLayer priorityParaLayer;

	private Queue<WindowHistoryEntry> windowQueue;

	private CustomWindowStack<WindowHistoryEntry> windowHistory;

	private Dictionary<string, WindowHistoryEntry> popWindowDic;

	private Queue<WindowHistoryEntry> preOpenQueue;

	public IWindowController CurrentWindow { get; private set; }

	public Action InWindowHistotyEmpty { get; set; }

	private bool IsPreOpenWindowInProgress => preOpenQueue.Count > 0;

	public override void Initialize()
	{
		base.Initialize();
		registeredScreens = new Dictionary<string, IWindowController>();
		windowQueue = new Queue<WindowHistoryEntry>();
		windowHistory = new CustomWindowStack<WindowHistoryEntry>();
		popWindowDic = new Dictionary<string, WindowHistoryEntry>();
	}

	public override void OpenScreen(IWindowController screen, string parentIds = null, bool isImmediate = false)
	{
		OpenScreen<IWindowProperties>(screen, null, parentIds, isImmediate);
	}

	public override void OpenScreen<TProp>(IWindowController screen, TProp properties, string parentIds = null, bool isImmediate = false)
	{
		IWindowProperties windowProperties = properties as IWindowProperties;
		if (ShouldEnqueue(screen, windowProperties))
		{
			EnqueueWindow(screen, properties);
		}
		else
		{
			DoOpen(screen, windowProperties, isImmediate);
		}
	}

	public override void CloseScreen(IWindowController screen)
	{
		if (screen.IsPopup)
		{
			if (popWindowDic.ContainsKey(screen.ScreenId))
			{
				popWindowDic.Remove(screen.ScreenId);
			}
			base.CloseScreen(screen);
			screen.Close(animate: true);
		}
		else if (screen == CurrentWindow)
		{
			base.CloseScreen(screen);
			windowHistory.Pop();
			screen.Close(animate: true);
			CurrentWindow = null;
			if (windowQueue.Count > 0)
			{
				OpenNextInQueue();
			}
			else if (windowHistory.Count > 0)
			{
				OpenPreviousInHistory();
			}
			else
			{
				InWindowHistotyEmpty?.Invoke();
			}
		}
		else
		{
			Debug.LogError(string.Format("[WindowUILayer] Hide requested on WindowId {0} but that's not the currently open one ({1})! Ignoring request.", screen.ScreenId, (CurrentWindow != null) ? CurrentWindow.ScreenId : "current is null"));
		}
	}

	public override void CloseAll(string[] exceptions = null, bool shouldAnimateWhenHiding = false)
	{
		base.CloseAll(exceptions, shouldAnimateWhenHiding);
		CurrentWindow = null;
		ClearStack();
		ClearCacheScreenChild();
	}

	public void CloseAllPop(bool shouldAnimateWhenHiding = false)
	{
		foreach (KeyValuePair<string, IWindowController> registeredScreen in registeredScreens)
		{
			if (registeredScreen.Value.IsVisible && registeredScreen.Value.IsPopup)
			{
				registeredScreen.Value.ClearAllChildPanel();
				registeredScreen.Value.Close(shouldAnimateWhenHiding);
			}
		}
		popWindowDic.Clear();
	}

	public void ClearStack()
	{
		windowHistory.Clear();
		windowQueue.Clear();
		popWindowDic.Clear();
	}

	public override void ReparentScreen(IUIScreenController controller, Transform screenTransform)
	{
		if (!(controller is IWindowController windowController))
		{
			Debug.LogError("[WindowUILayer] Screen " + screenTransform.name + " is not a Window!");
		}
		else if (windowController.IsPopup)
		{
			priorityParaLayer.AddScreen(screenTransform);
			return;
		}
		base.ReparentScreen(controller, screenTransform);
	}

	private void EnqueueWindow<TProp>(IWindowController screen, TProp properties) where TProp : IScreenProperties
	{
		windowQueue.Enqueue(new WindowHistoryEntry(screen, (IWindowProperties)(object)properties, playAnim: false));
	}

	private bool ShouldEnqueue(IWindowController controller, IWindowProperties windowProp)
	{
		if (CurrentWindow == null && windowQueue.Count == 0)
		{
			return false;
		}
		if (windowProp != null && windowProp.SuppressPrefabProperties)
		{
			return windowProp.WindowQueuePriority != WindowPriority.ForceForeground;
		}
		if (controller.WindowPriority != WindowPriority.ForceForeground)
		{
			return true;
		}
		return false;
	}

	private void OpenPreviousInHistory()
	{
		if (windowHistory.Count > 0)
		{
			WindowHistoryEntry windowEntry = windowHistory.Pop();
			windowEntry.isOpenInHistory = true;
			DoOpen(windowEntry, playAnim: false);
		}
	}

	private void OpenNextInQueue()
	{
		if (windowQueue.Count > 0)
		{
			WindowHistoryEntry windowEntry = windowQueue.Dequeue();
			DoOpen(windowEntry, playAnim: false);
		}
	}

	private void DoOpen(IWindowController screen, IWindowProperties properties, bool isImmediate = false)
	{
		DoOpen(new WindowHistoryEntry(screen, properties, playAnim: true), playAnim: true, isImmediate);
	}

	private void DoOpen(WindowHistoryEntry windowEntry, bool playAnim = true, bool isImmediate = false)
	{
		bool flag = false;
		if (CurrentWindow == windowEntry.Screen)
		{
			Debug.LogWarning($"[WindowUILayer] The requested WindowId ({CurrentWindow.ScreenId}) is already open! This will add a duplicate to the history and might cause inconsistent behaviour. It is recommended that if you need to open the samescreen multiple times (eg: when implementing a warning message pop-up), it closes itself upon the player inputthat triggers the continuation of the flow.");
			return;
		}
		windowEntry.needPlayAnim = playAnim;
		if (CurrentWindow != null && CurrentWindow.HideOnForegroundLost && !windowEntry.Screen.IsPopup && !CurrentWindow.IsPopup)
		{
			flag = CurrentWindow.AlwaysPlayAnim;
			CurrentWindow.CloseToHistory(flag && !isImmediate);
			if (CurrentWindow.SkipCloseEnStack)
			{
				windowHistory.Pop();
			}
		}
		DoOpenWindow(windowEntry);
	}

	public bool IsWindowVisible(string windowId, out bool isFadeIn, out bool isFadeOut, out IWindowController ctl)
	{
		if (registeredScreens.TryGetValue(windowId, out var value))
		{
			isFadeIn = value.IsFadeIn;
			isFadeOut = value.IsFadeOut;
			ctl = value;
			return value.IsVisible;
		}
		isFadeIn = false;
		isFadeOut = false;
		ctl = null;
		return false;
	}

	public bool IsWindowVisible(string windowId)
	{
		if (registeredScreens.TryGetValue(windowId, out var value))
		{
			return value.IsVisible;
		}
		return false;
	}

	public bool IsWindowShow(string windowId)
	{
		if (registeredScreens.TryGetValue(windowId, out var value))
		{
			if (!value.IsFadeing)
			{
				return value.IsShow;
			}
			return false;
		}
		return false;
	}

	public bool IsWindowHide(string windowId)
	{
		if (registeredScreens.TryGetValue(windowId, out var value))
		{
			return !value.IsShow;
		}
		return false;
	}

	private void OnOutAnimationFinished(IUIScreenController screen)
	{
		WindowHistoryEntry windowEntry = default;
		if (preOpenQueue.Count > 0 && preOpenQueue.TryDequeue(ref windowEntry))
		{
			DoOpenWindow(windowEntry);
		}
	}

	private void OnInAnimationFinished(IUIScreenController screen)
	{
		WindowHistoryEntry windowEntry = default;
		if (preOpenQueue.Count > 0 && preOpenQueue.TryDequeue(ref windowEntry))
		{
			DoOpen(windowEntry, windowEntry.needPlayAnim);
		}
	}

	private void AddPreOpenWindow(WindowHistoryEntry windowEntry)
	{
		if (preOpenQueue.Contains(windowEntry))
		{
			Debug.LogError("[WindowUILayer] Screen " + windowEntry.Screen.ScreenId + " is pre opening!");
		}
		else
		{
			preOpenQueue.Enqueue(windowEntry);
		}
	}

	private void DoOpenWindow(WindowHistoryEntry windowEntry)
	{
		if (windowEntry.Screen.IsPopup)
		{
			popWindowDic.Add(windowEntry.Screen.ScreenId, windowEntry);
		}
		else
		{
			if (windowEntry.isUnique)
			{
				windowHistory.RemoveAll((WindowHistoryEntry entry) => entry.Screen.ScreenId == windowEntry.Screen.ScreenId);
			}
			windowHistory.Push(windowEntry);
			CurrentWindow = windowEntry.Screen;
		}
		if (windowEntry.Screen.AlwaysPlayAnim && !windowEntry.needPlayAnim)
		{
			windowEntry.needPlayAnim = true;
		}
		if (windowEntry.isOpenInHistory)
		{
			windowEntry.OpenInHistory(windowEntry.needPlayAnim);
			windowEntry.isOpenInHistory = false;
		}
		else
		{
			windowEntry.Open(windowEntry.needPlayAnim);
		}
	}

	public int GetPopWindowCount()
	{
		return popWindowDic.Count;
	}

	public void ResetPopWindowOrder()
	{
		int count = popWindowDic.Count;
		if (count <= 0)
		{
			return;
		}
		if (count >= 10)
		{
			CSnapLogInstance.Error("[UILayer] PopWindow Layer windows more than 10!!!!!");
			return;
		}
		WindowHistoryEntry[] array = new WindowHistoryEntry[count];
		int num = 0;
		foreach (WindowHistoryEntry value in popWindowDic.Values)
		{
			array[num++] = value;
		}
		Array.Sort(array, (WindowHistoryEntry a, WindowHistoryEntry b) => a.Screen.SortingOrder.CompareTo(b.Screen.SortingOrder));
		for (int num2 = 0; num2 < count; num2++)
		{
			array[num2].Screen.SortingOrder = uiFrame.GetOrderByLayer(UILayer.PopWindow);
		}
	}

	public IWindowController GetPanelEntityByScreenId(string screenId)
	{
		foreach (WindowHistoryEntry item in windowHistory)
		{
			if (item.Screen.ScreenId == screenId)
			{
				return item.Screen;
			}
		}
		if (popWindowDic.TryGetValue(screenId, out var value))
		{
			return value.Screen;
		}
		return null;
	}

	private void LogWindowHistory()
	{
	}
}
