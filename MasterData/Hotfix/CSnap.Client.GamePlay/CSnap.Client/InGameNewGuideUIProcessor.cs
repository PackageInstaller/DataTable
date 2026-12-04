using CSnap.Core;
using CustomGamePlay;
using cfg.client;

namespace CSnap.Client;

public class InGameNewGuideUIProcessor : InGameUIProcessor
{
	public static bool PanelAllOpen;

	public override void StartStateProcess(uint idMS)
	{
		base.StartStateProcess(idMS);
		PanelAllOpen = false;
		InitInGameUI();
		ShowAllScreen(idMS);
	}

	private static void ShowAllScreen(uint idMS)
	{
		int modeIdByIdMS = (int)LevelUtils.GetModeIdByIdMS(idMS);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameWindowController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("HUDPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("FirePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePlayerHudPanelController");
		if (MonoSingleton<GameSettingManager>.Instance.s_SubBtnFire == 1)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LeftFirePanelController");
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
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ReloadAmmoPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("MiniMapPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SprintPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("JoyStickPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SwitchAutoFirePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SwitchBattleRolePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("HurtHPFramePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BeScannedPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BossProgressPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleHitCountPanelController", "DamageTextPanelController");
		GameStoreMode gameStoreMode = PbConfigManager.GetTables().TbGameStoreMode.Get(modeIdByIdMS);
		if (gameStoreMode != null && gameStoreMode.IsShow)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BtnHUDStorePanelController");
			MonoSingleton<UIViewManager>.Instance.RegisterScreen("BattleStoreMainPanelController");
		}
		PanelAllOpen = true;
		InGameUIProcessor.HandleCommon(idMS);
	}

	public override void EndStateProcess()
	{
		Signals.Get<InGameAllPanelCloseSignal>().Dispatch();
		ResetInGameUI();
		MonoSingleton<UIViewManager>.Instance.CloseAllScreenOutGame();
	}
}
