using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleUITask(string p1) : UITask(p1)
{
	private static BattleUITask m_instance;

	private long m_formationConfirmTime;

	private long m_lastExecuteTime;

	private int m_lastNextTurnEndTime;

	private bool m_isGameSessionReconnecting;

	private int m_autoBattleMessageBoxId;

	private bool m_timeOut2ActorWaitOperation = true;

	private bool m_guildAttackTimingFlag;

	private bool m_timingFlag;

	private bool m_timeOutFireEventFlag;

	private float m_oneSecond = 1f;

	private float m_battleActionTime;

	private bool m_isShowGridBorderLine;

	private int m_giftStoreItemInfo = 3;

	private int m_mouthCardId = 3;

	private int m_turnFinashMessageBoxId = -1;

	private List<BattleActorInfo> m_hostTeamCanMoveActors;

	private BattleUIController m_mainCtrl;

	private CombatBloodUIController m_combatBloodUIController;

	private WithdrawUIController m_withdrawUIController;

	private BattleCombatUIController m_battleCombatUIController;

	private BattleDanmakuUIController m_battleDanmuUIController;

	private bool m_registered;

	private bool m_isShow;

	private bool m_isClickedWithdrawButtonWait4Execute;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[4]
	{
		new LayerDesc
		{
			m_layerName = "MainBattleUI",
			m_layerResPath = ConstDefine.m_battleUIResPath,
			m_isUILayer = true,
			m_index = 0
		},
		new LayerDesc
		{
			m_layerName = "BattleDanmuUI",
			m_layerResPath = ConstDefine.m_battleDanmuUIResPath,
			m_isUILayer = true,
			m_index = 1
		},
		new LayerDesc
		{
			m_layerName = "CombatOpenAnimationUI",
			m_layerResPath = ConstDefine.m_combatBloodUIResPath,
			m_isUILayer = true,
			m_index = 1
		},
		new LayerDesc
		{
			m_layerName = "CombatCloseAnimationUI",
			m_layerResPath = ConstDefine.m_combatUIResPath,
			m_isUILayer = true,
			m_index = 2
		}
	};

	private LayerDesc[] m_dynamicLayerDescArray;

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MainBattleUI",
			m_ctrlName = "BattleUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CombatOpenAnimationUI",
			m_ctrlName = "CombatBloodUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CombatBloodUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CombatCloseAnimationUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleCombatUIController"),
			m_ctrlName = "BattleCombatUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MainBattleUI",
			m_attachPath = "./MainRoot/Margin/WithdrawRoot",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WithdrawUIController"),
			m_ctrlName = "WithdrawUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BattleDanmuUI",
			m_ctrlName = "BattleDanmakuUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleDanmakuUIController")
		}
	};

	private UIControllerDesc[] m_dynamicUiCtrlDescArray;

	private BattleSixXuanXuUICtrl m_battleSixXuanXuUICtrl;

	private int m_currentShowCardInstanceId;

	private bool m_currentShowRefinerSkillUI;

	private bool m_currentShowCardHistoryUI;

	public bool IsHaveForceActionActor
	{
		get
		{
			bool result = false;
			if (m_hostTeamCanMoveActors != null)
			{
				foreach (BattleActorInfo hostTeamCanMoveActor in m_hostTeamCanMoveActors)
				{
					if (hostTeamCanMoveActor.BattleActor._0024IkC())
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}
	}

	public BattleActorInfo ForceActionActor
	{
		get
		{
			BattleActorInfo result = null;
			if (m_hostTeamCanMoveActors != null)
			{
				foreach (BattleActorInfo hostTeamCanMoveActor in m_hostTeamCanMoveActors)
				{
					if (hostTeamCanMoveActor.BattleActor._0024IkC())
					{
						result = hostTeamCanMoveActor;
						break;
					}
				}
			}
			return result;
		}
	}

	private BattleBase BattleBase => Singleton<BattleManager>.Instance.mainBattle;

	private bool IsWithdrawing
	{
		get
		{
			if (Singleton<BattleWithdrawManager>.HasInstance)
			{
				return Singleton<BattleWithdrawManager>.Instance.isWithdrawing;
			}
			return false;
		}
	}

	private bool IsValid
	{
		get
		{
			if (m_mainCtrl == null)
			{
				return false;
			}
			return m_mainCtrl.BattleUIActiveState;
		}
	}

	protected override LayerDesc[] LayerDescArray
	{
		get
		{
			if (BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu)
			{
				if (m_dynamicLayerDescArray == null)
				{
					LayerDesc[] second = new LayerDesc[1]
					{
						new LayerDesc
						{
							m_layerName = "SixXuanXuUI",
							m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/LiuDaoXuanXuUIPrefab.prefab",
							m_isUILayer = true,
							m_index = 3
						}
					};
					m_dynamicLayerDescArray = m_layerDescArray.Concat(second).ToArray();
				}
				return m_dynamicLayerDescArray;
			}
			return m_layerDescArray;
		}
	}

	protected override UIControllerDesc[] UICtrlDescArray
	{
		get
		{
			if (BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu)
			{
				if (m_dynamicUiCtrlDescArray == null)
				{
					UIControllerDesc[] second = new UIControllerDesc[1]
					{
						new UIControllerDesc
						{
							m_attachLayerName = "SixXuanXuUI",
							m_attachPath = "./",
							m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleSixXuanXuUICtrl"),
							m_ctrlName = "BattleSixXuanXuUICtrl"
						}
					};
					m_dynamicUiCtrlDescArray = m_uiCtrlDescArray.Concat(second).ToArray();
				}
				return m_dynamicUiCtrlDescArray;
			}
			return m_uiCtrlDescArray;
		}
	}

	public float BattleActionTime => m_battleActionTime;

	public event Action EventOnMoveEnd;

	public static BattleUITask GetUITask()
	{
		if (m_instance == null)
		{
			Debug.LogError("[Battle Error] BattleUITask.Instance == null");
		}
		return m_instance;
	}

	public static void StartUITask(Action<bool> p1)
	{
		UIIntentCustom p2 = new UIIntentCustom(typeof(BattleUITask).Name);
		m_instance = UIManager.Instance.StartUITask(p2, p2: false, p3: false, null, p1) as BattleUITask;
	}

	public static void StopUITask()
	{
		m_instance = null;
		UIManager.Instance.StopUITask(typeof(BattleUITask).Name);
	}

	public static bool IsShowBattleCombatUI()
	{
		if (m_instance != null && m_instance.m_battleCombatUIController != null && m_instance.m_battleCombatUIController.m_isOpened)
		{
			return true;
		}
		return false;
	}

	protected override void OnPause()
	{
		m_instance = null;
		m_timeOutFireEventFlag = false;
		base.OnPause();
	}

	protected override void OnStop()
	{
		ClearSixXuanXuUI();
		Singleton<BattleModeHandler>.DestroyInstance();
		m_instance = null;
		m_timeOutFireEventFlag = false;
		base.OnStop();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		SceneLayerBase[] layerArray = m_layerArray;
		foreach (SceneLayerBase sceneLayerBase in layerArray)
		{
			if (sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(sceneLayerBase);
			}
			UIUtility.SetLayerProperty(sceneLayerBase, 100);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattleUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_turnFinishButton", TurnFinishButtonOnClick);
				m_mainCtrl.SetButtonClickListener("m_dangerRangeButton", DangerRangeButtonOnClick);
				m_mainCtrl.SetButtonClickListener("m_chatButton", ChatButtonOnClick);
				m_mainCtrl.SetButtonClickListener("m_autoCombatButton", AutoCombatButtonOnClick);
				m_mainCtrl.SetButtonClickListener("m_animationControlButton", AnimationSwitchButtonOnClick);
				m_mainCtrl.SetButtonClickListener("m_speedButton", AnimationSpeedButtonOnClick);
				m_mainCtrl.SetButtonClickListener("m_smartFocusButton", SmartFocusButtonOnClick);
				m_mainCtrl.SetButtonClickListener("m_menuButton", MenuButtonOnClick);
				m_mainCtrl.SetButtonClickListener("m_placementButton", PlacementButtonClick);
				m_mainCtrl.SetButtonClickListener("m_sendDanmuButton", OnDanmuSendButtonClick);
				m_mainCtrl.SetButtonClickListener("m_skipBattleButton", OnSkipBattleButtonClick);
				m_mainCtrl.SetButtonClickListener("m_withdrawButton", OnWithdrawButtonClick);
				m_mainCtrl.SetButtonClickListener("m_danmuButton", OnDanmuButtonClick);
				m_mainCtrl.SetButtonClickListener("m_continueBattleButton", OnContinueBattleButtonClick);
				m_mainCtrl.SetButtonClickListener("m_gridBorderButton", OnGridBorderButtonClick);
				m_mainCtrl.SetButtonClickListener("m_beastButton", OnBeastBtnClick);
				m_mainCtrl.SetButtonClickListener("m_strategyButton", OnStrategyBtnClick);
				m_mainCtrl.SetButtonClickListener("m_xunZiButton", OnXunZiBtnClick);
				m_mainCtrl.SetButtonClickListener("m_couponButton", OnCouponClick);
				m_mainCtrl.SetButtonClickListener("m_relicMissionBtn", OnRelicMissionClick);
				m_mainCtrl.SetButtonClickListener("m_resetBattleBtn", OnResetBattleClick);
				m_mainCtrl.SetButtonLongPressStartListener("m_beastButton", OnBeastBtnLongPressBegin);
				m_mainCtrl.EventOnBeastPreviewUIBgBtnClick += OnBeastInfoUIBgBtnClick;
			}
			m_combatBloodUIController = m_uiCtrlArray[1] as CombatBloodUIController;
			m_battleCombatUIController = m_uiCtrlArray[2] as BattleCombatUIController;
			m_withdrawUIController = m_uiCtrlArray[3] as WithdrawUIController;
			if (m_withdrawUIController != null)
			{
				m_withdrawUIController.SetButtonClickListener("m_preTurnButton", OnPreTurnButtonClicked);
				m_withdrawUIController.SetButtonClickListener("m_nextTurnButton", OnNextTurnButtonClicked);
				m_withdrawUIController.SetButtonClickListener("m_preStepButton", OnPreStepButtonClicked);
				m_withdrawUIController.SetButtonClickListener("m_nextStepButton", OnNextStepButtonClicked);
				m_withdrawUIController.SetButtonClickListener("m_cancelButton", OnCancelButtonClicked);
				m_withdrawUIController.SetButtonClickListener("m_confirmButton", OnConfirmButtonClicked);
				m_withdrawUIController.SetButtonClickListener("m_chooseTurnButton", OnWithDrawChooseTurnBtnClick);
				m_withdrawUIController.m_withdrawSnapShotUI.SetButtonClickListener("m_backButton", OnWithDrawSnapShotBackBtn);
				m_withdrawUIController.m_withdrawSnapShotUI.SetButtonClickListener("m_confirmButton", OnWithDrawSnapShotConfirmBtn);
			}
			m_battleDanmuUIController = m_uiCtrlArray[4] as BattleDanmakuUIController;
			InitSixXuanXuUI();
		}
	}

	protected override void UpdateView()
	{
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024lVd(ChatChannelType.Guild));
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		EventOnBattleWinConditionChange();
		UpdateLingHangSkillInfo();
	}

	protected override void RegisterPlayerContextEvents()
	{
		if (!m_registered)
		{
			m_registered = true;
			Singleton<EventManager>.Instance._0024wob(EventID.BattleMessage_MainBattleStart, EventOnBattleStart);
			Singleton<EventManager>.Instance._0024wob(EventID.BattleMessage_BattleTurnStarting, EventOnBattleTurnStarting);
			Singleton<EventManager>.Instance._0024Wob<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnd);
			Singleton<EventManager>.Instance._0024xob<int, SkillTypeEnum>(EventID.SkillFunctionUISkillButtonClick, OnSkillButtonClick);
			Singleton<EventManager>.Instance._0024xob<BattleActorInfo, ISkill>(EventID.FaBaoSkillFunctionUISkillButtonClick, OnFaBaoSkillButtonClick);
			Singleton<EventManager>.Instance._0024wob(EventID.FaBaoSkillFunctionUIExpandButtonClick, OnFaBaoSkillFunctionExpandButtonClick);
			Singleton<EventManager>.Instance._0024wob(EventID.SkillFunctionUIReturnButtonClick, OnSkillReturnButtonClick);
			Singleton<EventManager>.Instance._0024wob(EventID.SkillFunctionUISkipButtonClick, OnStandbyButtonClick);
			Singleton<EventManager>.Instance._0024wob(EventID.SkillFunctionUISkillPreCancelButtonClick, OnPreCancelButtonClick);
			Singleton<EventManager>.Instance._0024wob(EventID.SkillFunctionUISkillCancleButtonClick, OnCancelButtonClick);
			Singleton<EventManager>.Instance._0024wob(EventID.SkillFunctionUISkillConfirmButtonClick, OnConfirmButtonClick);
			Singleton<EventManager>.Instance._0024Wob<Vector2>(EventID.SceneCameraFingerOnClick, OnFingerClick);
			Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnMoveSectionBegin, EventOnMoveSectionBegin);
			Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
			Singleton<EventManager>.Instance._0024Wob<bool>(EventID.CombatFlow_OnCombatBegin, EventOnCombatBegin);
			Singleton<EventManager>.Instance._0024xob<List<int>, bool>(EventID.CombatFlow_OnCombatEnd, EventOnCombatEnd);
			Singleton<EventManager>.Instance._0024xob<int, Grid2D>(EventID.CombatFlow_OnCastSkillBegin, EventOnCastSkillBegin);
			Singleton<EventManager>.Instance._0024wob(EventID.CombatFlow_OnCastSkillEnd, EventOnCastSkillEnd);
			Singleton<EventManager>.Instance._0024wob(EventID.CombatFlow_OnCombatEndByTargetDead, OnCombatEndByTargetDead);
			Singleton<EventManager>.Instance._0024wob(EventID.CombatFlow_OnActionEnd, EventOnActorActionEnd);
			Singleton<EventManager>.Instance._0024Wob<int>(EventID.BattleEvent_ExtraAction, EventOnActorExtraAction);
			Singleton<EventManager>.Instance._0024xob<bool, bool>(EventID.Battle_SetAutoState, EventOnSetAutoState);
			Singleton<EventManager>.Instance._0024Wob<CombatActorWrap>(EventID.CombatFlow_OnShowCombatUIPanel, EventOnShowCombatUIPane);
			Singleton<EventManager>.Instance._0024Xob<BattleActorInfo, BattleActorInfo, int>(EventID.CombatFlow_OnShowActorBattleInfo, EventOnShowActorBattleInfo);
			Singleton<EventManager>.Instance._0024yob<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
			Singleton<EventManager>.Instance._0024Xob<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
			Singleton<EventManager>.Instance._0024Wob<ControllerId>(EventID.BattleActorOperatingTimeOut, BattleActorOperatingTimeOut);
			Singleton<EventManager>.Instance._0024Wob<int>(EventID.BattleActorSelect, EventOnBattleActorSelect);
			Singleton<EventManager>.Instance._0024wob(EventID.BattleWinConditionChange, EventOnBattleWinConditionChange);
			Singleton<EventManager>.Instance._0024Wob<int>(EventID.RemoveSceneActorBlood, EventOnRemoveSceneActorBlood);
			Singleton<EventManager>.Instance._0024Wob<ControllerId>(EventID.BattleMessage_OnStartTeamQuitVote, EventOnStartTeamQuitVote);
			Singleton<EventManager>.Instance._0024wob(EventID.BattleManager_OnReplayingEnd, EventOnReplayingEnd);
			Singleton<EventManager>.Instance._0024wob(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
			Singleton<EventManager>.Instance._0024wob(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
			Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnActorExtraActive, EventOnActorExtraActive);
			Singleton<EventManager>.Instance._0024Wob<BattleModeType>(EventID.Battle_BattleModeTypeChange, EventOnBattleModeTypeChange);
			Singleton<EventManager>.Instance._0024wob(EventID.WithDrawTurnEnd, EventOnWithDrawEnd);
			if (m_playerContext != null)
			{
				m_playerContext.EventOnReceiveChatMsg += RedPointOfChatMessage;
				m_playerContext.EventOnGiftStoreItemBuyAck += EventOnGiftStoreItemBuyAck;
				m_playerContext.EventOnVoucherRechargeAck += EventOnVoucherRechargeAck;
				m_playerContext.EventOnGiftStoreBuyItemNtf += EventOnGiftStoreBuyItemNtf;
				m_playerContext.EventOnBattleCommandNtf += EventOnBattleCommandNtf;
				m_playerContext.EventOnGameSessionSyncAck += EventOnGameSessionSyncAck;
			}
			UpdateForReconnect();
			RegisterSouShenEvents();
		}
	}

	private void UpdateForReconnect()
	{
		if (BattleLocalManager.Instance.IsReplaying)
		{
			m_isGameSessionReconnecting = true;
		}
		BattleReplay4Online replay = m_playerContext.m_replay;
		if (replay != null)
		{
			UpdateBattleCommandTime(replay._0024Kob());
		}
	}

	protected override void UnregisterPlayerContextEvents()
	{
		if (m_registered)
		{
			m_registered = false;
			Singleton<EventManager>.Instance._0024Yob(EventID.BattleMessage_MainBattleStart, EventOnBattleStart);
			Singleton<EventManager>.Instance._0024Yob(EventID.BattleMessage_BattleTurnStarting, EventOnBattleTurnStarting);
			Singleton<EventManager>.Instance._0024zob<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnd);
			Singleton<EventManager>.Instance._0024Zob<int, SkillTypeEnum>(EventID.SkillFunctionUISkillButtonClick, OnSkillButtonClick);
			Singleton<EventManager>.Instance._0024Zob<BattleActorInfo, ISkill>(EventID.FaBaoSkillFunctionUISkillButtonClick, OnFaBaoSkillButtonClick);
			Singleton<EventManager>.Instance._0024Yob(EventID.FaBaoSkillFunctionUIExpandButtonClick, OnFaBaoSkillFunctionExpandButtonClick);
			Singleton<EventManager>.Instance._0024Yob(EventID.SkillFunctionUIReturnButtonClick, OnSkillReturnButtonClick);
			Singleton<EventManager>.Instance._0024Yob(EventID.SkillFunctionUISkipButtonClick, OnStandbyButtonClick);
			Singleton<EventManager>.Instance._0024Yob(EventID.SkillFunctionUISkillPreCancelButtonClick, OnPreCancelButtonClick);
			Singleton<EventManager>.Instance._0024Yob(EventID.SkillFunctionUISkillCancleButtonClick, OnCancelButtonClick);
			Singleton<EventManager>.Instance._0024Yob(EventID.SkillFunctionUISkillConfirmButtonClick, OnConfirmButtonClick);
			Singleton<EventManager>.Instance._0024zob<Vector2>(EventID.SceneCameraFingerOnClick, OnFingerClick);
			Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnMoveSectionBegin, EventOnMoveSectionBegin);
			Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
			Singleton<EventManager>.Instance._0024zob<bool>(EventID.CombatFlow_OnCombatBegin, EventOnCombatBegin);
			Singleton<EventManager>.Instance._0024Zob<List<int>, bool>(EventID.CombatFlow_OnCombatEnd, EventOnCombatEnd);
			Singleton<EventManager>.Instance._0024Zob<int, Grid2D>(EventID.CombatFlow_OnCastSkillBegin, EventOnCastSkillBegin);
			Singleton<EventManager>.Instance._0024Yob(EventID.CombatFlow_OnCastSkillEnd, EventOnCastSkillEnd);
			Singleton<EventManager>.Instance._0024Yob(EventID.CombatFlow_OnCombatEndByTargetDead, OnCombatEndByTargetDead);
			Singleton<EventManager>.Instance._0024Yob(EventID.CombatFlow_OnActionEnd, EventOnActorActionEnd);
			Singleton<EventManager>.Instance._0024zob<int>(EventID.BattleEvent_ExtraAction, EventOnActorExtraAction);
			Singleton<EventManager>.Instance._0024Zob<bool, bool>(EventID.Battle_SetAutoState, EventOnSetAutoState);
			Singleton<EventManager>.Instance._0024zob<CombatActorWrap>(EventID.CombatFlow_OnShowCombatUIPanel, EventOnShowCombatUIPane);
			Singleton<EventManager>.Instance._0024aOb<BattleActorInfo, BattleActorInfo, int>(EventID.CombatFlow_OnShowActorBattleInfo, EventOnShowActorBattleInfo);
			Singleton<EventManager>.Instance._0024AOb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
			Singleton<EventManager>.Instance._0024aOb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
			Singleton<EventManager>.Instance._0024zob<ControllerId>(EventID.BattleActorOperatingTimeOut, BattleActorOperatingTimeOut);
			Singleton<EventManager>.Instance._0024zob<int>(EventID.BattleActorSelect, EventOnBattleActorSelect);
			Singleton<EventManager>.Instance._0024Yob(EventID.BattleWinConditionChange, EventOnBattleWinConditionChange);
			Singleton<EventManager>.Instance._0024zob<int>(EventID.RemoveSceneActorBlood, EventOnRemoveSceneActorBlood);
			Singleton<EventManager>.Instance._0024zob<ControllerId>(EventID.BattleMessage_OnStartTeamQuitVote, EventOnStartTeamQuitVote);
			Singleton<EventManager>.Instance._0024Yob(EventID.BattleManager_OnReplayingEnd, EventOnReplayingEnd);
			Singleton<EventManager>.Instance._0024Yob(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
			Singleton<EventManager>.Instance._0024Yob(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
			Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnActorExtraActive, EventOnActorExtraActive);
			Singleton<EventManager>.Instance._0024zob<BattleModeType>(EventID.Battle_BattleModeTypeChange, EventOnBattleModeTypeChange);
			Singleton<EventManager>.Instance._0024Yob(EventID.WithDrawTurnEnd, EventOnWithDrawEnd);
			if (m_playerContext != null)
			{
				m_playerContext.EventOnReceiveChatMsg -= RedPointOfChatMessage;
				m_playerContext.EventOnGiftStoreItemBuyAck -= EventOnGiftStoreItemBuyAck;
				m_playerContext.EventOnVoucherRechargeAck -= EventOnVoucherRechargeAck;
				m_playerContext.EventOnGiftStoreBuyItemNtf -= EventOnGiftStoreBuyItemNtf;
				m_playerContext.EventOnBattleCommandNtf -= EventOnBattleCommandNtf;
				m_playerContext.EventOnGameSessionSyncAck -= EventOnGameSessionSyncAck;
			}
			UnRegisterSouShenEvents();
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null && m_isShow != m_mainCtrl.BattleUIActiveState)
		{
			m_mainCtrl.ShowOrHideBattleUI(m_isShow);
		}
		if (m_timingFlag)
		{
			TickPlayerTimeText(Time.unscaledDeltaTime);
		}
		if (m_guildAttackTimingFlag)
		{
			TickGuildAttackTimeText(Time.unscaledDeltaTime);
		}
	}

	public bool IsShowFaBaoUI()
	{
		if (!m_mainCtrl.m_faBaoSkillFunctionUIController)
		{
			return false;
		}
		return m_mainCtrl.m_faBaoSkillFunctionUIController.m_isShow;
	}

	public void ShowOrHideFaBaoUI(bool p1)
	{
		if ((bool)m_mainCtrl.m_faBaoSkillFunctionUIController)
		{
			m_mainCtrl.m_faBaoSkillFunctionUIController.ShowOrCloseUI(p1, p2: true);
		}
	}

	public BattleUILayoutEnum CurrentLayoutState()
	{
		return m_mainCtrl.CurrentLayoutState;
	}

	public void ForceRefreshActorSkillStateAfterMove()
	{
		m_mainCtrl.RefreshCommonButtonState();
	}

	private bool HideCombatInfo(int p1)
	{
		if (BattleStaticVar.CombatAniMode == 1 && p1 > 0)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
			if (configDataSkillInfo != null && configDataSkillInfo.IsFadeCamera == 2)
			{
				return BattleStaticVar.CombatSpeAniMode != 1;
			}
		}
		return BattleStaticVar.CombatAniMode != 1;
	}

	public void ShowPreBattleActorInfo(BattleActorInfo p1, BattleActorInfo p2, Action p3, Action p4, int p5, bool p6 = true)
	{
		BattleActorInfo p7 = p1._0024DUb(p2);
		ActorSkillBase p8 = p1._0024xub(p5);
		BattleActorInfo p9 = p2._0024eUb(p1, p8);
		bool hideCombatInfo = HideCombatInfo(p5);
		m_battleCombatUIController.UpdateAndShowInfo(p1, p7, p2, p9, p5, () =>
		{
			if (hideCombatInfo)
			{
				m_battleCombatUIController.HideCombatInfo();
			}
			if (p3 != null)
			{
				p3();
			}
		}, () =>
		{
			m_mainCtrl.ShowActorInfoUI(Singleton<BattleModeHandler>.Instance.ActionActor);
			m_battleCombatUIController.HideCombatInfo();
			if (p4 != null)
			{
				p4();
			}
		}, p6);
		m_mainCtrl.ShowOrHideBossDamageNum(p1: false);
	}

	public void ClosePreBattleActorInfo(Action p1 = null)
	{
		m_battleCombatUIController.HideCombatInfo(p1);
	}

	public void StartWithdraw(bool p1)
	{
		m_mainCtrl.ShowOrHideContinueBattleButton(BattleHelper._0024tvb());
		BattleUIController mainCtrl = m_mainCtrl;
		bool p2 = (Singleton<BattleManager>.Instance.IsActiveContinuousBattle = false);
		mainCtrl.UpdateContinueBattleState(p2);
		Singleton<BattleModeHandler>.Instance.SetUIState2Withdraw(null);
		if (m_withdrawUIController != null)
		{
			m_withdrawUIController.StartWithdraw(p1);
		}
	}

	public void ResetOnBattleEnd()
	{
		m_mainCtrl.ClearEnclosureSkill();
		if (m_mainCtrl.IsAutoFight)
		{
			m_mainCtrl.OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, p2: false, p3: true);
		}
		m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(p1: false, p2: true);
		Singleton<BattleModeHandler>.Instance.Reset();
		EmotionUITask.StopEmotionUITask();
		SetCommonButtonState(BattleUILayoutEnum.None);
	}

	public void SetCommonButtonState(BattleUILayoutEnum p1, BattleActorInfo p2 = null)
	{
		m_mainCtrl.SetCommonButtonState(p1, p2);
	}

	public void ShowFacilityInfo(Grid2D p1)
	{
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024SWA(p1);
		if (battleGrid == null)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorFacilitie battleActorFacilitie = battleGrid._0024oH();
		if (battleActorFacilitie != null)
		{
			BattleSceneFacilitie sceneActor = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneFacilitie>(battleActorFacilitie._0024wgC());
			if (sceneActor != null && sceneActor.IsVisible)
			{
				list.Add(battleActorFacilitie);
			}
		}
		BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
		if (battleActorGroundBuf != null)
		{
			BattleSceneGBuf sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneGBuf>(battleActorGroundBuf._0024wgC());
			if (sceneActor2 != null && sceneActor2.IsVisible)
			{
				list.Add(battleActorGroundBuf);
			}
		}
		m_mainCtrl.ShowFacilitieInfo(list);
	}

	public void ShowCombatUIPanel(BattleActorInfo p1, BattleActorInfo p2, BattleActorInfo p3, int p4, Action p5)
	{
		m_battleCombatUIController.UpdateAndShowCombatInfo(p1, p2, p3, null, p4, p5);
	}

	public void ShowActorBattleInfo(BattleActorInfo p1, BattleActorInfo p2, int p3)
	{
		m_combatBloodUIController.ShowActorBattleInfo(p1, p2, p3);
	}

	public void ShowOrHideBattleUIPrefab(bool p1)
	{
		if (!p1)
		{
			BattleMenuUITask.StopUITask();
			PlayerSettingUITask.StopUITask();
			PlayerPushSettingUITask.StopUITask();
			ChatUITask.StopUITask();
			AchievementUITask.StopUITask();
			CrosswordAchievementUITask.StopUITask();
		}
		ShowOrHideBattleUI(p1);
	}

	public bool IsShow()
	{
		return m_isShow;
	}

	public void ShowOrHideBattleUI(bool p1, bool p2 = false)
	{
		m_isShow = p1;
		if (p2 && m_mainCtrl != null && m_isShow != m_mainCtrl.BattleUIActiveState)
		{
			m_mainCtrl.ShowOrHideBattleUI(m_isShow);
		}
	}

	public void SwitchToShowOrHideActorDetailInfo()
	{
		m_mainCtrl.SwitchToShowOrHideActorDetailInfo();
	}

	public void ShowOrHideFaBaoSkillFunctionUI(bool p1)
	{
		m_mainCtrl.ShowOrHideFaBaoSkillFunctionUI(p1);
	}

	public void ExpandOrShrinkFaBaoSkillFunctionUI(bool p1)
	{
		m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(p1, p2: false, p3: false);
	}

	public void UpdateMoraleInfo(int p1, int p2)
	{
		m_mainCtrl.UpdateMoraleInfo(p1, p2);
	}

	public void ChangeMoraleBar(int p1)
	{
		m_mainCtrl.ChangeMoraleBar(p1);
	}

	public void ShowRelicMissionUI(int p1, Action p2)
	{
		m_mainCtrl.ShowRelicMissionUI(p1, p2, p3: true);
		float p3 = 3f;
		if (m_mainCtrl.IsAutoFight)
		{
			p3 = 0.5f;
		}
		PostDelayTimeExecuteAction(() =>
		{
			m_mainCtrl.ShowRelicMissionUI(0, null, p3: false);
		}, p3);
	}

	public void PlayCtriditionalStyleAni(ActionProcessGetKillExp p1, Action p2)
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.PlayCtriditionalExpAni(p1, p2);
		}
	}

	private void TurnFinishButtonOnClick(UIControllerBase p1)
	{
		if (Singleton<BattleManager>.Instance.isBusy || !IsValid || BattleBase == null)
		{
			return;
		}
		if (BattleCardGameHelper.IsCardGame())
		{
			OnSouShenTurnFinish();
			return;
		}
		string p2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnEnd);
		m_turnFinashMessageBoxId = MessageBox.Show(p2, () =>
		{
			Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
			BattleStaticVar.isPlayerTurnEnd = true;
			BattleActorInfo actionActor = Singleton<BattleModeHandler>.Instance.ActionActor;
			if (actionActor != null && ControllerUtility.HasControllerPermission(actionActor) && actionActor.BattleActor._0024dGC() && actionActor._0024gub(SceneActorType.Character))
			{
				ActorActionEnd(Singleton<BattleModeHandler>.Instance.ActionActor);
			}
			else if (IsHaveForceActionActor)
			{
				ActorActionEnd(ForceActionActor);
			}
			else if (m_hostTeamCanMoveActors.Count > 0)
			{
				ActorActionEnd(m_hostTeamCanMoveActors.get_Item(0));
			}
			SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		}, null);
	}

	private void ChatButtonOnClick(UIControllerBase p1)
	{
		if ((BattleHelper._0024vvb(p1: false) || BattleHelper._0024Uvb()) && !Singleton<BattleManager>.Instance.isReportReplay)
		{
			EmotionUITask.StartEmotionUITaskInBattle(new Vector2(114f, 298f));
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby && !Singleton<BattleManager>.Instance.isReportReplay)
		{
			ChatNetHandlerWrapPVPLobby p2 = new ChatNetHandlerWrapPVPLobby(p1: true);
			ChatUITask.StartTask(ChatChannelType.Team, p2);
		}
		else if (BattleStaticVar.isTeamUpMode)
		{
			ChatUITask.StartTask(ChatChannelType.Team);
		}
		else
		{
			ChatUITask.StartTask();
		}
	}

	private void DangerRangeButtonOnClick(UIControllerBase p1)
	{
		Singleton<BattleModeHandler>.Instance.SwitchShowDangerRange();
	}

	private void AutoCombatButtonOnClick(UIControllerBase p1)
	{
		BattleAutoPlayType autoBattleType = BattleStaticVar.mainBattle._0024ied().AutoBattleType;
		if (m_mainCtrl.IsAutoFight)
		{
			SetAutoCombat(p1: false);
			return;
		}
		switch (autoBattleType)
		{
		case BattleAutoPlayType.BattleAutoPlayType_Normal:
			SetAutoCombat(p1: true);
			break;
		case BattleAutoPlayType.BattleAutoPlayType_TipsTrasureBox:
			if (BattleStaticVar.hasShowNotRecomendAutoBattleTips || !BattleStaticVar.mainBattle._0024cyA().Any())
			{
				SetAutoCombat(p1: true);
			}
			else
			{
				AutoBattleNotRecommendMsgBoxUITask.StartUITask(m_currIntent, autoBattleType);
			}
			break;
		default:
			if (BattleStaticVar.hasShowNotRecomendAutoBattleTips)
			{
				SetAutoCombat(p1: true);
			}
			else
			{
				AutoBattleNotRecommendMsgBoxUITask.StartUITask(m_currIntent, autoBattleType);
			}
			break;
		case BattleAutoPlayType.BattleAutoPlayType_Disable:
			break;
		}
	}

	private void SetAutoCombat(bool p1, bool p2 = false)
	{
		if (p2 && m_mainCtrl.IsAutoFight == p1)
		{
			return;
		}
		if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_FightAuto, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FightAuto);
		}
		else
		{
			if (Singleton<BattleManager>.Instance.GameSessionEnded)
			{
				return;
			}
			bool isAutoFight = m_mainCtrl.IsAutoFight;
			if (isAutoFight && Singleton<BattleManager>.Instance.mainBattle._0024kDd())
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaAutoBattleCannotCancel);
			}
			else if (BattleHelper._0024uvb() && !isAutoFight)
			{
				m_autoBattleMessageBoxId = MessageBox.Show(StringTableId.StringTableId_AutoBattleSecondConfirmTips, () =>
				{
					OnSetAutoCombat(p1);
				}, null);
			}
			else
			{
				OnSetAutoCombat(p1);
			}
		}
	}

	private void OnSetAutoCombat(bool p1)
	{
		Singleton<BattleModeHandler>.Instance.SetUIState2Default();
		m_mainCtrl.OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, p1);
		if (p1 && BattleHelper._0024tvb())
		{
			m_mainCtrl.ShowOrHideContinueBattleButton(p1: true);
			return;
		}
		Singleton<BattleManager>.Instance.IsActiveContinuousBattle = false;
		m_mainCtrl.ShowOrHideContinueBattleButton(p1: false);
		m_mainCtrl.UpdateContinueBattleState(p1: false);
	}

	private void AnimationSwitchButtonOnClick(UIControllerBase p1)
	{
		if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_SkipAnimation, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SkipAnimation);
			return;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_OldRegionTeam)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BattleType_OldRegionTeam);
			return;
		}
		int num = BattleStaticVar.CombatAniMode++;
		int combatAniMode = BattleStaticVar.CombatAniMode;
		int num2 = (num + 1) % 3;
		if (combatAniMode == num)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CombatAniModeCannotChange);
		}
		else if (num2 != combatAniMode)
		{
			TipWindowUITask.ShowTipWindow(num2 switch
			{
				1 => StringTableId.StringTableId_CombatAniModeLimitTip2, 
				0 => StringTableId.StringTableId_CombatAniModeLimitTip1, 
				_ => StringTableId.StringTableId_CombatAniModeLimitTip3, 
			});
		}
		m_mainCtrl.SetAnimationSwitchButtonState((CombatAniMode)BattleStaticVar.CombatAniMode);
	}

	private void AnimationSpeedButtonOnClick(UIControllerBase p1)
	{
		if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_TwoTimesSpeed, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_TwoTimesSpeed);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_OldRegionTeam)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BattleType_OldRegionTeam);
		}
		else
		{
			m_mainCtrl.UpdateBattleSpeed(p1: true);
		}
	}

	private void SmartFocusButtonOnClick(UIControllerBase p1)
	{
		Singleton<BattleModeHandler>.Instance.SmartFocusButtonClick(m_hostTeamCanMoveActors);
	}

	private void MenuButtonOnClick(UIControllerBase p1)
	{
		BattleMenuUITask.Show();
	}

	private void PlacementButtonClick(UIControllerBase p1)
	{
		BattlePlacementUITask.StartTask();
	}

	private void OnDanmuButtonClick(UIControllerBase p1)
	{
		if (!BattleHelper._0024Qvb())
		{
			m_mainCtrl.UpdateDanmuUIState(p1: false, p2: false);
			return;
		}
		bool flag = BattleHelper._0024rvb();
		flag = !flag;
		BattleHelper._0024Rvb(flag);
		m_mainCtrl.UpdateDanmuUIState(p1: true, flag);
		if (flag)
		{
			m_battleDanmuUIController.ShowCurTurnDanmaku(Singleton<BattleManager>.Instance.mainBattle._0024jad() + 1);
		}
		else
		{
			m_battleDanmuUIController.CloseDanmaku();
		}
	}

	private void OnDanmuSendButtonClick(UIControllerBase p1)
	{
		string danmuInputFieldValue = m_mainCtrl.GetDanmuInputFieldValue();
		if (string.IsNullOrEmpty(danmuInputFieldValue))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CannotSendEmptyDanmakuTip);
			return;
		}
		if (BattleHelper._0024svb())
		{
			DanmakuEntry p2 = new DanmakuEntry
			{
				Content = Singleton<SensitiveWordManager>.Instance._0024rDb("", danmuInputFieldValue),
				UserId = m_playerContext.GamePlayer._0024qkD()
			};
			ShowOneDanmaku(p2);
			m_mainCtrl.CloseDanmuInputFieldPanel();
			return;
		}
		PostDanmakuEntry p3 = new PostDanmakuEntry
		{
			Content = danmuInputFieldValue,
			Turn = Singleton<BattleManager>.Instance.mainBattle._0024jad() + 1
		};
		if (BattleReportWallUtil.IsShowCurReportDanmoku)
		{
			StartPostBattleReportWallDanmuReqNetTask(p3);
		}
		else
		{
			StartPosttDanmuReqNetTask(p3);
		}
	}

	private void OnStrategyBtnClick(UIControllerBase p1)
	{
		BattleStrategyUITask.StartUITask();
	}

	private void OnXunZiBtnClick(UIControllerBase p1)
	{
		CrosswordAchievementUITask.StartUITask(BattleStaticVar.mainBattle._0024ied());
	}

	private void OnSkipBattleButtonClick(UIControllerBase p1)
	{
		Singleton<BattleManager>.Instance.SkipLogic();
	}

	private void OnWithdrawButtonClick(UIControllerBase p1)
	{
		if (m_isClickedWithdrawButtonWait4Execute)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WaitActionEndUseWithdrawButton);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_Regret, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Regret);
			return;
		}
		SetAutoCombat(p1: false, p2: true);
		m_isClickedWithdrawButtonWait4Execute = true;
		Singleton<BattleManager>.Instance.AddEndClip(CallbackProcessClip.Create(OnWithdraw));
	}

	private void OnContinueBattleButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl.IsAutoFight)
		{
			Singleton<BattleManager>.Instance.IsActiveContinuousBattle = !Singleton<BattleManager>.Instance.IsActiveContinuousBattle;
			m_mainCtrl.UpdateContinueBattleState(Singleton<BattleManager>.Instance.IsActiveContinuousBattle);
		}
	}

	private void OnGridBorderButtonClick(UIControllerBase p1)
	{
		m_isShowGridBorderLine = !m_isShowGridBorderLine;
		Singleton<BattleSceneGridManager>.Instance.ShowOrHideGridBorderLine(m_isShowGridBorderLine);
		m_mainCtrl.UpdateGridBorderButtonUIState(m_isShowGridBorderLine);
	}

	private void OnBeastBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnBeastBtnClick");
		if (!Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou() || m_mainCtrl.IsAutoFight)
		{
			return;
		}
		try
		{
			int huanShouId = Singleton<BattleManager>.Instance.mainBattle._0024dzC(BattleStaticVar.hostTeamControllerId).HuanShouId;
			if (!Singleton<BattleManager>.Instance.mainBattle._0024lad(BattleStaticVar.hostTeamControllerId, huanShouId, out var p2))
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
				return;
			}
			IEnumerable<BattleGrid> enumerable = Singleton<BattleManager>.Instance.mainBattle._0024mad(BattleStaticVar.hostTeamControllerId, huanShouId);
			if (enumerable != null && enumerable.Any())
			{
				Singleton<BattleModeHandler>.Instance.SetUIState2Default();
				Singleton<BattleModeHandler>.Instance.SetUIState2SelectSummonBeastGrid(BattleStaticVar.hostTeamControllerId, huanShouId, enumerable);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void OnBeastBtnLongPressBegin(UIControllerBase p1)
	{
		Debug.Log("OnBeastBtnLongPressBegin");
		if (Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou() && !m_mainCtrl.IsAutoFight && !m_mainCtrl.IsBeastPreviewUIOpen())
		{
			m_mainCtrl.ShowOrHideBeastPreviewUI(p1: true, p2: false);
		}
	}

	private void OnResetBattleClick(UIControllerBase p1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview)
		{
			Singleton<BattleManager>.Instance.ResetBattle(() =>
			{
				Singleton<BattleManager>.Instance.RestartBattle(p1: true);
			});
		}
	}

	private void OnBeastInfoUIBgBtnClick()
	{
		Debug.Log("OnBeastInfoUIBgBtnClick");
		if (Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou() && m_mainCtrl.IsBeastPreviewUIOpen())
		{
			m_mainCtrl.ShowOrHideBeastPreviewUI(p1: false, p2: false);
		}
	}

	private void OnCouponClick(UIControllerBase p1)
	{
		Singleton<BattleManager>.Instance.OnUseWorldRiftTicket();
	}

	private void OnRelicMissionClick(UIControllerBase p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024HAD();
		int num = GameStaticVar.gamePlayer._0024iAD();
		RelicBattleLevelInfo levelInfo = RelicBattleMainUtil.GetLevelInfo(p2, num);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num);
		RelicBattleMissionUITask.StartTask(levelInfo, configDataRelicBattleLevelInfo);
	}

	private void OnWithdraw()
	{
		m_isClickedWithdrawButtonWait4Execute = false;
		if (BattleStaticVar.isCutsceneExcuting)
		{
			return;
		}
		SetAutoCombat(p1: false, p2: true);
		if (!Singleton<WithdrawLocalHandler>.Instance.CanWithdraw())
		{
			if (!m_playerContext.GamePlayer._0024CAe(m_mouthCardId))
			{
				MessageBox.Show(StringTableId.StringTableId_InBattleBuyWithdrawTips, () =>
				{
					StoreItemBuyUITask.StartTask(new PrivilegeWareItemData
					{
						ItemCfg = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(m_giftStoreItemInfo)
					}, null, OnBuyStoreItemCallBack);
				}, () =>
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WithdrawTimeout);
				});
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WithdrawTimeout);
			}
		}
		else if (Singleton<BattleManager>.Instance.isBusy)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WithdrawCannotUse);
		}
		else if (!Singleton<BattleWithdrawManager>.Instance.hasWithdrawKeyFrame)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WithdrawFirstRoundUseTips);
		}
		else
		{
			Singleton<BattleManager>.Instance.PauseProcess(ProcessHandlerState.EPauseId.Main);
			m_battleDanmuUIController.CloseDanmaku();
			m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
			StartWithdraw(p1: true);
		}
	}

	private void OnPreTurnButtonClicked(UIControllerBase p1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("PreTurn");
			if (Singleton<BattleWithdrawManager>.Instance.PreTurn(p1: true))
			{
				LogWithdrawPost();
				ForcesSelectLast();
				m_withdrawUIController.UpdateActionNumText();
				m_withdrawUIController.UpdateBtnState();
			}
		}
	}

	private void OnNextTurnButtonClicked(UIControllerBase p1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("NextTurn");
			if (Singleton<BattleWithdrawManager>.Instance.NextTurn(p1: true))
			{
				LogWithdrawPost();
				ForcesSelectLast();
				m_withdrawUIController.UpdateActionNumText();
				m_withdrawUIController.UpdateBtnState();
			}
		}
	}

	private void OnPreStepButtonClicked(UIControllerBase p1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("PreStep");
			if (Singleton<BattleWithdrawManager>.Instance.PreStep(p1: true))
			{
				LogWithdrawPost();
				ForcesSelectLast();
				m_withdrawUIController.UpdateActionNumText();
				m_withdrawUIController.UpdateBtnState();
				EventOnBattleWinConditionChange();
			}
		}
	}

	private void OnNextStepButtonClicked(UIControllerBase p1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("NextStep");
			if (Singleton<BattleWithdrawManager>.Instance.NextStep(p1: true))
			{
				LogWithdrawPost();
				ForcesSelectLast();
				m_withdrawUIController.UpdateActionNumText();
				m_withdrawUIController.UpdateBtnState();
				EventOnBattleWinConditionChange();
			}
		}
	}

	private void OnCancelButtonClicked(UIControllerBase p1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("Cancel");
			Singleton<BattleWithdrawManager>.Instance.ResetStep(p1: true);
			LogWithdrawPost();
			Singleton<BattleWithdrawManager>.Instance.EndWithdraw();
			Singleton<BattleManager>.Instance.ResumeProcess(ProcessHandlerState.EPauseId.Main);
			m_withdrawUIController.PlayClose();
			m_withdrawUIController.UpdateActionNumText();
			Singleton<BattleModeHandler>.Instance.SetUIState2Default();
			UpdateSmartFocusButtonInfo();
			EventOnBattleWinConditionChange();
			Singleton<BattleModeHandler>.Instance.SmartFocusButtonClick(m_hostTeamCanMoveActors);
		}
	}

	private void OnConfirmButtonClicked(UIControllerBase p1)
	{
		if (!Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			return;
		}
		if (!Singleton<BattleWithdrawManager>.Instance.canWithDrawToCur)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Withdrawhavenotusetips);
			return;
		}
		int maxTurnIndex = Singleton<BattleWithdrawManager>.Instance.GetMaxTurnIndex();
		LogWithdrawPre("Confirm");
		Singleton<BattleWithdrawManager>.Instance.EndWithdraw();
		BattleLocalManager.Instance.Save2Local();
		m_withdrawUIController.PlayComplete();
		if (Singleton<BattleWithdrawManager>.Instance.isCurWithdrawChanged)
		{
			Singleton<WithdrawLocalHandler>.Instance.UseWithdraw();
			m_mainCtrl.UpdateWithdrawNumText();
		}
		Singleton<BattleModeHandler>.Instance.SetUIState2Default();
		UpdateSmartFocusButtonInfo();
		Singleton<BattleModeHandler>.Instance.SmartFocusButtonClick(m_hostTeamCanMoveActors);
		m_withdrawUIController.UpdateActionNumText();
		EventOnBattleWinConditionChange();
		if (BattleStaticVar.curTurnNum < maxTurnIndex + 1 && BattleHelper._0024eVb())
		{
			MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.DeleteRangeTurn(BattleStaticVar.curTurnNum + 1, maxTurnIndex + 1);
		}
	}

	private void LogWithdrawPre(string p1)
	{
		int num = Singleton<BattleWithdrawManager>.Instance.GetCurTurnIndex() + 1;
		int num2 = Singleton<BattleWithdrawManager>.Instance.GetMaxTurnIndex() + 1;
		int curCmdIndex = Singleton<BattleWithdrawManager>.Instance.GetCurCmdIndex();
		int maxCmdIndex = Singleton<BattleWithdrawManager>.Instance.GetMaxCmdIndex();
		Debug.Log($"[BattleAction]悔棋开始，从{num}/{num2}回合，第{curCmdIndex}/{maxCmdIndex}步，执行{p1}");
	}

	private void LogWithdrawPost()
	{
		int num = Singleton<BattleWithdrawManager>.Instance.GetCurTurnIndex() + 1;
		int num2 = Singleton<BattleWithdrawManager>.Instance.GetMaxTurnIndex() + 1;
		int curCmdIndex = Singleton<BattleWithdrawManager>.Instance.GetCurCmdIndex();
		int maxCmdIndex = Singleton<BattleWithdrawManager>.Instance.GetMaxCmdIndex();
		Debug.Log($"[BattleAction]悔棋结束，当前为{num}/{num2}回合，第{curCmdIndex}/{maxCmdIndex}步");
	}

	private void ForcesSelectLast()
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			BattleStaticVar.forceNextActionActorId = Singleton<BattleWithdrawManager>.Instance.lastFocusActorId;
		}
	}

	private void OnWithDrawChooseTurnBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnWithDrawChooseTurnBtnClick");
		if (!m_withdrawUIController.m_withdrawSnapShotUI.m_hasLoadSnapShotData)
		{
			m_withdrawUIController.m_withdrawSnapShotUI.ReloadSnapShotData();
			m_withdrawUIController.m_withdrawSnapShotUI.RefreshScreenShotScrollView();
		}
		int showTunIndex = Singleton<BattleWithdrawManager>.Instance.GetCurTurnIndex();
		m_withdrawUIController.m_withdrawSnapShotUI.m_selectedTurnIndex = showTunIndex;
		m_withdrawUIController.m_withdrawSnapShotUI.RefreshBottomUIByTurnIndex(showTunIndex);
		m_withdrawUIController.m_withdrawSnapShotUI.CenterOnItem(showTunIndex, p2: true);
		PlayUIProcess(m_withdrawUIController.ShowSnapShotUI(p1: true), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_withdrawUIController.m_withdrawSnapShotUI.OnPanelOpen(showTunIndex);
		});
	}

	private void OnWithDrawSnapShotBackBtn(UIControllerBase p1)
	{
		Debug.Log("OnWithDrawSnapShotBackBtn");
		PlayUIProcess(m_withdrawUIController.ShowSnapShotUI(p1: false));
	}

	private void OnWithDrawSnapShotConfirmBtn(UIControllerBase p1)
	{
		Debug.Log("OnWithDrawSnapShotConfirmBtn");
		int selectedTurnIndex = m_withdrawUIController.m_withdrawSnapShotUI.m_selectedTurnIndex;
		Singleton<BattleWithdrawManager>.Instance.WithdrawToTargetTurn(selectedTurnIndex, p2: true);
		m_withdrawUIController.UpdateBtnState();
		PlayUIProcess(m_withdrawUIController.ShowSnapShotUI(p1: false));
		PlayUIProcess(m_withdrawUIController.m_withdrawSnapShotUI.ShowMainUI(p1: false));
	}

	private void EventOnBattleStart()
	{
		m_isClickedWithdrawButtonWait4Execute = false;
		m_mainCtrl.Reset();
		m_mainCtrl.HideBossSkillWarningTip(0, p2: true);
		if (Singleton<BattleWithdrawManager>.HasInstance && Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			return;
		}
		ShowOrHideBattleUI(p1: true);
		m_mainCtrl.UpdateWeatherSkill(null);
		m_mainCtrl.UpdateEnclosureSkill(null);
		m_mainCtrl.UpdateButtonDefaultState();
		m_mainCtrl.UpdateWithdrawNumText();
		m_mainCtrl.UpdateFaBaoSkillFunctionInfo(p1: true);
		Singleton<BattleModeHandler>.Instance.Reset();
		EventOnBattleWinConditionChange();
		UpdateLingHangSkillInfo();
		m_mainCtrl.UpdateBattleTeamInfo();
		m_isShowGridBorderLine = false;
		Singleton<BattleSceneGridManager>.Instance.ShowOrHideGridBorderLine(m_isShowGridBorderLine);
		m_mainCtrl.ShowOrHideGridBorderButton(BattleHelper._0024vvb() || BattleHelper._0024Uvb());
		UpdateGuildAttackInfo();
		OnSouShenBattleStart();
		m_mainCtrl.InitBossBasicInfo();
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_AbysslChallenge:
		{
			int p5 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
			IGamePlayer gamePlayer = m_playerContext.GamePlayer;
			int p6 = gamePlayer._0024lKd()[0];
			AbysslChallengeLevel p7 = gamePlayer._0024TGD<AbysslChallengeLevel>(p6);
			m_mainCtrl.InitBossDamageNum(p5, p7);
			break;
		}
		case BattleType.BattleType_AbysslChallengeNewHard:
			if (!BattleHelper._0024hVb())
			{
				int p4 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
				m_mainCtrl.InitBossDamageNum(p4, null);
			}
			else
			{
				m_mainCtrl.DisableBossDamageNum();
			}
			break;
		case BattleType.BattleType_SouShenBoss:
		case BattleType.BattleType_XiyouBoss:
		{
			int p2 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(p2, null);
			break;
		}
		case BattleType.BattleType_AbyssReappear:
			m_mainCtrl.InitBossDamageNum(0, null);
			break;
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
		{
			int p8 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(p8, null);
			break;
		}
		case BattleType.BattleType_BossChallenge:
		{
			if (!BattleHelper._0024mVb())
			{
				m_mainCtrl.DisableBossDamageNum();
				break;
			}
			int p3 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(p3, null);
			break;
		}
		case BattleType.BattleType_SixXuanXu:
			if (SixXuanXuUtil.IsChallengeBattle())
			{
				int p = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
				m_mainCtrl.InitBossDamageNum(p, null);
			}
			break;
		default:
			m_mainCtrl.DisableBossDamageNum();
			break;
		}
	}

	private void EventOnBattleTurnStarting()
	{
		if (Singleton<BattleManager>.Instance.mainBattle._0024jad() == 0)
		{
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		}
	}

	private void EventOnBattleEnd(BattleResultDataCollection p1)
	{
		EmotionUITask.StopEmotionUITask();
		m_withdrawUIController.SetActiveSafely(p2: false);
		Singleton<BattleModeHandler>.Instance.SetUIState2Default();
	}

	private void OnSkillButtonClick(int p1, SkillTypeEnum p2)
	{
		if (Singleton<BattleManager>.Instance.isBusy || !IsValid)
		{
			return;
		}
		BattleActorInfo actionActor = Singleton<BattleModeHandler>.Instance.ActionActor;
		if (actionActor == null)
		{
			return;
		}
		if (ConfigDataLoader.Instance.IsHomologySkillParentId(p1))
		{
			Singleton<BattleModeHandler>.Instance.SetParentSkillId(p1);
			m_mainCtrl.SetCommonButtonState(BattleUILayoutEnum.Actor_Skill, actionActor);
		}
		else
		{
			if (!actionActor._0024uub(p1, out var _))
			{
				return;
			}
			ActorSkillBase actorSkillBase = actionActor._0024xub(p1);
			if (actorSkillBase == null || actorSkillBase._0024xtC() > 0)
			{
				Debug.LogError("skill is null skillConfig is null or skill is cding");
				return;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
			if (configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_PurchaseItem)
			{
				Singleton<BattleModeHandler>.Instance.SetCastSkillInfo(actorSkillBase);
				BattleStoreHelper.OnBattleStoreSkillBtnClick(actionActor.ActorId);
			}
			else if (configDataSkillInfo.GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf)
			{
				Singleton<BattleModeHandler>.Instance.SetCastSkillInfo(actorSkillBase);
				if (actorSkillBase is ActorSkillTeleport)
				{
					Singleton<BattleModeHandler>.Instance.SetUIState2TeleportPosition(actionActor.RawLocation);
				}
				else
				{
					Singleton<BattleModeHandler>.Instance.SetUIState2ConfirmSkill(actionActor.RawLocation);
				}
			}
			else
			{
				Singleton<BattleModeHandler>.Instance.SetUIState2SelectSkillTarget(actorSkillBase);
			}
		}
	}

	private void OnFaBaoSkillButtonClick(BattleActorInfo p1, ISkill p2)
	{
		if (!Singleton<BattleManager>.Instance.isBusy && IsValid && p1 != null && p2 != null)
		{
			Singleton<BattleModeHandler>.Instance.ActionActor = p1;
			int p3 = p2._0024wtC();
			ActorSkillBase actorSkillBase = p2 as ActorSkillBase;
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3).GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf)
			{
				Singleton<BattleModeHandler>.Instance.SetCastSkillInfo(actorSkillBase);
				Singleton<BattleModeHandler>.Instance.SetUIState2ConfirmSkill(p1.RawLocation);
			}
			else
			{
				Singleton<BattleModeHandler>.Instance.SetUIState2SelectSkillTarget(actorSkillBase);
			}
		}
	}

	private void OnFaBaoSkillFunctionExpandButtonClick()
	{
		if (!Singleton<BattleManager>.Instance.isBusy && IsValid && Singleton<BattleModeHandler>.Instance.ActionActor != null)
		{
			Singleton<BattleModeHandler>.Instance.SetUIState2Default();
		}
	}

	private void OnSkillReturnButtonClick()
	{
		if (!Singleton<BattleManager>.Instance.isBusy && IsValid)
		{
			Singleton<BattleModeHandler>.Instance.ClearParentSkillId();
			m_mainCtrl.SetCommonButtonState(BattleUILayoutEnum.Actor_Skill, Singleton<BattleModeHandler>.Instance.ActionActor);
		}
	}

	private void OnStandbyButtonClick()
	{
		if (!Singleton<BattleManager>.Instance.isBusy && IsValid && BattleBase != null)
		{
			ActorActionEnd(Singleton<BattleModeHandler>.Instance.ActionActor);
		}
	}

	private void OnPreCancelButtonClick()
	{
		if (!Singleton<BattleManager>.Instance.isBusy && IsValid)
		{
			Singleton<BattleModeHandler>.Instance.OnPreCancelButtonClick();
		}
	}

	private void OnCancelButtonClick()
	{
		if (!Singleton<BattleManager>.Instance.isBusy && IsValid)
		{
			Singleton<BattleModeHandler>.Instance.OnCancelButtonClick();
		}
	}

	private void OnConfirmButtonClick()
	{
		if (!Singleton<BattleManager>.Instance.isBusy && IsValid)
		{
			Singleton<BattleModeHandler>.Instance.StartCastSkill();
		}
	}

	private void OnFingerClick(Vector2 p1)
	{
		if (IsValid)
		{
			Singleton<BattleModeHandler>.Instance.OnFingerClick(p1);
		}
	}

	private void EventOnMoveSectionBegin(int p1)
	{
		if (IsValid)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1);
			if (actor == null)
			{
				Debug.LogError($"EventOnMoveSectionBegin {p1} actorId is not Exist");
			}
			else if (actor._0024Eub() || Singleton<BattleManager>.Instance.mainBattle._0024kDd() || !ControllerUtility.HasControllerPermission(actor))
			{
				FinishActorActionRemainTimingForPeakArea();
				Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
				SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
				Singleton<BattleModeHandler>.Instance.ResumeActorMaterial2Default();
			}
			else
			{
				Singleton<BattleSceneGridManager>.Instance.RemoveGridSomeEfx(actor.Location, GridEffectType.Active);
				Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
			}
		}
	}

	private void EventOnMoveSectionEnd(int p1)
	{
		if (!IsValid)
		{
			return;
		}
		Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1);
		BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1) as BattleSceneActor;
		if (actor == null || battleSceneActor == null)
		{
			Debug.LogError("in EventOnMoveSectionEnd, actorInfo or sceneActor is null! ");
			return;
		}
		if (Grid2D._0024hFb(actor.Location, actor.RawLocation))
		{
			Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(actor.Location, GridEffectType.Active);
			Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		}
		if (!battleSceneActor.IsCancelMoveAction && Grid2D._0024hFb(Singleton<BattleModeHandler>.Instance.TargetGrid, actor.RawLocation) && EventOnMoveEnd != null)
		{
			EventOnMoveEnd();
			EventOnMoveEnd = null;
		}
	}

	private void EventOnCombatBegin(bool p1)
	{
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictLockActorEffect(p1: false);
		MessageBox.Close(m_turnFinashMessageBoxId);
		EmotionUITask.StopEmotionUITask();
		if (!CheckIsInBattle())
		{
			return;
		}
		FinishActorActionRemainTimingForPeakArea();
		Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(p1: false);
		Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
		if (p1)
		{
			SetCommonButtonState(BattleUILayoutEnum.None);
			if (!BattleStaticVar.isCutsceneExcuting)
			{
				ShowOrHideBattleUI(p1: false);
			}
		}
		else
		{
			SetCommonButtonState(BattleUILayoutEnum.CastSkill);
			if (!BattleStaticVar.isCutsceneExcuting)
			{
				ShowOrHideBattleUI(p1: true);
			}
		}
	}

	private void EventOnWithDrawEnd()
	{
		UpdateSmartFocusButtonInfo();
		m_mainCtrl.UpdateCtriditionStyleTotalScore();
		UpdateLingHangSkillInfo();
	}

	private void EventOnCombatEnd(List<int> p1, bool p2)
	{
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictLockActorEffect(p1: true);
		if (CheckIsInBattle())
		{
			m_combatBloodUIController.HideUIPanel();
			m_battleCombatUIController.HideCombatInfo();
			if (!BattleStaticVar.isCutsceneExcuting)
			{
				ShowOrHideBattleUI(p1: true);
			}
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
			UpdateSmartFocusButtonInfo();
			if (p2)
			{
				SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
			}
		}
	}

	private void OnCombatEndByTargetDead()
	{
		if (CheckIsInBattle())
		{
			m_battleCombatUIController.HideCombatInfo();
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
			Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
			SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		}
	}

	private void EventOnCastSkillBegin(int p1, Grid2D p2)
	{
		EmotionUITask.StopEmotionUITask();
		if (CheckIsInBattle())
		{
			FinishActorActionRemainTimingForPeakArea();
			Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
			Singleton<BattleModeHandler>.Instance.ResumeActorMaterial2Default();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
			SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor(p2, ActorType.Actor);
			if ((sceneActor != null && sceneActor.IsVisible) || (sceneActor2 != null && sceneActor2.IsVisible))
			{
				bool flag = sceneActor != null && sceneActor2 != null && TeamUtility.IsSameTeam(sceneActor.ActorId, sceneActor2.ActorId);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(p2, flag ? GridEffectType.SkillCureRange : GridEffectType.Attackable);
			}
			Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
			SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		}
	}

	private void EventOnCastSkillEnd()
	{
		if (CheckIsInBattle())
		{
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
			Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
			SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		}
	}

	private void EventOnActorActionEnd()
	{
		if (IsValid)
		{
			FinishActorActionRemainTimingForPeakArea();
			UpdateSmartFocusButtonInfo();
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
			m_mainCtrl.UpdateFaBaoSkillFunctionInfo(p1: false);
			m_mainCtrl.UpdateCtriditionStyleTotalScore();
		}
	}

	private void EventOnActorExtraAction(int p1)
	{
		UpdateSmartFocusButtonInfo();
	}

	private void EventOnSetAutoState(bool p1, bool p2)
	{
		SetAutoCombat(p1, p2);
	}

	private void EventOnShowCombatUIPane(CombatActorWrap p1)
	{
		if (!CheckIsInBattle())
		{
			if (p1.onEnd != null)
			{
				p1.onEnd();
			}
		}
		else
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1.attackerId);
			BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(p1.cooperateAttackerId);
			BattleActorInfo actor3 = BattleActorInfoManager.Instance.GetActor(p1.hitterId);
			ShowCombatUIPanel(actor, actor2, actor3, p1.skillId, p1.onEnd);
		}
	}

	private void EventOnShowActorBattleInfo(BattleActorInfo p1, BattleActorInfo p2, int p3)
	{
		if (CheckIsInBattle())
		{
			ShowActorBattleInfo(p1, p2, p3);
		}
	}

	private void EventOnCampActionStarting(BattleCamp p1, bool p2, bool p3, Action p4)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			return;
		}
		if ((BattleHelper._0024Qvb() && BattleHelper._0024rvb()) & p3)
		{
			if (!BattleHelper._0024svb() && BattleStaticVar.curTurnNum == 1 && !BattleReportWallUtil.IsShowCurReportDanmoku)
			{
				StartGetDanmuReqNetTask();
			}
			else
			{
				ShowCurTurnDanmaku(BattleStaticVar.curTurnNum);
			}
		}
		m_mainCtrl.UpdateWeatherSkill(Singleton<BattleManager>.Instance.mainBattle._0024Xed());
		m_mainCtrl.UpdateEnclosureSkill(Singleton<BattleManager>.Instance.mainBattle._0024Yed());
		Singleton<BattleModeHandler>.Instance.ActionEnd(p1: false);
		Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		m_mainCtrl.ShowOrHideFaBaoSkillFunctionUI(p1 == BattleStaticVar.hostTeamCamp, p2: false, p3: false);
		SetCommonButtonState(BattleUILayoutEnum.None);
	}

	private void BattleTeamActiving(BattleTeamBase p1, bool p2, Action p3)
	{
		if (!CheckIsInBattle())
		{
			return;
		}
		UpdateSmartFocusButtonInfo();
		if (!p2)
		{
			Singleton<BattleModeHandler>.Instance.Reset();
			if (BattleCardGameHelper.IsCardGame() && BattleStaticVar.ActiveTeamControllerId == BattleStaticVar.hostTeamControllerId)
			{
				BattleCardGameHelper.SetSkipNextActorActiveProcess(p1: true);
				SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			}
			else
			{
				SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
			}
		}
		m_mainCtrl.UpdateContinueBattleState(Singleton<BattleManager>.Instance.IsActiveContinuousBattle);
		UpdateActorActionRemainTimeForSouShen();
	}

	private void UpdateActorActionRemainTimeForSouShen()
	{
		if (CheckIsInBattle() && BattleStaticVar.isInMainBattleState && BattleHelper._0024Uvb())
		{
			m_timingFlag = true;
			m_timeOutFireEventFlag = true;
			if (m_lastExecuteTime > 0)
			{
				m_battleActionTime = (float)(new DateTime(m_lastExecuteTime).AddMilliseconds(m_lastNextTurnEndTime) - m_playerContext.GetCurrServerTime()).TotalSeconds;
			}
			else
			{
				m_battleActionTime = (float)(BattleBase._0024JZC() - m_playerContext.GetCurrServerTime()).TotalSeconds;
			}
			m_mainCtrl.StartActorActionRemainTiming(BattleStaticVar.ActiveTeamControllerId);
			m_mainCtrl.UpdateActorActionRemainTime(m_battleActionTime, 0f, BattleStaticVar.ActiveTeamControllerId);
		}
	}

	private void BattleActorOperatingTimeOut(ControllerId p1)
	{
		if (p1 != BattleStaticVar.hostTeamControllerId || !ControllerUtility.HasControllerPermission(p1))
		{
			return;
		}
		if (m_timeOut2ActorWaitOperation && (BattleHelper._0024vvb() || BattleHelper._0024Uvb()))
		{
			if (BattleHelper._0024vvb())
			{
				m_timeOut2ActorWaitOperation = false;
				BattleActorInfo battleActorInfo = Singleton<BattleModeHandler>.Instance.ActionActor;
				if (IsHaveForceActionActor)
				{
					battleActorInfo = ForceActionActor;
				}
				else if (battleActorInfo == null || !battleActorInfo._0024dub() || !ControllerUtility.HasControllerPermission(battleActorInfo))
				{
					UpdateSmartFocusButtonInfo();
					if (m_hostTeamCanMoveActors.Count > 0)
					{
						battleActorInfo = m_hostTeamCanMoveActors.get_Item(0);
					}
				}
				ActorActionEnd(battleActorInfo, p2: true);
			}
			else if (BattleHelper._0024Uvb())
			{
				ConfirmEndTurn();
			}
		}
		else
		{
			Singleton<BattleModeHandler>.Instance.ActionEnd();
			m_mainCtrl.OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, p2: true);
			if (m_autoBattleMessageBoxId != 0)
			{
				MessageBox.Close(m_autoBattleMessageBoxId);
				m_autoBattleMessageBoxId = 0;
			}
		}
	}

	private void RedPointOfChatMessage(ChatChannelType p1, ChatInfo p2)
	{
		switch (p1)
		{
		case ChatChannelType.Wisper:
			if (p2.m_playerInfo.UserId != m_playerContext.GamePlayer._0024qkD())
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
			}
			break;
		case ChatChannelType.Guild:
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024lVd(ChatChannelType.Guild));
			break;
		}
	}

	private bool OnBuyStoreItemCallBack(int p1)
	{
		GameDoPay.GiftStoreBuyReq(ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(m_giftStoreItemInfo), p1);
		return true;
	}

	private void OnBuyStoreItemSuccess()
	{
		m_mainCtrl.UpdateWithdrawNumText();
	}

	private void EventOnGiftStoreItemBuyAck(int p1, int p2, string p3, long p4)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			OnBuyStoreItemSuccess();
		}
	}

	private void EventOnVoucherRechargeAck(int p1, string p2)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			TipWindowUITask.ShowTipWindow(p2);
		}
		else
		{
			OnBuyStoreItemSuccess();
		}
	}

	private void EventOnBattleCommandNtf(IEnumerable<IBattleCommand> p1)
	{
		m_isGameSessionReconnecting = false;
		UpdateBattleCommandTime(p1);
	}

	private void UpdateBattleCommandTime(IEnumerable<IBattleCommand> p1)
	{
		if (p1 == null)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (IBattleCommand item in p1)
		{
			BattleCommandType battleCommandType = item._0024rId();
			IRawBattleCommand rawBattleCommand = item._0024RId();
			if (battleCommandType == BattleCommandType.FormationConfirm)
			{
				RawBattleCommandFormationConfirm rawBattleCommandFormationConfirm = rawBattleCommand as RawBattleCommandFormationConfirm;
				if (rawBattleCommandFormationConfirm.ExecuteTime > m_formationConfirmTime)
				{
					m_formationConfirmTime = rawBattleCommandFormationConfirm.ExecuteTime;
				}
				continue;
			}
			long num = 0L;
			int lastNextTurnEndTime = 0;
			switch (battleCommandType)
			{
			case BattleCommandType.Wait:
				num = (rawBattleCommand as RawBattleCommandActorWait).ExecuteTime;
				flag = true;
				break;
			case BattleCommandType.CastSkill:
				num = (rawBattleCommand as RawBattleCommandActorCastSkill).ExecuteTime;
				flag = true;
				break;
			case BattleCommandType.CardEndTurn:
			{
				RawBattleCommandCardEndTurn obj = rawBattleCommand as RawBattleCommandCardEndTurn;
				num = obj.ExecuteTime;
				lastNextTurnEndTime = obj.NextTurnInputTimeout;
				flag2 = num > m_lastExecuteTime;
				break;
			}
			}
			if (num != 0L && num > m_lastExecuteTime)
			{
				m_lastExecuteTime = num;
				m_lastNextTurnEndTime = lastNextTurnEndTime;
			}
		}
		if (flag)
		{
			FinishActorActionRemainTimingForPeakArea();
		}
		if (flag2)
		{
			FinishActorActionRemainTimingForSouShenPvp();
		}
	}

	private void EventOnGameSessionSyncAck(int p1)
	{
		if (p1 == 0)
		{
			m_isGameSessionReconnecting = true;
			UpdateForReconnect();
		}
	}

	private void EventOnGiftStoreBuyItemNtf(string p1)
	{
		OnBuyStoreItemSuccess();
	}

	private void EventOnBattleActorSelect(int p1)
	{
		if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		}
		else if (BattleHelper._0024uvb() && !BattleHelper._0024Uvb())
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1);
			if (actor == null)
			{
				return;
			}
			m_timingFlag = true;
			m_timeOutFireEventFlag = true;
			if (m_lastExecuteTime > 0)
			{
				TimeSpan timeSpan = m_playerContext.GetCurrServerTime() - new DateTime(m_lastExecuteTime);
				m_battleActionTime = (float)BattleBase._0024MyA() / 1000f - (float)timeSpan.TotalSeconds;
			}
			else
			{
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaFirstTurnExtraTime);
				m_battleActionTime = (float)BattleBase._0024MyA() / 1000f + (float)configDataConfigableConstInt;
				if (m_formationConfirmTime > 0)
				{
					m_battleActionTime -= (float)(m_playerContext.GetCurrServerTime() - new DateTime(m_formationConfirmTime)).TotalSeconds;
				}
			}
			if (BattleHelper._0024vvb(p1: false) && !m_isGameSessionReconnecting)
			{
				int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 2;
				if (m_battleActionTime < (float)num)
				{
					m_battleActionTime = num;
				}
			}
			m_oneSecond = 0f;
			float p2 = (float)BattleBase._0024IyA(BattleStaticVar.ActiveTeamControllerId) / 1000f;
			m_mainCtrl.StartActorActionRemainTiming(actor.ControllerId);
			m_mainCtrl.UpdateActorActionRemainTime(m_battleActionTime, p2, BattleStaticVar.ActiveTeamControllerId);
		}
		else if (!BattleStaticVar.isPlayerTurnEnd)
		{
			m_mainCtrl.UpdateFaBaoSkillFunctionInfo(p1: false);
			m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
		}
	}

	private void TickPlayerTimeText(float p1)
	{
		float num = (float)(int)BattleBase._0024IyA(BattleStaticVar.ActiveTeamControllerId) / 1000f;
		if (m_battleActionTime + num > 0f)
		{
			m_oneSecond += p1;
			if (m_oneSecond > 1f)
			{
				m_oneSecond--;
				m_battleActionTime--;
				m_mainCtrl.UpdateActorActionRemainTime(m_battleActionTime, num, BattleStaticVar.ActiveTeamControllerId);
			}
		}
		else if (m_timeOutFireEventFlag && BattleStaticVar.activeTeam != null)
		{
			BattleActorOperatingTimeOut(BattleStaticVar.activeTeam._0024CiA());
			m_timingFlag = false;
			m_battleActionTime = 0f;
		}
	}

	private void EventOnBattleWinConditionChange()
	{
		string p = string.Empty;
		IBattleCompReferee battleCompReferee = Singleton<BattleManager>.Instance.mainBattle._0024WDd();
		if (battleCompReferee != null)
		{
			if (BattleHelper._0024uvb())
			{
				p = battleCompReferee._0024Qbd();
			}
			else
			{
				p = (TeamUtility.IsFriendTeamType(BattleTeamType.TeamA) ? battleCompReferee._0024Qbd() : battleCompReferee._0024Rbd());
			}
		}
		m_mainCtrl.UpdateConditionValue(p);
	}

	public void EventOnStartTeamQuitVote(ControllerId p1)
	{
		if (!BattleLocalManager.Instance.IsReplaying && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing && BattleStaticVar.isTeamUpMode)
		{
			BattleVoteRetreatUITask.StartUITask();
		}
	}

	public void EventOnReplayingEnd()
	{
		UpdateSmartFocusButtonInfo();
		if (BattleStaticVar.isTeamUpMode && BattleBase != null)
		{
			if (BattleBase._0024Qfd())
			{
				TeamQuitVoteInfo teamQuitVoteInfo = BattleBase._0024rfd();
				Debug.Log($"[Battle] IsOnTeamQuitVote: true, IsConfirmQuit: {teamQuitVoteInfo.m_isConfirmQuit}");
				BattleVoteRetreatUITask.StartUITask();
			}
			else
			{
				Debug.Log("[Battle] IsOnTeamQuitVote: false");
			}
		}
		else if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		}
		else
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.BattleWinConditionChange);
		}
		m_mainCtrl.UpdateWeatherSkill(Singleton<BattleManager>.Instance.mainBattle._0024Xed());
		m_mainCtrl.UpdateEnclosureSkill(Singleton<BattleManager>.Instance.mainBattle._0024Yed());
		m_mainCtrl.UpdateFaBaoSkillFunctionInfo(p1: true);
		int num = Singleton<BattleManager>.Instance.mainBattle._0024cFd();
		UpdateMoraleInfo(num, num);
		UpdateBossBasicInfo();
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_AbysslChallenge:
		{
			int p5 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
			IGamePlayer gamePlayer = m_playerContext.GamePlayer;
			int p6 = gamePlayer._0024lKd()[0];
			AbysslChallengeLevel p7 = gamePlayer._0024TGD<AbysslChallengeLevel>(p6);
			m_mainCtrl.InitBossDamageNum(p5, p7);
			break;
		}
		case BattleType.BattleType_AbysslChallengeNewHard:
			if (!BattleHelper._0024hVb())
			{
				int p4 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
				m_mainCtrl.InitBossDamageNum(p4, null);
			}
			else
			{
				m_mainCtrl.DisableBossDamageNum();
			}
			break;
		case BattleType.BattleType_SouShenBoss:
		case BattleType.BattleType_XiyouBoss:
		{
			int p2 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(p2, null);
			break;
		}
		case BattleType.BattleType_AbyssReappear:
		{
			int p9 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(p9, null);
			break;
		}
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
		{
			int p8 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(p8, null);
			break;
		}
		case BattleType.BattleType_BossChallenge:
		{
			if (!BattleHelper._0024mVb())
			{
				m_mainCtrl.DisableBossDamageNum();
				break;
			}
			int p3 = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(p3, null);
			break;
		}
		case BattleType.BattleType_SixXuanXu:
			if (SixXuanXuUtil.IsChallengeBattle())
			{
				int p = BattleStaticVar.mainBattle._0024Yfd(BattleStaticVar.hostUserId);
				m_mainCtrl.InitBossDamageNum(p, null);
			}
			break;
		default:
			m_mainCtrl.DisableBossDamageNum();
			break;
		}
		OnSouShenReplayEnd();
	}

	private void EventOnSkillAnnounceStart_3C()
	{
		if (!BattleStaticVar.isCutsceneExcuting)
		{
			ShowOrHideBattleUI(p1: false);
		}
	}

	private void EventOnSkillAnnounceEnd_3C()
	{
		if (!BattleStaticVar.isCutsceneExcuting)
		{
			ShowOrHideBattleUI(p1: true);
		}
	}

	private void EventOnActorExtraActive(int p1)
	{
		if (m_hostTeamCanMoveActors == null)
		{
			m_hostTeamCanMoveActors = new List<BattleActorInfo>();
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1);
		if (actor != null && actor._0024dub() && actor._0024gub(SceneActorType.Character) && !m_hostTeamCanMoveActors.Contains(actor) && !actor._0024Hub())
		{
			m_hostTeamCanMoveActors.Add(actor);
			int totalCanMoveActorCount = GetTotalCanMoveActorCount();
			m_mainCtrl.UpdateSmartFocusButtonInfo(m_hostTeamCanMoveActors.Count, totalCanMoveActorCount);
		}
	}

	private void EventOnBattleModeTypeChange(BattleModeType p1)
	{
		if (p1 <= BattleModeType.Withdrew || p1 == BattleModeType.SelectMoveActor)
		{
			m_mainCtrl.ShowOrHideFaBaoSkillFunctionUI(m_mainCtrl.CanShowFaBaoUI, p2: false, p3: false);
			m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
		}
		else
		{
			m_mainCtrl.ShowOrHideFaBaoSkillFunctionUI(p1: false, p2: false, p3: false);
		}
	}

	private void FinishActorActionRemainTimingForPeakArea()
	{
		if (!BattleHelper._0024Uvb())
		{
			m_timeOutFireEventFlag = false;
			m_mainCtrl.FinishActorActionRemainTiming();
		}
	}

	private void FinishActorActionRemainTimingForSouShenPvp()
	{
		if (BattleHelper._0024Uvb())
		{
			m_timeOutFireEventFlag = false;
			m_mainCtrl.FinishActorActionRemainTiming();
		}
	}

	private void ActorActionEnd(BattleActorInfo p1, bool p2 = false)
	{
		if (p1 != null && BattleBase._0024AxA(p1.ControllerId, p1.ActorId))
		{
			if (m_battleCombatUIController != null && m_battleCombatUIController.m_isOpened)
			{
				m_battleCombatUIController.HideCombatInfo();
			}
			Singleton<BattleModeHandler>.Instance.ActionEnd();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1.ActorId);
			if (sceneActor != null)
			{
				sceneActor.SaveActorCurrentDir();
			}
			uint p3 = (p2 ? BattleBase._0024jyA() : 0u);
			if (m_playerContext.ManualActionCtxMakeWait(p1.ControllerId, p1.ActorId, p1.RawLocation, p4: false, out var _, p3))
			{
				Debug.Log($"[BattleAction] {p1.Name} ({p1.CharacterId}_{p1.ActorId}) ActorActionEnd, RawLocation {p1.RawLocation}");
			}
		}
	}

	private bool CheckIsInBattle()
	{
		if (BattleBase != null && BattleBase._0024ied().IsSkipBattle)
		{
			return false;
		}
		if (BattleStaticVar.isInCutSceneState)
		{
			return BattleStaticVar.isPerformanceBattle;
		}
		return true;
	}

	private void ShowCurTurnDanmaku(int p1)
	{
		if (!IsWithdrawing)
		{
			m_battleDanmuUIController.ShowCurTurnDanmaku(p1);
		}
	}

	private void ShowOneDanmaku(DanmakuEntry p1)
	{
		if (!IsWithdrawing)
		{
			m_battleDanmuUIController.ShowOneDanmaku(p1);
		}
	}

	private void UpdateSmartFocusButtonInfo()
	{
		if (Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn)
		{
			return;
		}
		if (m_hostTeamCanMoveActors == null)
		{
			m_hostTeamCanMoveActors = new List<BattleActorInfo>();
		}
		m_hostTeamCanMoveActors.Clear();
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (ControllerUtility.HasControllerPermission(item) && BattleStaticVar.activeTeam != null && item._0024gub(SceneActorType.Character) && item.ControllerId == BattleStaticVar.activeTeam._0024CiA() && !item._0024Hub() && item._0024dub())
			{
				m_hostTeamCanMoveActors.Add(item);
			}
		}
		if (m_hostTeamCanMoveActors.Count > 0)
		{
			m_hostTeamCanMoveActors.Sort((BattleActorInfo p1, BattleActorInfo p2) =>
			{
				if (p1._0024EUb() > p2._0024EUb())
				{
					return -1;
				}
				return (p1._0024EUb() < p2._0024EUb()) ? 1 : 0;
			});
		}
		int totalCanMoveActorCount = GetTotalCanMoveActorCount();
		m_mainCtrl.UpdateSmartFocusButtonInfo(m_hostTeamCanMoveActors.Count, totalCanMoveActorCount);
	}

	private int GetTotalCanMoveActorCount()
	{
		int num = 0;
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
		{
			if (ControllerUtility.HasControllerPermission(item) && BattleStaticVar.activeTeam != null && item._0024gub(SceneActorType.Character) && item.ControllerId == BattleStaticVar.activeTeam._0024CiA() && !item._0024Hub())
			{
				num++;
			}
		}
		return num;
	}

	private void UpdateGuildAttackInfo()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_GuildBattleAttack || Singleton<BattleManager>.Instance.isReportReplay)
		{
			m_guildAttackTimingFlag = false;
			return;
		}
		GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = m_playerContext.GamePlayer._0024vBe();
		if (guildBattleAttackBattleInfo == null || guildBattleAttackBattleInfo.FormationInfo == null || guildBattleAttackBattleInfo.FormationInfo.ActorDetailInfos == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (PlayerTeamBattleFormationInfo.Item actorDetailInfo in guildBattleAttackBattleInfo.FormationInfo.ActorDetailInfos)
		{
			list.Add(actorDetailInfo.m_charIntanceInfo.m_charId);
		}
		m_mainCtrl.UpdateGuildFetterInfo(list);
		m_mainCtrl.UpdateGuildAttackTimeText(BattleHelper._0024Yvb());
		m_mainCtrl.ShowOrHideGuildAttackRemainTime(p1: true);
		m_oneSecond = 0f;
		m_guildAttackTimingFlag = true;
	}

	private void UpdateLingHangSkillInfo()
	{
		int p = 0;
		if (BattleHelper._0024BVb())
		{
			foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
			{
				if (item.ControllerId == BattleStaticVar.hostTeamControllerId && item._0024gub(SceneActorType.Character) && !item.BattleActor._0024iGC() && GameStaticVar.gamePlayer._0024eyd(item.CharacterId))
				{
					p = item.CharacterId;
					break;
				}
			}
		}
		m_mainCtrl.UpdateLingHangSkillInfo(p);
	}

	private void EventOnRemoveSceneActorBlood(int p1)
	{
		UpdateLingHangSkillInfo();
	}

	private void TickGuildAttackTimeText(float p1)
	{
		m_oneSecond += p1;
		if (!(m_oneSecond > 1f))
		{
			return;
		}
		m_oneSecond--;
		int num = BattleHelper._0024Yvb();
		if (num > 0)
		{
			m_mainCtrl.UpdateGuildAttackTimeText(num);
			return;
		}
		Debug.LogErrorFormat("战斗阶段 公会战 战斗超时 ({0})，失败！！！！", num);
		m_mainCtrl.ShowOrHideGuildAttackRemainTime(p1: false);
		m_guildAttackTimingFlag = false;
		if (Singleton<BattleManager>.HasInstance)
		{
			m_playerContext.GiveUp(BattleStaticVar.hostTeam._0024CiA(), out var _);
		}
	}

	private void StartGetDanmuReqNetTask()
	{
		BattleType battleType = BattleStaticVar.battleType;
		int iD = Singleton<BattleManager>.Instance.mainBattle._0024ied().ID;
		GetLevelDanmakuReqNetTask getLevelDanmakuReqNetTask = new GetLevelDanmakuReqNetTask((int)battleType, iD);
		getLevelDanmakuReqNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is GetLevelDanmakuReqNetTask { IsNetworkError: false, Result: 0 })
			{
				ShowCurTurnDanmaku(1);
			}
		};
		getLevelDanmakuReqNetTask.Start();
	}

	private void StartPosttDanmuReqNetTask(PostDanmakuEntry p1)
	{
		BattleType battleType = BattleStaticVar.battleType;
		int iD = Singleton<BattleManager>.Instance.mainBattle._0024ied().ID;
		PostLevelDanmakuReqNetTask postLevelDanmakuReqNetTask = new PostLevelDanmakuReqNetTask((int)battleType, iD, p1);
		postLevelDanmakuReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is PostLevelDanmakuReqNetTask { IsNetworkError: false, Result: 0 } postLevelDanmakuReqNetTask2)
			{
				ShowOneDanmaku(postLevelDanmakuReqNetTask2.GetDanmakuEntry());
				m_mainCtrl.CloseDanmuInputFieldPanel();
			}
		};
		postLevelDanmakuReqNetTask.Start();
	}

	private void StartPostBattleReportWallDanmuReqNetTask(PostDanmakuEntry p1)
	{
		PostBattleReportWallDanmakuReqNetTask postBattleReportWallDanmakuReqNetTask = new PostBattleReportWallDanmakuReqNetTask(Singleton<BattleManager>.Instance.replayContext.peakArenaReport.ReportInfo.InstanceId, p1);
		postBattleReportWallDanmakuReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is PostBattleReportWallDanmakuReqNetTask { IsNetworkError: false, Result: 0 } postBattleReportWallDanmakuReqNetTask2)
			{
				ShowOneDanmaku(postBattleReportWallDanmakuReqNetTask2.GetDanmakuEntry());
				m_mainCtrl.CloseDanmuInputFieldPanel();
			}
		};
		postBattleReportWallDanmakuReqNetTask.Start();
	}

	public void UpdateBossBasicInfo()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateBossBasicInfo();
		}
	}

	public void ShowTalismanNotice(SixXuanXuTalismanRateInfo p1, Action<bool> p2)
	{
		if (m_battleSixXuanXuUICtrl == null)
		{
			p2?.Invoke(obj: true);
		}
		else
		{
			m_battleSixXuanXuUICtrl.ShowTalismanNotice(p1, p2);
		}
	}

	public void UpdateTalismanTaskCount(int p1, int p2, bool p3, bool p4, Action<bool> p5)
	{
		if (m_battleSixXuanXuUICtrl == null)
		{
			p5?.Invoke(obj: true);
		}
		else
		{
			m_battleSixXuanXuUICtrl.UpdateTalismanTaskCount(p1, p2, p3, p4, p5);
		}
	}

	private void InitSixXuanXuUI()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_SixXuanXu || m_mainCtrl == null || m_uiCtrlArray.Length <= 5)
		{
			return;
		}
		m_battleSixXuanXuUICtrl = m_uiCtrlArray[5] as BattleSixXuanXuUICtrl;
		if (!(m_battleSixXuanXuUICtrl == null))
		{
			m_mainCtrl.EventOnSixXuanXuUIShowOrHide += OnSixXuanXuUIShowOrHide;
			if (m_battleCombatUIController != null)
			{
				m_battleCombatUIController.EventOnOpenStateChanged += OnCombatUIOpenStateChanged;
			}
			m_battleSixXuanXuUICtrl.ShowOrHide(p1: false, p2: true);
		}
	}

	private void ClearSixXuanXuUI()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu)
		{
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnSixXuanXuUIShowOrHide -= OnSixXuanXuUIShowOrHide;
			}
			if (m_battleCombatUIController != null)
			{
				m_battleCombatUIController.EventOnOpenStateChanged -= OnCombatUIOpenStateChanged;
			}
			m_battleSixXuanXuUICtrl = null;
		}
	}

	private void OnSixXuanXuUIShowOrHide(bool p1, BattleActorChar p2, bool p3)
	{
		if (p3)
		{
			if (m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.BasicCommonButton)
			{
				if (m_mainCtrl.CurrentActiveActor != null)
				{
					m_battleSixXuanXuUICtrl?.ShowOrHide(p1: false);
				}
				else
				{
					m_battleSixXuanXuUICtrl?.ShowBottom();
				}
			}
			else if (m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.Actor_Skill)
			{
				m_battleSixXuanXuUICtrl?.ShowBottom();
			}
			else
			{
				m_battleSixXuanXuUICtrl?.HideTop();
			}
		}
		else if (!p1 || !m_battleSixXuanXuUICtrl.IsFormationSwitching)
		{
			if (p1 && m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.BasicCommonButton && m_mainCtrl.CurrentActiveActor != null)
			{
				p1 = false;
			}
			if (p1 && !TeamUtility.IsHostTeam(BattleStaticVar.activeTeam))
			{
				p1 = false;
			}
			if (m_battleCombatUIController != null && m_battleCombatUIController.m_isOpened && p2 != null)
			{
				m_battleSixXuanXuUICtrl?.ShowOrHideRate(p1: true, p2);
			}
			else if (p1 && m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.Actor_SelectSkillTargetBtn)
			{
				m_battleSixXuanXuUICtrl?.ShowOrHideTop(p1: true);
			}
			else if (p1 && (m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.Actor_CastSkillConfirmBtn || m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.CastSkill))
			{
				m_battleSixXuanXuUICtrl?.ShowOrHideRate(p1: true, p2, m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.CastSkill);
			}
			else
			{
				m_battleSixXuanXuUICtrl?.ShowOrHide(p1);
			}
		}
	}

	private void OnCombatUIOpenStateChanged(bool p1)
	{
		if (m_battleSixXuanXuUICtrl == null)
		{
			return;
		}
		if (!p1 && m_battleCombatUIController.IsConfirmingSkill)
		{
			m_battleSixXuanXuUICtrl.IsCombatUIOpen = false;
			return;
		}
		if (p1 && !TeamUtility.IsHostTeam(BattleStaticVar.activeTeam))
		{
			p1 = false;
		}
		m_battleSixXuanXuUICtrl.IsCombatUIOpen = p1;
		m_battleSixXuanXuUICtrl.ShowOrHideRate(p1, m_mainCtrl.CurrentActiveActor?.BattleActor);
	}

	private void RegisterSouShenEvents()
	{
		if (BattleCardGameHelper.IsCardGame())
		{
			m_mainCtrl.m_cardHandInvokeBtnUI.m_btn.AddClickListener(() =>
			{
				OnSouShenCardInvokeBtnClick(null);
			});
			m_mainCtrl.SetButtonClickListener("m_cardHistoryBtn", OnSouShenCardHistoryBtnClick);
			m_mainCtrl.EventOnCardDetailUIClose += OnCardInfoUIClose;
			m_mainCtrl.m_battleCardCharInfoUI.EventOnShowSkillDes += OnSkillDescBtnClick;
			m_mainCtrl.m_battleCardYokaiInfoUI.EventOnShowSkillDes += OnSkillDescBtnClick;
			Singleton<EventManager>.Instance._0024xob<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardOnDrag, EventOnHandItemOnDrag);
			Singleton<EventManager>.Instance._0024xob<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragBegin, EventOnHandItemDragBegin);
			Singleton<EventManager>.Instance._0024xob<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragEnd, EventOnHandItemDragEnd);
			Singleton<EventManager>.Instance._0024Wob<BattleCardInstanceInfo>(EventID.SouShenBattleCardHistoryCardItemClick, OnCardHistoryItemClick);
			Singleton<EventManager>.Instance._0024Wob<BattleCardInstanceInfo>(EventID.SouShenBattleHandCardOnClick, OnHandItemClick);
			Singleton<EventManager>.Instance._0024Wob<bool>(EventID.SouShenBattleHistoryCloseEnd, OnCardHistoryCloseEnd);
			Singleton<EventManager>.Instance._0024Xob<BattleSouShenCard, bool, Action>(EventID.SouShenBattlePutCardIntoHand, OnPlayPutCardIntoHand);
			Singleton<EventManager>.Instance._0024xob<BattleSouShenCard, Action>(EventID.SouShenBattleCardDiscard, OnPlayCardDiscard);
			Singleton<EventManager>.Instance._0024wob(EventID.SouShenBattleRefinerSkillBtnClick, OnRefinerSkillBtnClick);
			Singleton<EventManager>.Instance._0024Wob<SouShenCardTargetData>(EventID.SouShenBattlePlayerStartPlayCard, OnPlayerStartPlayCard);
			Singleton<EventManager>.Instance._0024xob<BattleSouShenCard, Action>(EventID.SouShenBattlePlayerPlayedCard, OnPlayerPlayedCard);
			Singleton<EventManager>.Instance._0024Xob<List<BattleSouShenCard>, SouShenCardRemoveSrcType, Action>(EventID.SouShenBattleRemoveCardFromHand, OnPlayerRemoveCard);
			Singleton<EventManager>.Instance._0024wob(EventID.SouShenBattleRefreshFinishBtn, RefreshFinishBtn);
			Singleton<EventManager>.Instance._0024xob<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillOnDrag, EventOnRefinerSkillOnDrag);
			Singleton<EventManager>.Instance._0024xob<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillDragBegin, EventOnRefinerSkillDragBegin);
			Singleton<EventManager>.Instance._0024xob<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillDragEnd, EventOnRefinerSkillDragEnd);
			Singleton<EventManager>.Instance._0024Xob<int, Action, bool>(EventID.SouShenBattleCardCostUpdate, OnPlayerCardCostManaUpdate);
			Singleton<EventManager>.Instance._0024xob<List<int>, Action>(EventID.SouShenBattlePutHandCardIntoLib, OnPlayerPutHandCardIntoLib);
			Singleton<EventManager>.Instance._0024Wob<CardRecord>(EventID.SouShenBattleCardHistoryRefinerSkillItemClick, OnCardHistoryRefinerSkillItemClick);
			Singleton<EventManager>.Instance._0024Wob<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnTeamFormationEnd);
			Singleton<EventManager>.Instance._0024Xob<List<BattleSouShenCard>, List<BattleSouShenCard>, Action>(EventID.SouShenBattleReplaceHandCards, OnReplaceHandCards);
			Singleton<EventManager>.Instance._0024Wob<Action>(EventID.SouShenBattleDamageToRefiner, OnDamageToRefiner);
			if (BattleHelper._0024DVb())
			{
				m_mainCtrl.SetButtonClickListener("m_xiyouRelicBagBtn", OnXiYouRelicBagBtnClick);
				m_mainCtrl.m_xiyouRelicBagUI.EventOnRelicItemClick += OnXiYouRelicBagItemClick;
			}
		}
	}

	private void UnRegisterSouShenEvents()
	{
		if (BattleCardGameHelper.IsCardGame())
		{
			Singleton<EventManager>.Instance._0024Zob<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardOnDrag, EventOnHandItemOnDrag);
			Singleton<EventManager>.Instance._0024Zob<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragBegin, EventOnHandItemDragBegin);
			Singleton<EventManager>.Instance._0024Zob<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragEnd, EventOnHandItemDragEnd);
			Singleton<EventManager>.Instance._0024zob<BattleCardInstanceInfo>(EventID.SouShenBattleCardHistoryCardItemClick, OnCardHistoryItemClick);
			Singleton<EventManager>.Instance._0024zob<BattleCardInstanceInfo>(EventID.SouShenBattleHandCardOnClick, OnHandItemClick);
			Singleton<EventManager>.Instance._0024zob<bool>(EventID.SouShenBattleHistoryCloseEnd, OnCardHistoryCloseEnd);
			Singleton<EventManager>.Instance._0024aOb<BattleSouShenCard, bool, Action>(EventID.SouShenBattlePutCardIntoHand, OnPlayPutCardIntoHand);
			Singleton<EventManager>.Instance._0024Zob<BattleSouShenCard, Action>(EventID.SouShenBattleCardDiscard, OnPlayCardDiscard);
			Singleton<EventManager>.Instance._0024Yob(EventID.SouShenBattleRefinerSkillBtnClick, OnRefinerSkillBtnClick);
			Singleton<EventManager>.Instance._0024zob<SouShenCardTargetData>(EventID.SouShenBattlePlayerStartPlayCard, OnPlayerStartPlayCard);
			Singleton<EventManager>.Instance._0024Zob<BattleSouShenCard, Action>(EventID.SouShenBattlePlayerPlayedCard, OnPlayerPlayedCard);
			Singleton<EventManager>.Instance._0024aOb<List<BattleSouShenCard>, SouShenCardRemoveSrcType, Action>(EventID.SouShenBattleRemoveCardFromHand, OnPlayerRemoveCard);
			Singleton<EventManager>.Instance._0024Yob(EventID.SouShenBattleRefreshFinishBtn, RefreshFinishBtn);
			Singleton<EventManager>.Instance._0024zob<BattleCardDetailInfoUIBase>(EventID.SouShenBattleCardInfoUIClose, OnCardInfoUIClose);
			Singleton<EventManager>.Instance._0024Zob<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillOnDrag, EventOnRefinerSkillOnDrag);
			Singleton<EventManager>.Instance._0024Zob<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillDragBegin, EventOnRefinerSkillDragBegin);
			Singleton<EventManager>.Instance._0024Zob<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillDragEnd, EventOnRefinerSkillDragEnd);
			Singleton<EventManager>.Instance._0024aOb<int, Action, bool>(EventID.SouShenBattleCardCostUpdate, OnPlayerCardCostManaUpdate);
			Singleton<EventManager>.Instance._0024Zob<List<int>, Action>(EventID.SouShenBattlePutHandCardIntoLib, OnPlayerPutHandCardIntoLib);
			Singleton<EventManager>.Instance._0024zob<CardRecord>(EventID.SouShenBattleCardHistoryRefinerSkillItemClick, OnCardHistoryRefinerSkillItemClick);
			Singleton<EventManager>.Instance._0024zob<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnTeamFormationEnd);
			Singleton<EventManager>.Instance._0024aOb<List<BattleSouShenCard>, List<BattleSouShenCard>, Action>(EventID.SouShenBattleReplaceHandCards, OnReplaceHandCards);
			Singleton<EventManager>.Instance._0024zob<Action>(EventID.SouShenBattleDamageToRefiner, OnDamageToRefiner);
		}
	}

	private void EventOnHandItemOnDrag(BattleSouShenHandItemRootUI p1, Vector2 p2)
	{
		m_mainCtrl.dragHandItemRootUI.SetRectPosition(p2);
		OnDragCardItemUpdateGrid();
	}

	private void EventOnHandItemDragBegin(BattleSouShenHandItemRootUI p1, Vector2 p2)
	{
		Singleton<BattleModeHandler>.Instance.ResetActionActor();
		p1.m_mainUIState.SetToUIStateExtra("Fume");
		BattleStaticVar.CurrentDragCard = p1.m_cardInstanceInfo;
		m_mainCtrl.dragHandItemRootUI.SetRectPosition(p2);
		m_mainCtrl.dragHandItemRootUI.SetData(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1.m_cardInstanceInfo.CardInstanceId, p3: true, p4: true);
		m_mainCtrl.dragHandItemRootUI.m_internalUI.m_holdHighLightEfx.SetActiveSafely(p2: true);
		m_mainCtrl.dragHandItemRootUI.SetActiveSafely(p2: true);
		if (BattleCardGameHelper.CardGameCurrentCostLeft() >= p1.m_cardInstanceInfo.CurrentCostMana)
		{
			m_mainCtrl.m_battleCardGameHandUIController.ShowPlayCardManaCostPreview(p1.m_cardInstanceInfo.CurrentCostMana);
		}
		BattleCardGameHelper.ShowCardTargetGridEffect(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1.m_cardInstanceInfo.CardInstanceId);
	}

	private void EventOnHandItemDragEnd(BattleSouShenHandItemRootUI p1, Vector2 p2)
	{
		Debug.Log("EventOnHandItemDragEnd");
		int dragCardInstanceId = BattleStaticVar.CurrentDragCard.CardInstanceId;
		Grid2D dragGrid = BattleStaticVar.LastDragTouchGrid;
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(null);
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		BattleStaticVar.CurrentDragCard = null;
		BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
		p1.RefreshUI();
		if (m_mainCtrl.m_battleCardGameHandUIController.IsMouseInCancelArea() || !BattleCardGameHelper.CanDragCardOrRefinerSkill(dragGrid))
		{
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(p2: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshManaUI();
			m_mainCtrl.m_battleCardGameHandUIController.ShowCancelPlayCardManaCostUI(p1.m_cardInstanceInfo.CurrentCostMana);
			return;
		}
		if (!BattleStaticVar.mainBattle._0024MxA(BattleStaticVar.ActiveTeamControllerId, dragCardInstanceId, out var p3))
		{
			TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(p2: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshManaUI();
			m_mainCtrl.m_battleCardGameHandUIController.ShowCancelPlayCardManaCostUI(p1.m_cardInstanceInfo.CurrentCostMana);
			return;
		}
		int p4 = 0;
		bool isNormalSkillSpellCard = BattleCardGameHelper.IsNormalSkillSpellCard(p1.m_cardInstanceInfo.CardConfigId, out p4);
		if (!BattleStaticVar.mainBattle._0024UZC(BattleStaticVar.ActiveTeamControllerId, dragCardInstanceId, out p3, out var p5))
		{
			PlayCardEffectWhenDragEnd(() =>
			{
				if (isNormalSkillSpellCard)
				{
					Singleton<BattleModeHandler>.Instance.SetUI2NoneTargetNormalSkillSpellCardConfirm(BattleStaticVar.ActiveTeamControllerId, dragCardInstanceId);
				}
				else
				{
					PlayerPlayCardInternal(dragCardInstanceId, 0, dragGrid, Grid2D.Null);
				}
			});
		}
		else if (Grid2D._0024hFb(dragGrid, Grid2D.Null))
		{
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(p2: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
		}
		else if (!p5.Contains(dragGrid))
		{
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(p2: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
		}
		else
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(dragGrid, p2: true, p3: false, () =>
			{
				PlayCardHasTarget(dragCardInstanceId, dragGrid);
			});
		}
	}

	private void PlayCardHasTarget(int p1, Grid2D p2)
	{
		if (BattleStaticVar.mainBattle._0024BWC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1)._0024ImA() == SouShenCardType.SouShenCardType_Spell)
		{
			PlayCardEffectWhenDragEnd(() =>
			{
				Singleton<BattleModeHandler>.Instance.SetUIState2SelectSouShenCardTarget(BattleStaticVar.ActiveTeamControllerId, p1, p2);
			});
		}
		else
		{
			PlayCardEffectWhenDragEnd(() =>
			{
				PlayerPlayCardInternal(p1, 0, p2, Grid2D.Null);
			});
		}
	}

	private void PlayCardEffectWhenDragEnd(Action p1)
	{
		PlayUIProcess(m_mainCtrl.dragHandItemRootUI.ShowPlayCardEffect(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(p2: false);
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void EventOnRefinerSkillOnDrag(BattleSouShenRefinerSKillItemUI p1, Vector2 p2)
	{
		m_mainCtrl.mDragDragRefinerSkillUI.SetRectPosition(p2);
		OnDragRefinerSkillItemUpdateGrid();
	}

	private void EventOnRefinerSkillDragBegin(BattleSouShenRefinerSKillItemUI p1, Vector2 p2)
	{
		Singleton<BattleModeHandler>.Instance.ResetActionActor();
		m_mainCtrl.mDragDragRefinerSkillUI.SetRectPosition(p2);
		m_mainCtrl.mDragDragRefinerSkillUI.RefreshUI();
		m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(p2: true);
		int num = BattleCardGameHelper.PlayerRefinerSkillCost();
		if (BattleCardGameHelper.CardGameCurrentCostLeft() >= num)
		{
			m_mainCtrl.m_battleCardGameHandUIController.ShowPlayCardManaCostPreview(num);
		}
		BattleCardGameHelper.ShowRefinerSkillTargetGridEffect(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	private void EventOnRefinerSkillDragEnd(BattleSouShenRefinerSKillItemUI p1, Vector2 p2)
	{
		Grid2D lastDragTouchGrid = BattleStaticVar.LastDragTouchGrid;
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(null);
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
		int p3 = BattleCardGameHelper.PlayerRefinerSkillCost();
		int p4;
		List<Grid2D> p5;
		if (m_mainCtrl.m_battleCardGameHandUIController.IsMouseInCancelArea() || !BattleCardGameHelper.CanDragCardOrRefinerSkill(lastDragTouchGrid))
		{
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(p2: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshManaUI();
			m_mainCtrl.m_battleCardGameHandUIController.ShowCancelPlayCardManaCostUI(p3);
		}
		else if (!BattleStaticVar.mainBattle._0024EVC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)._0024KHA(out p4))
		{
			TipWindowUITask.ShowTipWindow(p4, TipWindowUITask.TipType.Normal);
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(p2: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshManaUI();
			m_mainCtrl.m_battleCardGameHandUIController.ShowCancelPlayCardManaCostUI(p3);
		}
		else if (!BattleStaticVar.mainBattle._0024wZC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, out p4, out p5))
		{
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(p2: false);
			Singleton<BattleModeHandler>.Instance.SetUiState2RefinerSkillTargetConfirm(Grid2D.Null, p2: false);
		}
		else if (Grid2D._0024hFb(lastDragTouchGrid, Grid2D.Null) || !p5.Contains(lastDragTouchGrid))
		{
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(p2: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
		}
		else
		{
			Singleton<BattleModeHandler>.Instance.SetUiState2RefinerSkillTargetConfirm(lastDragTouchGrid, p2: true);
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(p2: false);
		}
	}

	private void OnDragRefinerSkillItemUpdateGrid()
	{
		if (m_mainCtrl.m_battleCardGameHandUIController.IsMouseInCancelArea())
		{
			BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
			List<GridDecalData> dragRefinerSkillGridDecal = BattleCardGameHelper.GetDragRefinerSkillGridDecal(BattleStaticVar.ActiveTeamControllerId, Grid2D.Null);
			Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragRefinerSkillGridDecal, p2: true);
			return;
		}
		Vector2 p = BattleCardGameHelper.GetCurrentTouchPosition();
		if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(p, out var p2))
		{
			if (Grid2D._0024HFb(BattleStaticVar.LastDragTouchGrid, Grid2D.Null))
			{
				List<GridDecalData> dragRefinerSkillGridDecal = BattleCardGameHelper.GetDragRefinerSkillGridDecal(BattleStaticVar.ActiveTeamControllerId, Grid2D.Null);
				Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragRefinerSkillGridDecal, p2: true);
			}
			BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
		}
		else if (!Grid2D._0024hFb(BattleStaticVar.LastDragTouchGrid, p2))
		{
			BattleStaticVar.LastDragTouchGrid = p2;
			List<GridDecalData> dragRefinerSkillGridDecal = BattleCardGameHelper.GetDragRefinerSkillGridDecal(BattleStaticVar.ActiveTeamControllerId, BattleStaticVar.LastDragTouchGrid);
			Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragRefinerSkillGridDecal, p2: true);
		}
	}

	private void OnSouShenCardInvokeBtnClick(UIControllerBase p1)
	{
		Singleton<BattleModeHandler>.Instance.SetUIState2Default();
		SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
	}

	private void OnSouShenCardHistoryBtnClick(UIControllerBase p1)
	{
		IEnumerable<CardRecord> source = BattleStaticVar.mainBattle._0024EWC();
		if (!source.Any())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenNoCardHistory);
		}
		else if (!m_currentShowCardHistoryUI)
		{
			m_currentShowCardHistoryUI = true;
			m_mainCtrl.m_cardHistoryUIController.RefreshUI(source.Reverse().ToList());
			PlayUIProcess(m_mainCtrl.m_cardHistoryUIController.ShowMainUI(p1: true));
		}
	}

	private void OnCardHistoryItemClick(BattleCardInstanceInfo p1)
	{
		if (p1 != null)
		{
			ShowCardDetailUI(p1, p2: false);
		}
	}

	private void OnHandItemClick(BattleCardInstanceInfo p1)
	{
		ShowCardDetailUI(p1, p2: true);
	}

	private void OnCardHistoryCloseEnd(bool p1)
	{
		if (p1)
		{
			m_mainCtrl.ShowCardHistoryBtnUIAnim();
		}
		m_currentShowCardHistoryUI = false;
	}

	private void OnSkillDescBtnClick(BattleCardInstanceInfo p1, bool p2)
	{
		m_mainCtrl.m_skillDescUIController.ShowSouShenCardSkillDesc(p1, p2);
	}

	public BattleSouShenHandItemRootUI GetHandCardItemUIByCardId(int p1)
	{
		try
		{
			foreach (BattleSouShenHandItemRootUI handItem in m_mainCtrl.m_battleCardGameHandUIController.m_handItemList)
			{
				if (handItem.m_cardInstanceInfo.CardConfigId == p1)
				{
					return handItem;
				}
			}
			return null;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}

	public BattleSouShenHandItemRootUI GetHandCardItemUIByIndex(int p1)
	{
		try
		{
			return m_mainCtrl.m_battleCardGameHandUIController.m_handItemList.get_Item(p1);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}

	public void RefreshAllHandCardData()
	{
		if (!BattleCardGameHelper.IsCardGame())
		{
			return;
		}
		foreach (BattleSouShenHandItemRootUI handItem in m_mainCtrl.m_battleCardGameHandUIController.m_handItemList)
		{
			handItem.RefreshUI(p1: true);
		}
	}

	public void SetSouShenUI(BattleCardUIMask p1, bool p2 = false, Action<bool> p3 = null)
	{
		m_mainCtrl.ShowBattleCardUIMode(p1, p2, p3);
	}

	public BattleSouShenRefinerSKillItemUI GetRefinerSkillItemUI()
	{
		return m_mainCtrl.m_battleCardGameHandUIController.m_refinerSkillItemUI;
	}

	public void TryUpdateCardCost(Action p1)
	{
		UpdateSmartFocusButtonInfo();
		UIProcess uiProcess = null;
		if (!m_mainCtrl.m_battleCardGameHandUIController.TryUpdateCardCost(out uiProcess) && p1 != null)
		{
			p1();
			return;
		}
		m_mainCtrl.SwitchToPutHandToHandUI((bool flag) =>
		{
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
			PlayUIProcess(uiProcess, p2: true, (UIProcess uIProcess, bool flag2) =>
			{
				if (p1 != null)
				{
					p1();
				}
			});
		});
	}

	private void OnDragCardItemUpdateGrid()
	{
		if (m_mainCtrl.m_battleCardGameHandUIController.IsMouseInCancelArea())
		{
			BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
			List<GridDecalData> dragCardGridDecal = BattleCardGameHelper.GetDragCardGridDecal(BattleStaticVar.ActiveTeamControllerId, BattleStaticVar.CurrentDragCard.CardInstanceId, Grid2D.Null, Grid2D.Null);
			Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragCardGridDecal, p2: true);
			return;
		}
		Vector2 p = BattleCardGameHelper.GetCurrentTouchPosition();
		if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(p, out var p2))
		{
			p2 = Grid2D.Null;
			if (Grid2D._0024HFb(BattleStaticVar.LastDragTouchGrid, Grid2D.Null))
			{
				List<GridDecalData> dragCardGridDecal = BattleCardGameHelper.GetDragCardGridDecal(BattleStaticVar.ActiveTeamControllerId, BattleStaticVar.CurrentDragCard.CardInstanceId, p2, Grid2D.Null);
				Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragCardGridDecal, p2: true);
			}
			BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
		}
		else if (!Grid2D._0024hFb(BattleStaticVar.LastDragTouchGrid, p2))
		{
			BattleStaticVar.LastDragTouchGrid = p2;
			List<GridDecalData> dragCardGridDecal = BattleCardGameHelper.GetDragCardGridDecal(BattleStaticVar.ActiveTeamControllerId, BattleStaticVar.CurrentDragCard.CardInstanceId, p2, Grid2D.Null);
			Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragCardGridDecal, p2: true);
		}
	}

	private void ShowCardDetailUI(BattleCardInstanceInfo p1, bool p2, bool p3 = true)
	{
		BattleCardDetailInfoUIBase battleCardDetailInfoUIBase = null;
		switch (p1.CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
			battleCardDetailInfoUIBase = m_mainCtrl.m_battleCardCharInfoUI;
			break;
		case SouShenCardType.SouShenCardType_Monster:
			battleCardDetailInfoUIBase = m_mainCtrl.m_battleCardYokaiInfoUI;
			break;
		case SouShenCardType.SouShenCardType_Spell:
			battleCardDetailInfoUIBase = m_mainCtrl.m_battleCardSpellInfoUI;
			break;
		}
		if (battleCardDetailInfoUIBase == null)
		{
			return;
		}
		if (p3 && m_currentShowCardInstanceId == p1.CardInstanceId)
		{
			m_currentShowCardInstanceId = 0;
			return;
		}
		m_currentShowCardInstanceId = p1.CardInstanceId;
		if (!p2)
		{
			battleCardDetailInfoUIBase.RefreshUI(p1, p2: true);
		}
		else
		{
			bool p4 = BattleCardGameHelper.GetCurrentTouchPosition().x > (float)Screen.width / 2f;
			battleCardDetailInfoUIBase.RefreshUI(p1, p4);
		}
		PlayUIProcess(battleCardDetailInfoUIBase.ShowMainUI(p1: true));
	}

	private void OnSouShenTurnFinish()
	{
		bool flag = BattleCardGameHelper.PlayerHasCanMoveActorsInSouShen();
		bool flag2 = BattleCardGameHelper.CanPlayCardOrRefinerSkill();
		if (flag | flag2)
		{
			if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.SoushenTurnFinish))
			{
				string text = StringTableId.StringTableId_SouShenCanDoActionsTip2.GetString();
				string text2 = StringTableId.StringTableId_SouShenCanDoActionsTip.GetString();
				string text3 = StringTableId.StringTableId_SouShenCanDoActionsTip1.GetString();
				if (flag & flag2)
				{
					text2 = text2 + "\n\n" + text3;
				}
				else if (flag2)
				{
					text2 = text3;
				}
				text = text + "\n\n" + text2;
				m_turnFinashMessageBoxId = MessageBox.Show(text, ConfirmEndTurn, null, (bool p1) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SoushenTurnFinish, !p1);
				}, ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint));
			}
			else
			{
				ConfirmEndTurn();
			}
		}
		else
		{
			ConfirmEndTurn();
		}
	}

	private void ConfirmEndTurn()
	{
		BattleStaticVar.isPlayerTurnEnd = true;
		if (!GameStaticVar.playerContext.ManualActionCtxMakeEndTurn(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, BattleStaticVar.hostTeam._0024vHA(), out var p))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnPlayPutCardIntoHand(BattleSouShenCard p1, bool p2, Action p3)
	{
		m_mainCtrl.SwitchToPutHandToHandUI((bool flag) =>
		{
			if (p2)
			{
				m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(p1: true);
				Singleton<SouShenBattleClientManager>.Instance.AddCardToHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1._0024imA());
				PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayPutCardInHandProcess(p1), p2: true, (UIProcess uIProcess, bool flag2) =>
				{
					m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
					if (p3 != null)
					{
						p3();
					}
				});
			}
			else
			{
				m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
				Singleton<SouShenBattleClientManager>.Instance.AddCardToHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1._0024imA());
				PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardAppearProcess(p1), p2: true, (UIProcess uIProcess, bool flag2) =>
				{
					if (p3 != null)
					{
						p3();
					}
				});
			}
		});
	}

	private void OnPlayCardDiscard(BattleSouShenCard p1, Action p2)
	{
		m_mainCtrl.SwitchToPutHandToHandUI((bool flag) =>
		{
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(p1: true);
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDiscardProcess(new BattleCardInstanceInfo(p1._0024imA(), p1._0024hmA(), Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)), p2: true, (UIProcess uIProcess, bool flag2) =>
			{
				m_mainCtrl.m_battleCardGameHandUIController.m_discardCardUI.SetActiveSafely(p2: false);
				m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	private void OnRefinerSkillBtnClick()
	{
		if (!m_currentShowRefinerSkillUI)
		{
			m_currentShowRefinerSkillUI = true;
			m_mainCtrl.m_battleCardSpellInfoUI.RefreshRefinerSkill(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
			PlayUIProcess(m_mainCtrl.m_battleCardSpellInfoUI.ShowMainUI(p1: true));
		}
	}

	private void OnPlayerStartPlayCard(SouShenCardTargetData p1)
	{
		PlayerPlayCardInternal(p1.CardInstanceId, 0, p1.FirstTarget, p1.SecondTarget);
	}

	private void PlayerPlayCardInternal(int p1, int p2, Grid2D p3, Grid2D p4)
	{
		ControllerId activeHandCardControllerId = Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId;
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		BattleSouShenCard battleSouShenCard = mainBattle._0024BWC(activeHandCardControllerId, p1);
		if (battleSouShenCard != null && battleSouShenCard._0024NmA())
		{
			List<int> list = mainBattle._0024kWC(activeHandCardControllerId, battleSouShenCard);
			if (list.IsNullOrEmpty())
			{
				PlayerPlayCardInternalDirect(p1, p2, p3, p4);
				return;
			}
			SetCommonButtonState(BattleUILayoutEnum.CastSkill);
			BattleFirstHandUITask.StartTask((int num) =>
			{
				if (num != -1)
				{
					PlayerPlayCardInternalDirect(p1, num, p3, p4);
				}
			}, BattleFirstHandUITask.SelectType.CardSelect, list);
		}
		else
		{
			PlayerPlayCardInternalDirect(p1, p2, p3, p4);
		}
	}

	private void PlayerPlayCardInternalDirect(int p1, int p2, Grid2D p3, Grid2D p4)
	{
		BattleCardGameHelper.SetSkipNextActorActiveProcess(p1: true);
		if (!GameStaticVar.playerContext.ManualActionCtxMakePlayCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1, p2, p3, p4, out var p5))
		{
			TipWindowUITask.ShowTipWindow(p5, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnPlayerPlayedCard(BattleSouShenCard p1, Action p2)
	{
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDisappearProcess(p1._0024imA()), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			PlayerRightCardMoveToLeft(p1, p2);
		});
	}

	private void PlayerRightCardMoveToLeft(BattleSouShenCard p1, Action p2)
	{
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDummyDecreaseProcess(p1._0024imA()), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardFromHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1._0024imA());
			m_mainCtrl.m_battleCardGameHandUIController.RefreshUI();
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private void PlayerRightCardMoveToLeft(List<int> p1, Action p2)
	{
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDummyDecreaseProcess(p1), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardsFromHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private void OnPlayerRemoveCard(List<BattleSouShenCard> p1, SouShenCardRemoveSrcType p2, Action p3)
	{
		if (p2 == SouShenCardRemoveSrcType.None)
		{
			if (p3 != null)
			{
				p3();
			}
			return;
		}
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in p1)
		{
			if (item != null)
			{
				list.Add(item._0024imA());
			}
		}
		m_mainCtrl.SwitchToPutHandToHandUI((bool flag) =>
		{
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDisappearProcess(list, p2), p2: true, (UIProcess uIProcess, bool flag2) =>
			{
				PlayerRightCardMoveToLeft(list, p3);
			});
		});
	}

	private void OnPlayerRemoveFumeCardFromHand(List<BattleSouShenCard> p1, Action p2)
	{
	}

	private void RefreshFinishBtn()
	{
		m_mainCtrl.RefreshFinishBtnUIInSouShen();
	}

	private void OnCardInfoUIClose(BattleCardDetailInfoUIBase p1)
	{
		int cardInstanceId = ((p1.m_cardInstanceInfo != null) ? p1.m_cardInstanceInfo.CardInstanceId : 0);
		PlayUIProcess(p1.ShowMainUI(p1: false), p2: false, (UIProcess uIProcess, bool flag) =>
		{
			if (m_currentShowCardInstanceId == cardInstanceId)
			{
				m_currentShowCardInstanceId = 0;
			}
			if (m_currentShowRefinerSkillUI)
			{
				m_currentShowRefinerSkillUI = false;
			}
		});
	}

	private void OnPlayerCardCostManaUpdate(int p1, Action p2, bool p3)
	{
		int num = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1);
		List<BattleSouShenHandItemRootUI> handItemList = m_mainCtrl.m_battleCardGameHandUIController.m_handItemList;
		if (num < 0 || handItemList.Count <= num)
		{
			Debug.LogError($"cardInstanceId:{p1} 不在手牌中");
			if (p2 != null)
			{
				p2();
			}
			return;
		}
		BattleSouShenHandItemRootUI cardItemUI = handItemList.get_Item(num);
		if (p3)
		{
			cardItemUI.m_cardInstanceInfo.UpdateViewData();
			if (p2 != null)
			{
				p2();
			}
			return;
		}
		m_mainCtrl.SwitchToPutHandToHandUI((bool flag) =>
		{
			cardItemUI.m_cardInstanceInfo.UpdateViewData();
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardCostUpdateProcess(p1), p2: true, (UIProcess uIProcess, bool flag2) =>
			{
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	private void OnPlayerPutHandCardIntoLib(List<int> p1, Action p2)
	{
		m_mainCtrl.SwitchToPutHandToHandUI((bool flag) =>
		{
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(p1: true);
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayPutHandCardIntoLibProcess(p1), p2: true, (UIProcess uIProcess, bool flag2) =>
			{
				Singleton<SouShenBattleClientManager>.Instance.RemoveCardsFromHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1);
				m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
				Singleton<TimerManager>.Instance.Start(0.2f, () =>
				{
					if (p2 != null)
					{
						p2();
					}
				});
			});
		});
	}

	private void OnCardHistoryRefinerSkillItemClick(CardRecord p1)
	{
		if (p1 != null && !m_currentShowRefinerSkillUI)
		{
			m_currentShowRefinerSkillUI = true;
			m_mainCtrl.m_battleCardSpellInfoUI.RefreshRefinerSkill(p1.ControllerId);
			PlayUIProcess(m_mainCtrl.m_battleCardSpellInfoUI.ShowMainUI(p1: true));
		}
	}

	private void OnTeamFormationEnd(BattleTeamPlayer p1)
	{
	}

	private void OnReplaceHandCards(List<BattleSouShenCard> p1, List<BattleSouShenCard> p2, Action p3)
	{
		m_mainCtrl.SwitchToPutHandToHandUI((bool flag) =>
		{
			PlayRemoveHandCards(p1, () =>
			{
				PlayAddHandCards(p2, p3);
			});
		});
	}

	private void PlayRemoveHandCards(List<BattleSouShenCard> p1, Action p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			if (p2 != null)
			{
				p2();
			}
			return;
		}
		m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(p1: true);
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayRemoveHandCardsProcess(p1), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardsFromHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private void PlayAddHandCards(List<BattleSouShenCard> p1, Action p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			if (p2 != null)
			{
				p2();
			}
			return;
		}
		Singleton<SouShenBattleClientManager>.Instance.AddCardsToHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1);
		m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(p1: true);
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayAddHandCardsProcess(p1), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private void OnSouShenBattleStart()
	{
		if (BattleCardGameHelper.IsCardGame())
		{
			Singleton<SouShenBattleClientManager>.Instance.SetActiveHandCardController(BattleStaticVar.hostTeamControllerId);
			Singleton<SouShenBattleClientManager>.Instance.InitHandCardData();
			m_mainCtrl.ShowBattleCardUIMode(BattleCardUIMask.None, p2: true);
		}
	}

	private void OnSouShenReplayEnd()
	{
		if (BattleCardGameHelper.IsCardGame())
		{
			Singleton<SouShenBattleClientManager>.Instance.InitHandCardData();
		}
	}

	private void OnXiYouRelicBagBtnClick(UIControllerBase p1)
	{
		if (BattleHelper._0024DVb())
		{
			Debug.Log("OnXiYouRelicBagBtnClick");
			if (m_mainCtrl.m_xiyouRelicBagUI.m_closeSelfUIWhenClickOut.m_isOpen)
			{
				m_mainCtrl.m_xiyouRelicBagUI.m_closeSelfUIWhenClickOut.Close();
				return;
			}
			m_mainCtrl.m_xiyouRelicBagUI.RefreshUI();
			PlayUIProcess(m_mainCtrl.m_xiyouRelicBagUI.ShowMainUI(p1: true));
		}
	}

	private void OnXiYouRelicBagItemClick(XiyouRelicInfo p1)
	{
		Debug.Log($"OnXiYouRelicBagItemClick relicId:{p1.m_id}");
		GameObject gameObject = m_mainCtrl.m_xiyouRelicBagUI.m_tipsPanelDummy.gameObject;
		List<XiyouRelicInfo> p2 = BattleStaticVar.mainBattle._0024KWC().ToList();
		XiYouRelicTipUITask.StartUITask(m_currIntent, p1, gameObject, p2, (bool flag) =>
		{
			if (flag)
			{
				XiYouRelicTipUITask xiYouRelicTipUITask = UIManager.Instance.FindUITaskWithName(typeof(XiYouRelicTipUITask).Name) as XiYouRelicTipUITask;
				m_mainCtrl.m_xiyouRelicBagUI.m_closeSelfUIWhenClickOut.TryAddSelfObj(xiYouRelicTipUITask.m_mainCtrl.m_backButton.gameObject);
			}
		});
	}

	private void OnDamageToRefiner(Action p1)
	{
		m_mainCtrl.SwitchToPutHandToHandUI((bool flag) =>
		{
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayDamageToRefinerProcess(), p2: true, (UIProcess uIProcess, bool flag2) =>
			{
				if (p1 != null)
				{
					p1();
				}
			});
		});
	}
}
