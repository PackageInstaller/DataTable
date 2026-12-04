using System.Collections.Generic;
using CSnap.Core;

namespace CSnap.Client;

public class MinimapStateMonitor : IHudStateMonitor
{
	private readonly List<string> controllerVisualNames = new List<string>
	{
		"FirePanelController", "LeftFirePanelController", "SkillDebutPanelController", "TeamatePanel", "AimPanelController", "ChangeGunPanelController", "GrenadePanelController", "JumpPanelComtroller", "DamageTextPanelController", "GetHitHudPanel",
		"CrosshairPanel", "ReloadAmmoPanelController", "AmmoCountPanel", "SwitchAutoFirePanelController", "SwitchAutoAimAimAssistPanelController", "MiniMapPanelController", "NewBackpackHudPanelController", "BDCDPanelController", "BtnHUDBagPanelController", "SettingPanelController"
	};

	private readonly List<string> controllerCloseNames = new List<string> { "BackpackPanelController" };

	public void HudStateChangeCallBack(HudState hudChangeMask)
	{
		HudStateMask hudStateMask = MonoSingleton<UIViewManager>.Instance.GetHudStateMask();
		if (hudStateMask == null)
		{
			return;
		}
		bool flag = !hudStateMask.GetHudState(hudChangeMask);
		if (!flag)
		{
			foreach (string controllerCloseName in controllerCloseNames)
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen(controllerCloseName);
			}
		}
		SetVisualScreens(flag);
	}

	private void SetVisualScreens(bool isShow)
	{
		foreach (string controllerVisualName in controllerVisualNames)
		{
			if (isShow)
			{
				MonoSingleton<UIViewManager>.Instance.ShowScreen(controllerVisualName);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.HideScreen(controllerVisualName);
			}
		}
	}
}
