using CSnap.Core;
using CustomGamePlay;
using cfg.client;

namespace CSnap.Client;

public class InGameARAMUIProcessor : InGameUIProcessor
{
	public override void StartStateProcess(uint idMS)
	{
		base.StartStateProcess(idMS);
		InitInGameUI();
		ShowAllScreen(idMS);
	}

	private static void ShowAllScreen(uint idMS)
	{
		int modeIdByIdMS = (int)LevelUtils.GetModeIdByIdMS(idMS);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameWindowController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("HUDPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("FirePanelController");
		if (MonoSingleton<GameSettingManager>.Instance.s_SubBtnFire == 1)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LeftFirePanelController");
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePlayerHudPanelController");
		if (MonoSingleton<GameSettingManager>.Instance.SubFireBtnVisible(modeIdByIdMS))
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
		MonoSingleton<UIViewManager>.Instance.OpenScreen("PVPKillFeedbackPanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("BattlePvpbrawlPlayerInfoPanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("ObserverPanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("BattleDamageSourcePanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("DirectionGuideMultiPanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("MonsterLineBuffPanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("BattleKillTipsPanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("SettingWindowController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("ModeBroadcastPanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("BattlePlayerStatTipPanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("BattleTextTipsNormalPanelController");
		MonoSingleton<UIViewManager>.Instance.RegisterScreen("BattleKillBriefTipsPanelController");
		GameStoreMode gameStoreMode = PbConfigManager.GetTables().TbGameStoreMode.Get(modeIdByIdMS);
		if (gameStoreMode != null && gameStoreMode.IsShow)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BtnHUDStorePanelController");
			MonoSingleton<UIViewManager>.Instance.RegisterScreen("BattleStoreMainPanelController");
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BDCDPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SwitchBattleRolePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePvpbrawlScoreBoardPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePVPLeftTimePanelController");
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
