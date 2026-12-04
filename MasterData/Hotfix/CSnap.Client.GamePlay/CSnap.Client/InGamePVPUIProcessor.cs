using CSnap.Core;

namespace CSnap.Client;

public class InGamePVPUIProcessor : InGameUIProcessor
{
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
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePlayerHudPanelController");
		if (MonoSingleton<GameSettingManager>.Instance.s_SubBtnFire == 1)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LeftFirePanelController");
		}
		if (MonoSingleton<GameSettingManager>.Instance.s_PlayerHudEnabled == 1)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePlayerHudPanelController");
		}
		int s_AimingMode = MonoSingleton<GameSettingManager>.Instance.s_AimingMode;
		if (s_AimingMode == 2 || s_AimingMode == 3)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SubFirePanelController");
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SkillDebutPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("TeamatePanel");
		if (MonoSingleton<GameSettingManager>.Instance.AimBtnVisible())
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("AimPanelController");
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("JumpPanelComtroller");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("DamageTextPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("GetHitHudPanel");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ReloadAmmoPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("MiniMapPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SprintPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("JoyStickPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemObtainPromptPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BtnHUDChatPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SimpleChatPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SpeakPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("AudioPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("InvincibleBuffPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("HurtHPFramePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BeScannedPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleHitCountPanelController", "DamageTextPanelController");
		InGameUIProcessor.HandleCommon(idMS);
	}

	public override void EndStateProcess()
	{
		Signals.Get<InGameAllPanelCloseSignal>().Dispatch();
		ResetInGameUI();
		MonoSingleton<UIViewManager>.Instance.CloseAllScreenOutGame();
	}
}
