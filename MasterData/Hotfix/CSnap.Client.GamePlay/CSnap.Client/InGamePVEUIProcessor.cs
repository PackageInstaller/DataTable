using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using cfg.client;

namespace CSnap.Client;

public class InGamePVEUIProcessor : InGameUIProcessor
{
	public static uint idMS { get; set; }

	public override void StartStateProcess(uint idMS)
	{
		base.StartStateProcess(idMS);
		InitInGameUI();
		ShowAllScreen(idMS);
	}

	public virtual void ShowAllScreen(uint idMS)
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameWindowController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("HUDPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("FirePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePlayerHudPanelController");
		if (MonoSingleton<GameSettingManager>.Instance.s_SubBtnFire == 1)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LeftFirePanelController");
		}
		uint modeIdByIdMS = LevelUtils.GetModeIdByIdMS(idMS);
		if (MonoSingleton<GameSettingManager>.Instance.SubFireBtnVisible((int)modeIdByIdMS))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SubFirePanelController");
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SkillDebutPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("TeamatePanel");
		if (idMS == 0)
		{
			idMS = DSConnectionBlackBoard.GameMapId;
		}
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
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SwitchAutoFirePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("JoyStickPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BtnHUDStorePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BtnHUDChatPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SimpleChatPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SpeakPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("AudioPanelController");
		int modeIdByIdMS2 = (int)LevelUtils.GetModeIdByIdMS(idMS);
		GameStoreMode gameStoreMode = PbConfigManager.GetTables().TbGameStoreMode.Get(modeIdByIdMS2);
		if (gameStoreMode != null && gameStoreMode.IsShow)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BtnHUDStorePanelController");
			MonoSingleton<UIViewManager>.Instance.RegisterScreen("BattleStoreMainPanelController");
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("HurtHPFramePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BeScannedPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleHitCountPanelController", "DamageTextPanelController");
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.CheckGameMode(world, EGameMode.GM_PVE_POI))
		{
			if (LevelUtils.CheckInTowerBoss(world))
			{
				(int, bool) poiTime = GameConfigManager.GetCurSingleGameConfigData(world).GetPoiTime();
				if (!poiTime.Item2 && poiTime.Item1 > 0)
				{
					MonoSingleton<UIViewManager>.Instance.OpenScreen("PoiBossTimePanelController");
				}
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("PoiOpenTimePanelController");
			}
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BossProgressPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemObtainPromptPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BDCDPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SwitchBattleRolePanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("DynamicPosWindowController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("PVPKillFeedbackPanelController");
		InGameUIProcessor.HandleCommon(idMS);
	}

	public override void EndStateProcess()
	{
		Signals.Get<InGameAllPanelCloseSignal>().Dispatch();
		ResetInGameUI();
		MonoSingleton<UIViewManager>.Instance.CloseAllScreenOutGame();
	}
}
