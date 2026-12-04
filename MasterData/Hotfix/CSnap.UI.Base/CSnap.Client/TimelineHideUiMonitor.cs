using System.Collections.Generic;
using CSnap.Core;

namespace CSnap.Client;

public class TimelineHideUiMonitor : IHudStateMonitor
{
	private readonly List<string> controllerCloseNames = new List<string>();

	private readonly List<string> controllerOpenNames = new List<string>();

	public void HudStateChangeCallBack(HudState hudChangeMask)
	{
		HudStateMask hudStateMask = MonoSingleton<UIViewManager>.Instance.GetHudStateMask();
		if (hudStateMask == null)
		{
			return;
		}
		if (hudStateMask.GetHudState(hudChangeMask))
		{
			foreach (string controllerOpenName in controllerOpenNames)
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen(controllerOpenName);
			}
			return;
		}
		foreach (string controllerCloseName in controllerCloseNames)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen(controllerCloseName);
		}
	}
}
