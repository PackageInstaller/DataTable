using System.Collections.Generic;
using CSnap.Core;

namespace CSnap.Client;

public class GameResultHideUIMonitor : IHudStateMonitor
{
	private readonly List<string> controllerCloseNames = new List<string>
	{
		"ChoosePoiLevelPanelController", "JoyStickPanelController", "FirePanelController", "LeftFirePanelController", "SkillDebutPanelController", "ReloadAmmoPanelController", "JumpPanelComtroller", "AimPanelController", "InteractTipPanelController", "ChangeGunPanelController",
		"SwitchAutoFirePanelController", "NewBackpackHudPanelController", "BDCDPanelController", "VotingHudPanelController", "GrenadePanelController", "SprintPanelController", "AmmoCountPanel", "CrosshairPanel_cross_1", "SwitchBattleRolePanelController", "WatchingTheBattlePanelController",
		"WatchingRescuedPanelController", "OthersRequestResurrectionPanelController", "BtnHUDBagPanelController", "SettingPanelController"
	};

	public void HudStateChangeCallBack(HudState hudChangeMask)
	{
		HudStateMask hudStateMask = MonoSingleton<UIViewManager>.Instance.GetHudStateMask();
		if (hudStateMask == null || !hudStateMask.GetHudState(hudChangeMask))
		{
			return;
		}
		foreach (string controllerCloseName in controllerCloseNames)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen(controllerCloseName);
		}
	}
}
