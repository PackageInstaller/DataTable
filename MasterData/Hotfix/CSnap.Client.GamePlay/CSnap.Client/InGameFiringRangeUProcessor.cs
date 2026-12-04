using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class InGameFiringRangeUProcessor : InGameUIProcessor
{
	public static uint idMS { get; set; }

	public override void StartStateProcess(uint idMS)
	{
		base.StartStateProcess(idMS);
		InitInGameUI();
		ShowAllScreen(idMS);
	}

	private static void ShowAllScreen(uint idMS)
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameWindowController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("HUDPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("FirePanelController");
		if (MonoSingleton<GameSettingManager>.Instance.s_SubBtnFire == 1)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LeftFirePanelController");
		}
		int modeIdByIdMS = (int)LevelUtils.GetModeIdByIdMS(idMS);
		if (MonoSingleton<GameSettingManager>.Instance.SubFireBtnVisible(modeIdByIdMS))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SubFirePanelController");
		}
		if (MonoSingleton<GameSettingManager>.Instance.SubFireBtnVisible(modeIdByIdMS))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SubFirePanelController");
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SkillDebutPanelController");
		if (MonoSingleton<GameSettingManager>.Instance.AimBtnVisible())
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("AimPanelController");
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("JumpPanelComtroller");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("DamageTextPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("GetHitHudPanel");
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("ReloadAmmoPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("MiniMapPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SprintPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SwitchAutoFirePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("JoyStickPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SwitchBattleRolePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("FiringRangeChangeRoleBtnPanelController");
		InGameUIProcessor.HandleCommon(idMS);
	}

	public override void EndStateProcess()
	{
		ResetInGameUI();
		MonoSingleton<UIViewManager>.Instance.CloseAllScreenOutGame();
	}
}
