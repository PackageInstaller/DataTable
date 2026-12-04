using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class PlayerStateMonitor : IHudStateMonitor
{
	private readonly List<string> controllerCloseNames = new List<string>
	{
		"ChoosePoiLevelPanelController", "JoyStickPanelController", "FirePanelController", "LeftFirePanelController", "SkillDebutPanelController", "ReloadAmmoPanelController", "JumpPanelComtroller", "AimPanelController", "InteractTipPanelController", "ChangeGunPanelController",
		"SwitchAutoFirePanelController", "VotingHudPanelController", "GrenadePanelController", "SprintPanelController", "AmmoCountPanel", "CrosshairPanel_cross_1", "SwitchBattleRolePanelController", "BtnHUDBagPanelController", "SettingPanelController"
	};

	private readonly List<string> controllerCloseNames_Respawn_Open = new List<string>
	{
		"JoyStickPanelController", "FirePanelController", "LeftFirePanelController", "SkillDebutPanelController", "ReloadAmmoPanelController", "JumpPanelComtroller", "AimPanelController", "ChangeGunPanelController", "SwitchAutoFirePanelController", "VotingHudPanelController",
		"GrenadePanelController", "SprintPanelController", "AmmoCountPanel", "CrosshairPanel_cross_1", "SwitchBattleRolePanelController", "BtnHUDBagPanelController", "SettingPanelController"
	};

	public void HudStateChangeCallBack(HudState hudChangeMask)
	{
		HudStateMask hudStateMask = MonoSingleton<UIViewManager>.Instance.GetHudStateMask();
		if (hudStateMask == null)
		{
			return;
		}
		bool hudState = hudStateMask.GetHudState(hudChangeMask);
		bool flag = PawnUtil.IsDead(PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld()));
		if (hudState != flag)
		{
			return;
		}
		if (flag)
		{
			foreach (string controllerCloseName in controllerCloseNames)
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen(controllerCloseName);
			}
			return;
		}
		foreach (string item in controllerCloseNames_Respawn_Open)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen(item);
		}
	}
}
