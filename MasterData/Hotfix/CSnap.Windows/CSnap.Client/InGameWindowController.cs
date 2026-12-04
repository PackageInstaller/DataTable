#define LOG_PUBLISH
using System.Collections.Generic;
using System.Text;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class InGameWindowController : AWindowController
{
	private MonoInGameWindowController monoData;

	public bool IsEncode = true;

	private uint _idMode;

	private IMessageSystem messageService;

	private CrossHairShowLogicController _crossHairShowLogicController;

	private StringBuilder tempBuilder = new StringBuilder();

	private bool _bShowSurrenderTips;

	private int _frameCount;

	private PlayerOldBDDataRepComponent m_bdDataComponent;

	protected override void OnOpen()
	{
		bool flag = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3;
		SetActiveSettingOperationBg(flag);
		if (!flag)
		{
			_idMode = LevelUtils.GetModeIdByIdMS(DSConnectionBlackBoard.GameMapId);
			Signals.Get<GameResultSignals>().AddListener(OnGameResultSignal);
			Signals.Get<RoundResultSignals>().AddListener(OnRoundResultSignal);
			Signals.Get<InGameSettingSignal>().AddListener(SetActiveSettingOperationBg);
			Signals.Get<ShowAIBossHudPanelSignal>().AddListener(OnShowAIBossHudPanelSignal);
			Signals.Get<GuideTutorialPlayerQuitGameSignal>().AddListener(TutorialQuitGameSignal);
			Signals.Get<PVPShutDownSignal>().AddListener(OnPVPShutDownSignal);
			Signals.Get<ReconnectBattleSignal>().AddListener(onConnectionSuccess);
			_bShowSurrenderTips = false;
			InitComp();
			AddCompListener();
			AddUpdate();
		}
	}

	private void OpenInGameChildPanel()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameHudPanelController", "InGameWindowController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameHurtPanelController", "InGameWindowController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameDynamicPanelController", "InGameWindowController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameInfoPanelController", "InGameWindowController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameFunctionPanelController", "InGameWindowController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameInputPanelController", "InGameWindowController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameTipsPanelController", "InGameWindowController");
	}

	private void CloseInGameChildPanel()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("InGameHudPanelController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("InGameHurtPanelController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("InGameDynamicPanelController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("InGameInfoPanelController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("InGameFunctionPanelController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("InGameInputPanelController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("InGameTipsPanelController");
	}

	protected override void OnClose()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			RemoveBattleEventListener();
			Signals.Get<GameResultSignals>().RemoveListener(OnGameResultSignal);
			Signals.Get<RoundResultSignals>().RemoveListener(OnRoundResultSignal);
			Signals.Get<InGameSettingSignal>().RemoveListener(SetActiveSettingOperationBg);
			Signals.Get<ShowAIBossHudPanelSignal>().RemoveListener(OnShowAIBossHudPanelSignal);
			Signals.Get<GuideTutorialPlayerQuitGameSignal>().RemoveListener(TutorialQuitGameSignal);
			Signals.Get<PVPShutDownSignal>().RemoveListener(OnPVPShutDownSignal);
			Signals.Get<ReconnectBattleSignal>().RemoveListener(onConnectionSuccess);
			RemoveCompListener();
			_idMode = 0u;
			if (_crossHairShowLogicController != null)
			{
				_crossHairShowLogicController.Clear();
				_crossHairShowLogicController = null;
			}
			CloseInGameChildPanel();
		}
	}

	protected override void OnReset()
	{
		OpenInGameChildPanel();
		AddBattleEventListener();
		InitIfMessageEarly();
		UpdateAimHelperUI();
		BlockInputLogic();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (_crossHairShowLogicController != null)
		{
			_crossHairShowLogicController.OnUpdate();
		}
		if (_frameCount++ >= 5)
		{
			_frameCount = 0;
			UpdateSurrender();
		}
	}

	private void BlockInputLogic()
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_BlockInputEnabled != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BlockInputPanelController");
		}
	}

	private void UpdateAimHelperUI()
	{
		AimHelperDataComponent singletonComponent = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<AimHelperDataComponent>();
		if (singletonComponent.GetAutoAimActiveFinal())
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("AutoAimPanelController");
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("AutoAimPanelController");
		}
		if (singletonComponent.GetSmartAimActiveFinal())
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("SmartAimPanelController");
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SmartAimPanelController");
		}
	}

	private void AddBattleEventListener()
	{
		IMessageSystem messageSystem = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService");
		if (messageSystem != null)
		{
			messageSystem.AddListenerCB<uint, uint>(5001u, ChangeCharacterNotify);
			messageSystem.AddListenerCB<uint>(10001u, GMOpenAim);
			messageSystem.AddListenerCB<FPlayerKillNumInfo>(9014u, OnPlayerKillNumChange);
			messageSystem.AddListenerCB<uint>(4000u, ShowOrCloseOverheatBarPanel);
			messageSystem.AddListenerCB<uint>(4000u, OnWeaponTakeOut_ChangeSmartAimUI);
			messageSystem.AddListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, OnResetRound);
		}
	}

	private void RemoveBattleEventListener()
	{
		IMessageSystem messageSystem = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService");
		if (messageSystem != null)
		{
			messageSystem.RemoveListenerCB<uint, uint>(5001u, ChangeCharacterNotify);
			messageSystem.RemoveListenerCB<uint>(10001u, GMOpenAim);
			messageSystem.RemoveListenerCB<FPlayerKillNumInfo>(9014u, OnPlayerKillNumChange);
			messageSystem.RemoveListenerCB<uint>(4000u, ShowOrCloseOverheatBarPanel);
			messageSystem.RemoveListenerCB<uint>(4000u, OnWeaponTakeOut_ChangeSmartAimUI);
			messageSystem.RemoveListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, OnResetRound);
		}
	}

	private void InitIfMessageEarly()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		CreateCrossHairShowLogic();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity != null)
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
			ShowOrCloseOverheatBarPanel_Impl(currentWeaponEntity);
			OnWeaponChanged_ChangeSmartAimUI(currentWeaponEntity);
		}
	}

	private void GMOpenAim(uint none)
	{
		UpdateAimHelperUI();
	}

	private void ChangeCharacterNotify(uint oldEntityID, uint newEntityID)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		CreateCrossHairShowLogic();
		if (world == null)
		{
			return;
		}
		Entity entity = world.GetEntity(newEntityID);
		if (entity != null)
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
			if (currentWeaponEntity != null)
			{
				ShowOrCloseOverheatBarPanel_Impl(currentWeaponEntity);
				OnWeaponChanged_ChangeSmartAimUI(currentWeaponEntity);
				UpdateAimHelperUI();
			}
		}
	}

	private void ShowOrCloseOverheatBarPanel(uint wpEntityID)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			Log.Error("[AddMessageListeners] world == null");
		}
		else
		{
			world.GetEntity(wpEntityID);
		}
	}

	private void ShowOrCloseOverheatBarPanel_Impl(Entity weaponEntity)
	{
	}

	private void OnWeaponTakeOut_ChangeSmartAimUI(uint wpEntityID)
	{
		Entity entity = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(wpEntityID);
		OnWeaponChanged_ChangeSmartAimUI(entity);
	}

	private void OnWeaponChanged_ChangeSmartAimUI(Entity weaponEntity)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (weaponEntity == null)
		{
			Log.Error("[UI] ChangeSmartAimUI_Impl weaponEntity == null");
			return;
		}
		WeaponTagComponent component = weaponEntity.GetComponent<WeaponTagComponent>();
		if (component == null)
		{
			Log.Error("[UI] ChangeSmartAimUI_Impl WeaponTagComponent == null");
		}
		else
		{
			AimHelperSystemUtil.OnWeaponChanged(world, component.WeaponId);
		}
	}

	private void CreateCrossHairShowLogic()
	{
		if (_crossHairShowLogicController == null)
		{
			_crossHairShowLogicController = new CrossHairShowLogicController();
			_crossHairShowLogicController.Init();
		}
	}

	private void SetActiveSettingOperationBg(bool flag)
	{
		monoData.transNoInGameBg.gameObject.SetActive(flag);
	}

	private void OnShowAIBossHudPanelSignal(FAIHudInfo info)
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoInGameWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnSetting.onClick.AddListener(OnClickBtnSetting);
	}

	protected override void RemoveListeners()
	{
		monoData.btnSetting.onClick.RemoveListener(OnClickBtnSetting);
	}

	private void OnClickBtnSetting()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingWindowController");
	}

	private void OnQuitBattleAndSave()
	{
		if (_idMode == 1002)
		{
			ModelFacade4All.GetModel<ModelPlayer>().CS_SaveSetting(SETTING_TYPE.SETTING_TUTORIAL, "1");
		}
		OnQuitBattle();
	}

	private void OnQuitBattle()
	{
		CommonClientEntryBase.QuitGame();
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
	}

	private void TutorialQuitGameSignal()
	{
		OnQuitBattleAndSave();
	}

	private void OnResetRound(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		if (oldValue == EGameMatchPhase.kMatchPhase12 && newValue == EGameMatchPhase.kMatchPhase2)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.GameResultHideUI, value: false);
		}
	}

	private void OnGameResultSignal(EGameResultPendState eGameResultPendState)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (eGameResultPendState != EGameResultPendState.None)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.GameResultHideUI, value: true);
		}
		if (GameModeUtils.IsPVPMode(world))
		{
			switch (eGameResultPendState)
			{
			case EGameResultPendState.Win:
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultTipsPanelController", new BattleResData
				{
					id = 900
				});
				break;
			case EGameResultPendState.Failed:
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultTipsPanelController", new BattleResData
				{
					id = 1000
				});
				break;
			case EGameResultPendState.Draw:
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultTipsPanelController", new BattleResData
				{
					id = 1100
				});
				break;
			case EGameResultPendState.None:
				break;
			}
		}
		else
		{
			switch (eGameResultPendState)
			{
			case EGameResultPendState.Win:
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultPanelController", new BattleResData
				{
					id = 1200
				});
				break;
			case EGameResultPendState.Failed:
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultPanelController", new BattleResData
				{
					id = 1300
				});
				break;
			case EGameResultPendState.None:
			case EGameResultPendState.Draw:
				break;
			}
		}
	}

	private void OnRoundResultSignal(EGameResultPendState eGameResultPendState)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (eGameResultPendState != EGameResultPendState.None)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.GameResultHideUI, value: true);
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultScorePanelController");
	}

	private void OnPlayerKillNumChange(FPlayerKillNumInfo info)
	{
		if (!FilterShowKillBroadCast() || info.oldValue > info.newValue || info.oldValue < 2)
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity? entity = PawnUtil.LocalPlayerEntity(world);
		uint? num = ((entity == null) ? ((uint?)null) : entity.GetComponent<PlayerPropertyAvartarComponent>()?.GroupId);
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent = world.GetEntity(info.entityId)?.GetComponent<PlayerPropertyAvartarComponent, Game>();
		if (playerPropertyAvartarComponent == null || info.newValue <= info.oldValue)
		{
			return;
		}
		uint num2 = 0u;
		for (uint num3 = info.newValue - info.oldValue; num2 < num3; num2++)
		{
			tempBuilder.Clear();
			if (playerPropertyAvartarComponent.GroupId == num)
			{
				tempBuilder.AppendFormat("<color=#00ffd9>" + playerPropertyAvartarComponent.PlayerName + "</color>");
			}
			else
			{
				tempBuilder.AppendFormat("<color=#ff6f6f>" + playerPropertyAvartarComponent.PlayerName + "</color>");
			}
			string text = tempBuilder.ToString();
			int num4 = Mathf.Min(8, (int)(info.oldValue + num2 + 1));
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowBroadCast(608 + num4, text);
		}
	}

	private bool FilterShowKillBroadCast()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (GameModeUtils.IsTeamMatchMode(LevelUtils.GetGameMode(world)) && LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchPhasePrepare))
		{
			return false;
		}
		return true;
	}

	private void OnPVPShutDownSignal(uint playerEntityId)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity? entity = PawnUtil.LocalPlayerEntity(world);
		uint? num = ((entity == null) ? ((uint?)null) : entity.GetComponent<PlayerPropertyAvartarComponent>()?.GroupId);
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent = world.GetEntity(playerEntityId)?.GetComponent<PlayerPropertyAvartarComponent, Game>();
		if (playerPropertyAvartarComponent != null)
		{
			tempBuilder.Clear();
			if (playerPropertyAvartarComponent.GroupId == num)
			{
				tempBuilder.AppendFormat("<color=#00ffd9>" + playerPropertyAvartarComponent.PlayerName + "</color>");
			}
			else
			{
				tempBuilder.AppendFormat("<color=#ff6f6f>" + playerPropertyAvartarComponent.PlayerName + "</color>");
			}
			BroadcastParamData data = new BroadcastParamData
			{
				tipsConfigId = 610,
				userData = new object[1] { tempBuilder.ToString() },
				uiParam1 = playerEntityId
			};
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowBroadCast(data);
		}
	}

	private void UpdateSurrender()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
		if (curModeConfigData == null || !curModeConfigData.AllowSurrender)
		{
			return;
		}
		GameSurrenderComponent singletonComponent = world.GetSingletonComponent<GameSurrenderComponent>(createNew: false);
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		uint? num = ((entity == null) ? ((uint?)null) : entity.GetComponent<PlayerPropertyAvartarComponent>()?.GroupId) - 1;
		if (singletonComponent == null || !num.HasValue || !(num >= 0) || !(num < singletonComponent.TeamSurrenderStateList.Count))
		{
			return;
		}
		EGameSurrenderState eGameSurrenderState = singletonComponent.TeamSurrenderStateList.get_Item((int)num.Value);
		if (eGameSurrenderState == EGameSurrenderState.SurrenderVoting || eGameSurrenderState == EGameSurrenderState.SurrenderGetRet)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("SurrenderVotePanelController");
		}
		if (_bShowSurrenderTips)
		{
			return;
		}
		VersionList<uint> teamSurrenderRecord = singletonComponent.TeamSurrenderRecord;
		int num2 = 0;
		int i = 0;
		for (int num3 = teamSurrenderRecord.Count / 2; i < num3; i++)
		{
			int num4 = i * 2 + 1;
			if (((num4 < teamSurrenderRecord.Count) ? teamSurrenderRecord.get_Item(num4) : 0) == 1)
			{
				num2++;
			}
		}
		int num5 = teamSurrenderRecord.Count / 2;
		int num6 = 0;
		num6 = ((num5 != 1 && num5 != 2) ? (num5 - 1) : num5);
		if (num6 > 0 && num6 <= num2 && entity != null)
		{
			if (teamSurrenderRecord.IndexOf(entity.ID) != -1)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowBroadCast(1806);
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowBroadCast(1807);
			}
			_bShowSurrenderTips = true;
		}
	}

	private void InitLogicFrame()
	{
		if (monoData.txtSpanframe != null)
		{
			int commandFrameRate = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().CommandFrameRate;
			monoData.txtSpanframe.SetText(commandFrameRate.ToString());
		}
	}

	private void UpdateLogicSpanFrame()
	{
		if (monoData.txtFpsframe != null)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			int fPS = CSnap.Core.MonoSingleton<UIViewManager>.Instance.FPS;
			monoData.txtFpsframe.SetText(fPS.ToString());
		}
	}

	private void UpdateCommandFrame()
	{
		if (monoData.txtFrame != null)
		{
			uint commandFrame = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().CommandFrame;
			monoData.txtFrame.SetText(commandFrame.ToString());
		}
	}

	private void UpdatePhase()
	{
		if (monoData.txtPhase != null)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (LevelUtils.ChecKWorldValid(world))
			{
				MatchPhaseBaseComponent singletonComponent = world.GetSingletonComponent<MatchPhaseBaseComponent>();
				UITextMeshPro txtPhase = monoData.txtPhase;
				EGameMatchPhaseExtend currentMatchPhase = (EGameMatchPhaseExtend)singletonComponent.CurrentMatchPhase;
				txtPhase.SetText(currentMatchPhase.ToString());
			}
		}
	}

	private void onConnectionSuccess(bool isSuccess)
	{
		if (isSuccess)
		{
			RemoveCompListener();
			InitComp();
			AddCompListener();
		}
	}

	private void InitComp()
	{
		Entity entity = PawnUtil.LocalPlayerEntity(CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null)
		{
			m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent>();
		}
	}

	private void AddCompListener()
	{
		if (m_bdDataComponent != null)
		{
			onBossBDListRefresh(m_bdDataComponent.CurBossBdSelectableList);
		}
	}

	private void RemoveCompListener()
	{
	}

	private void onBossBDListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		onBossBDListRefresh(newValue);
	}

	private void onBossBDListRefresh(VersionList<int> newValue)
	{
		if (m_bdDataComponent.CurBossIDMS == LevelUtils.GetSceneAndModeId(CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()) && newValue.Count > 0)
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			list.Clear();
			list.AddRange(newValue);
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BossTimelineTitlePanelController") && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BossBDSelPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BossBDSelPanelController", new UIBossBDSelectViewData(list), null, isImmediate: true);
			}
		}
	}
}
