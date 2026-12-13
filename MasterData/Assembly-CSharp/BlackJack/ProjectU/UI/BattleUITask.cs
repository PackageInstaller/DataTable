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

public class BattleUITask(string _1) : UITask(_1)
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
					if (hostTeamCanMoveActor.BattleActor._0024MjC())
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
					if (hostTeamCanMoveActor.BattleActor._0024MjC())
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

	public static void StartUITask(Action<bool> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleUITask).Name);
		m_instance = UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, null, _1) as BattleUITask;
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
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024jUd(ChatChannelType.Guild));
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		EventOnBattleWinConditionChange();
		UpdateLingHangSkillInfo();
	}

	protected override void RegisterPlayerContextEvents()
	{
		if (!m_registered)
		{
			m_registered = true;
			Singleton<EventManager>.Instance._0024qNb(EventID.BattleMessage_MainBattleStart, EventOnBattleStart);
			Singleton<EventManager>.Instance._0024qNb(EventID.BattleMessage_BattleTurnStarting, EventOnBattleTurnStarting);
			Singleton<EventManager>.Instance._0024QNb<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnd);
			Singleton<EventManager>.Instance._0024rNb<int, SkillTypeEnum>(EventID.SkillFunctionUISkillButtonClick, OnSkillButtonClick);
			Singleton<EventManager>.Instance._0024rNb<BattleActorInfo, ISkill>(EventID.FaBaoSkillFunctionUISkillButtonClick, OnFaBaoSkillButtonClick);
			Singleton<EventManager>.Instance._0024qNb(EventID.FaBaoSkillFunctionUIExpandButtonClick, OnFaBaoSkillFunctionExpandButtonClick);
			Singleton<EventManager>.Instance._0024qNb(EventID.SkillFunctionUIReturnButtonClick, OnSkillReturnButtonClick);
			Singleton<EventManager>.Instance._0024qNb(EventID.SkillFunctionUISkipButtonClick, OnStandbyButtonClick);
			Singleton<EventManager>.Instance._0024qNb(EventID.SkillFunctionUISkillPreCancelButtonClick, OnPreCancelButtonClick);
			Singleton<EventManager>.Instance._0024qNb(EventID.SkillFunctionUISkillCancleButtonClick, OnCancelButtonClick);
			Singleton<EventManager>.Instance._0024qNb(EventID.SkillFunctionUISkillConfirmButtonClick, OnConfirmButtonClick);
			Singleton<EventManager>.Instance._0024QNb<Vector2>(EventID.SceneCameraFingerOnClick, OnFingerClick);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.CombatFlow_OnMoveSectionBegin, EventOnMoveSectionBegin);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
			Singleton<EventManager>.Instance._0024QNb<bool>(EventID.CombatFlow_OnCombatBegin, EventOnCombatBegin);
			Singleton<EventManager>.Instance._0024rNb<List<int>, bool>(EventID.CombatFlow_OnCombatEnd, EventOnCombatEnd);
			Singleton<EventManager>.Instance._0024rNb<int, Grid2D>(EventID.CombatFlow_OnCastSkillBegin, EventOnCastSkillBegin);
			Singleton<EventManager>.Instance._0024qNb(EventID.CombatFlow_OnCastSkillEnd, EventOnCastSkillEnd);
			Singleton<EventManager>.Instance._0024qNb(EventID.CombatFlow_OnCombatEndByTargetDead, OnCombatEndByTargetDead);
			Singleton<EventManager>.Instance._0024qNb(EventID.CombatFlow_OnActionEnd, EventOnActorActionEnd);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.BattleEvent_ExtraAction, EventOnActorExtraAction);
			Singleton<EventManager>.Instance._0024rNb<bool, bool>(EventID.Battle_SetAutoState, EventOnSetAutoState);
			Singleton<EventManager>.Instance._0024QNb<CombatActorWrap>(EventID.CombatFlow_OnShowCombatUIPanel, EventOnShowCombatUIPane);
			Singleton<EventManager>.Instance._0024RNb<BattleActorInfo, BattleActorInfo, int>(EventID.CombatFlow_OnShowActorBattleInfo, EventOnShowActorBattleInfo);
			Singleton<EventManager>.Instance._0024sNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
			Singleton<EventManager>.Instance._0024RNb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
			Singleton<EventManager>.Instance._0024QNb<ControllerId>(EventID.BattleActorOperatingTimeOut, BattleActorOperatingTimeOut);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.BattleActorSelect, EventOnBattleActorSelect);
			Singleton<EventManager>.Instance._0024qNb(EventID.BattleWinConditionChange, EventOnBattleWinConditionChange);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.RemoveSceneActorBlood, EventOnRemoveSceneActorBlood);
			Singleton<EventManager>.Instance._0024QNb<ControllerId>(EventID.BattleMessage_OnStartTeamQuitVote, EventOnStartTeamQuitVote);
			Singleton<EventManager>.Instance._0024qNb(EventID.BattleManager_OnReplayingEnd, EventOnReplayingEnd);
			Singleton<EventManager>.Instance._0024qNb(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
			Singleton<EventManager>.Instance._0024qNb(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.CombatFlow_OnActorExtraActive, EventOnActorExtraActive);
			Singleton<EventManager>.Instance._0024QNb<BattleModeType>(EventID.Battle_BattleModeTypeChange, EventOnBattleModeTypeChange);
			Singleton<EventManager>.Instance._0024qNb(EventID.WithDrawTurnEnd, EventOnWithDrawEnd);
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
			UpdateBattleCommandTime(replay._0024ENb());
		}
	}

	protected override void UnregisterPlayerContextEvents()
	{
		if (m_registered)
		{
			m_registered = false;
			Singleton<EventManager>.Instance._0024SNb(EventID.BattleMessage_MainBattleStart, EventOnBattleStart);
			Singleton<EventManager>.Instance._0024SNb(EventID.BattleMessage_BattleTurnStarting, EventOnBattleTurnStarting);
			Singleton<EventManager>.Instance._0024tNb<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnd);
			Singleton<EventManager>.Instance._0024TNb<int, SkillTypeEnum>(EventID.SkillFunctionUISkillButtonClick, OnSkillButtonClick);
			Singleton<EventManager>.Instance._0024TNb<BattleActorInfo, ISkill>(EventID.FaBaoSkillFunctionUISkillButtonClick, OnFaBaoSkillButtonClick);
			Singleton<EventManager>.Instance._0024SNb(EventID.FaBaoSkillFunctionUIExpandButtonClick, OnFaBaoSkillFunctionExpandButtonClick);
			Singleton<EventManager>.Instance._0024SNb(EventID.SkillFunctionUIReturnButtonClick, OnSkillReturnButtonClick);
			Singleton<EventManager>.Instance._0024SNb(EventID.SkillFunctionUISkipButtonClick, OnStandbyButtonClick);
			Singleton<EventManager>.Instance._0024SNb(EventID.SkillFunctionUISkillPreCancelButtonClick, OnPreCancelButtonClick);
			Singleton<EventManager>.Instance._0024SNb(EventID.SkillFunctionUISkillCancleButtonClick, OnCancelButtonClick);
			Singleton<EventManager>.Instance._0024SNb(EventID.SkillFunctionUISkillConfirmButtonClick, OnConfirmButtonClick);
			Singleton<EventManager>.Instance._0024tNb<Vector2>(EventID.SceneCameraFingerOnClick, OnFingerClick);
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.CombatFlow_OnMoveSectionBegin, EventOnMoveSectionBegin);
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
			Singleton<EventManager>.Instance._0024tNb<bool>(EventID.CombatFlow_OnCombatBegin, EventOnCombatBegin);
			Singleton<EventManager>.Instance._0024TNb<List<int>, bool>(EventID.CombatFlow_OnCombatEnd, EventOnCombatEnd);
			Singleton<EventManager>.Instance._0024TNb<int, Grid2D>(EventID.CombatFlow_OnCastSkillBegin, EventOnCastSkillBegin);
			Singleton<EventManager>.Instance._0024SNb(EventID.CombatFlow_OnCastSkillEnd, EventOnCastSkillEnd);
			Singleton<EventManager>.Instance._0024SNb(EventID.CombatFlow_OnCombatEndByTargetDead, OnCombatEndByTargetDead);
			Singleton<EventManager>.Instance._0024SNb(EventID.CombatFlow_OnActionEnd, EventOnActorActionEnd);
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.BattleEvent_ExtraAction, EventOnActorExtraAction);
			Singleton<EventManager>.Instance._0024TNb<bool, bool>(EventID.Battle_SetAutoState, EventOnSetAutoState);
			Singleton<EventManager>.Instance._0024tNb<CombatActorWrap>(EventID.CombatFlow_OnShowCombatUIPanel, EventOnShowCombatUIPane);
			Singleton<EventManager>.Instance._0024uNb<BattleActorInfo, BattleActorInfo, int>(EventID.CombatFlow_OnShowActorBattleInfo, EventOnShowActorBattleInfo);
			Singleton<EventManager>.Instance._0024UNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
			Singleton<EventManager>.Instance._0024uNb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
			Singleton<EventManager>.Instance._0024tNb<ControllerId>(EventID.BattleActorOperatingTimeOut, BattleActorOperatingTimeOut);
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.BattleActorSelect, EventOnBattleActorSelect);
			Singleton<EventManager>.Instance._0024SNb(EventID.BattleWinConditionChange, EventOnBattleWinConditionChange);
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.RemoveSceneActorBlood, EventOnRemoveSceneActorBlood);
			Singleton<EventManager>.Instance._0024tNb<ControllerId>(EventID.BattleMessage_OnStartTeamQuitVote, EventOnStartTeamQuitVote);
			Singleton<EventManager>.Instance._0024SNb(EventID.BattleManager_OnReplayingEnd, EventOnReplayingEnd);
			Singleton<EventManager>.Instance._0024SNb(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
			Singleton<EventManager>.Instance._0024SNb(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.CombatFlow_OnActorExtraActive, EventOnActorExtraActive);
			Singleton<EventManager>.Instance._0024tNb<BattleModeType>(EventID.Battle_BattleModeTypeChange, EventOnBattleModeTypeChange);
			Singleton<EventManager>.Instance._0024SNb(EventID.WithDrawTurnEnd, EventOnWithDrawEnd);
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

	public void ShowOrHideFaBaoUI(bool _1)
	{
		if ((bool)m_mainCtrl.m_faBaoSkillFunctionUIController)
		{
			m_mainCtrl.m_faBaoSkillFunctionUIController.ShowOrCloseUI(_1, _1: true);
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

	private bool HideCombatInfo(int _1)
	{
		if (BattleStaticVar.CombatAniMode == 1 && _1 > 0)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo != null && configDataSkillInfo.IsFadeCamera == 2)
			{
				return BattleStaticVar.CombatSpeAniMode != 1;
			}
		}
		return BattleStaticVar.CombatAniMode != 1;
	}

	public void ShowPreBattleActorInfo(BattleActorInfo _1, BattleActorInfo _1, Action _1, Action _1, int _1, bool _1 = true)
	{
		BattleActorInfo battleActorInfo = _1._0024wTb(_1);
		ActorSkillBase actorSkillBase = _1._0024PTb(_1);
		BattleActorInfo battleActorInfo2 = _1._0024WTb(_1, actorSkillBase);
		bool hideCombatInfo = HideCombatInfo(_1);
		m_battleCombatUIController.UpdateAndShowInfo(_1, battleActorInfo, _1, battleActorInfo2, _1, () =>
		{
			if (hideCombatInfo)
			{
				m_battleCombatUIController.HideCombatInfo();
			}
			if (_1 != null)
			{
				_1();
			}
		}, () =>
		{
			m_mainCtrl.ShowActorInfoUI(Singleton<BattleModeHandler>.Instance.ActionActor);
			m_battleCombatUIController.HideCombatInfo();
			if (_1 != null)
			{
				_1();
			}
		}, _1);
		m_mainCtrl.ShowOrHideBossDamageNum(_1: false);
	}

	public void ClosePreBattleActorInfo(Action _1 = null)
	{
		m_battleCombatUIController.HideCombatInfo(_1);
	}

	public void StartWithdraw(bool _1)
	{
		m_mainCtrl.ShowOrHideContinueBattleButton(BattleHelper._0024LUb());
		BattleUIController mainCtrl = m_mainCtrl;
		bool flag = (Singleton<BattleManager>.Instance.IsActiveContinuousBattle = false);
		mainCtrl.UpdateContinueBattleState(flag);
		Singleton<BattleModeHandler>.Instance.SetUIState2Withdraw(null);
		if (m_withdrawUIController != null)
		{
			m_withdrawUIController.StartWithdraw(_1);
		}
	}

	public void ResetOnBattleEnd()
	{
		if (m_mainCtrl.IsAutoFight)
		{
			m_mainCtrl.OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, false, true);
		}
		m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(false, true);
		Singleton<BattleModeHandler>.Instance.Reset();
		EmotionUITask.StopEmotionUITask();
		SetCommonButtonState(BattleUILayoutEnum.None);
	}

	public void SetCommonButtonState(BattleUILayoutEnum _1, BattleActorInfo _1 = null)
	{
		m_mainCtrl.SetCommonButtonState(_1, _1);
	}

	public void ShowFacilityInfo(Grid2D _1)
	{
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1);
		if (battleGrid == null)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorFacilitie battleActorFacilitie = battleGrid._0024oH();
		if (battleActorFacilitie != null)
		{
			BattleSceneFacilitie sceneActor = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneFacilitie>(battleActorFacilitie._0024AFC());
			if (sceneActor != null && sceneActor.IsVisible)
			{
				list.Add(battleActorFacilitie);
			}
		}
		BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
		if (battleActorGroundBuf != null)
		{
			BattleSceneGBuf sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneGBuf>(battleActorGroundBuf._0024AFC());
			if (sceneActor2 != null && sceneActor2.IsVisible)
			{
				list.Add(battleActorGroundBuf);
			}
		}
		m_mainCtrl.ShowFacilitieInfo(list);
	}

	public void ShowCombatUIPanel(BattleActorInfo _1, BattleActorInfo _1, BattleActorInfo _1, int _1, Action _1)
	{
		m_battleCombatUIController.UpdateAndShowCombatInfo(_1, _1, _1, null, _1, _1);
	}

	public void ShowActorBattleInfo(BattleActorInfo _1, BattleActorInfo _1, int _1)
	{
		m_combatBloodUIController.ShowActorBattleInfo(_1, _1, _1);
	}

	public void ShowOrHideBattleUIPrefab(bool _1)
	{
		if (!_1)
		{
			BattleMenuUITask.StopUITask();
			PlayerSettingUITask.StopUITask();
			PlayerPushSettingUITask.StopUITask();
			ChatUITask.StopUITask();
			AchievementUITask.StopUITask();
			CrosswordAchievementUITask.StopUITask();
		}
		ShowOrHideBattleUI(_1);
	}

	public bool IsShow()
	{
		return m_isShow;
	}

	public void ShowOrHideBattleUI(bool _1, bool _1 = false)
	{
		m_isShow = _1;
		if (_1 && m_mainCtrl != null && m_isShow != m_mainCtrl.BattleUIActiveState)
		{
			m_mainCtrl.ShowOrHideBattleUI(m_isShow);
		}
	}

	public void SwitchToShowOrHideActorDetailInfo()
	{
		m_mainCtrl.SwitchToShowOrHideActorDetailInfo();
	}

	public void ShowOrHideFaBaoSkillFunctionUI(bool _1)
	{
		m_mainCtrl.ShowOrHideFaBaoSkillFunctionUI(_1);
	}

	public void ExpandOrShrinkFaBaoSkillFunctionUI(bool _1)
	{
		m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(_1, false, false);
	}

	public void UpdateMoraleInfo(int _1, int _1)
	{
		m_mainCtrl.UpdateMoraleInfo(_1, _1);
	}

	public void ChangeMoraleBar(int _1)
	{
		m_mainCtrl.ChangeMoraleBar(_1);
	}

	public void ShowRelicMissionUI(int _1, Action _1)
	{
		m_mainCtrl.ShowRelicMissionUI(_1, _1, _1: true);
		float num = 3f;
		if (m_mainCtrl.IsAutoFight)
		{
			num = 0.5f;
		}
		PostDelayTimeExecuteAction(() =>
		{
			m_mainCtrl.ShowRelicMissionUI(0, null, _1: false);
		}, num);
	}

	public void PlayCtriditionalStyleAni(ActionProcessGetKillExp _1, Action _1)
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.PlayCtriditionalExpAni(_1, _1);
		}
	}

	private void TurnFinishButtonOnClick(UIControllerBase _1)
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
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_TurnEnd);
		m_turnFinashMessageBoxId = MessageBox.Show(text, () =>
		{
			Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
			BattleStaticVar.isPlayerTurnEnd = true;
			BattleActorInfo actionActor = Singleton<BattleModeHandler>.Instance.ActionActor;
			if (actionActor != null && ControllerUtility.HasControllerPermission(actionActor) && actionActor.BattleActor._0024HFC() && actionActor._0024Ytb(SceneActorType.Character))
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

	private void ChatButtonOnClick(UIControllerBase _1)
	{
		if ((BattleHelper._0024NUb(_1: false) || BattleHelper._0024nUb()) && !Singleton<BattleManager>.Instance.isReportReplay)
		{
			EmotionUITask.StartEmotionUITaskInBattle(new Vector2(114f, 298f));
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby && !Singleton<BattleManager>.Instance.isReportReplay)
		{
			ChatNetHandlerWrapPVPLobby chatNetHandlerWrapPVPLobby = new ChatNetHandlerWrapPVPLobby(_1: true);
			ChatUITask.StartTask(ChatChannelType.Team, chatNetHandlerWrapPVPLobby);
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

	private void DangerRangeButtonOnClick(UIControllerBase _1)
	{
		Singleton<BattleModeHandler>.Instance.SwitchShowDangerRange();
	}

	private void AutoCombatButtonOnClick(UIControllerBase _1)
	{
		BattleAutoPlayType autoBattleType = BattleStaticVar.mainBattle._0024gdd().AutoBattleType;
		if (m_mainCtrl.IsAutoFight)
		{
			SetAutoCombat(false, false);
			return;
		}
		switch (autoBattleType)
		{
		case BattleAutoPlayType.BattleAutoPlayType_Normal:
			SetAutoCombat(true, false);
			break;
		case BattleAutoPlayType.BattleAutoPlayType_TipsTrasureBox:
			if (BattleStaticVar.hasShowNotRecomendAutoBattleTips || !BattleStaticVar.mainBattle._0024iXA().Any())
			{
				SetAutoCombat(true, false);
			}
			else
			{
				AutoBattleNotRecommendMsgBoxUITask.StartUITask(m_currIntent, autoBattleType);
			}
			break;
		default:
			if (BattleStaticVar.hasShowNotRecomendAutoBattleTips)
			{
				SetAutoCombat(true, false);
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

	private void SetAutoCombat(bool _1, bool _1 = false)
	{
		if (_1 && m_mainCtrl.IsAutoFight == _1)
		{
			return;
		}
		if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_FightAuto, out var _))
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
			if (isAutoFight && Singleton<BattleManager>.Instance.mainBattle._0024iCd())
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaAutoBattleCannotCancel);
			}
			else if (BattleHelper._0024MUb() && !isAutoFight)
			{
				m_autoBattleMessageBoxId = MessageBox.Show(StringTableId.StringTableId_AutoBattleSecondConfirmTips, () =>
				{
					OnSetAutoCombat(_1);
				}, null);
			}
			else
			{
				OnSetAutoCombat(_1);
			}
		}
	}

	private void OnSetAutoCombat(bool _1)
	{
		Singleton<BattleModeHandler>.Instance.SetUIState2Default();
		m_mainCtrl.OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, _1);
		if (_1 && BattleHelper._0024LUb())
		{
			m_mainCtrl.ShowOrHideContinueBattleButton(_1: true);
			return;
		}
		Singleton<BattleManager>.Instance.IsActiveContinuousBattle = false;
		m_mainCtrl.ShowOrHideContinueBattleButton(_1: false);
		m_mainCtrl.UpdateContinueBattleState(_1: false);
	}

	private void AnimationSwitchButtonOnClick(UIControllerBase _1)
	{
		if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_SkipAnimation, out var _))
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

	private void AnimationSpeedButtonOnClick(UIControllerBase _1)
	{
		if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_TwoTimesSpeed, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_TwoTimesSpeed);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_OldRegionTeam)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BattleType_OldRegionTeam);
		}
		else
		{
			m_mainCtrl.UpdateBattleSpeed(true, false);
		}
	}

	private void SmartFocusButtonOnClick(UIControllerBase _1)
	{
		Singleton<BattleModeHandler>.Instance.SmartFocusButtonClick(m_hostTeamCanMoveActors);
	}

	private void MenuButtonOnClick(UIControllerBase _1)
	{
		BattleMenuUITask.Show();
	}

	private void PlacementButtonClick(UIControllerBase _1)
	{
		BattlePlacementUITask.StartTask();
	}

	private void OnDanmuButtonClick(UIControllerBase _1)
	{
		if (!BattleHelper._0024jUb())
		{
			m_mainCtrl.UpdateDanmuUIState(false, false);
			return;
		}
		bool flag = BattleHelper._0024JUb();
		flag = !flag;
		BattleHelper._0024kUb(flag);
		m_mainCtrl.UpdateDanmuUIState(_1: true, flag);
		if (flag)
		{
			m_battleDanmuUIController.ShowCurTurnDanmaku(Singleton<BattleManager>.Instance.mainBattle._0024izC() + 1);
		}
		else
		{
			m_battleDanmuUIController.CloseDanmaku();
		}
	}

	private void OnDanmuSendButtonClick(UIControllerBase _1)
	{
		string danmuInputFieldValue = m_mainCtrl.GetDanmuInputFieldValue();
		if (string.IsNullOrEmpty(danmuInputFieldValue))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CannotSendEmptyDanmakuTip);
			return;
		}
		if (BattleHelper._0024KUb())
		{
			DanmakuEntry danmakuEntry = new DanmakuEntry
			{
				Content = Singleton<SensitiveWordManager>.Instance._0024Ldb("", danmuInputFieldValue),
				UserId = m_playerContext.GamePlayer._0024ojD()
			};
			ShowOneDanmaku(danmakuEntry);
			m_mainCtrl.CloseDanmuInputFieldPanel();
			return;
		}
		PostDanmakuEntry postDanmakuEntry = new PostDanmakuEntry
		{
			Content = danmuInputFieldValue,
			Turn = Singleton<BattleManager>.Instance.mainBattle._0024izC() + 1
		};
		if (BattleReportWallUtil.IsShowCurReportDanmoku)
		{
			StartPostBattleReportWallDanmuReqNetTask(postDanmakuEntry);
		}
		else
		{
			StartPosttDanmuReqNetTask(postDanmakuEntry);
		}
	}

	private void OnStrategyBtnClick(UIControllerBase _1)
	{
		BattleStrategyUITask.StartUITask();
	}

	private void OnXunZiBtnClick(UIControllerBase _1)
	{
		CrosswordAchievementUITask.StartUITask(BattleStaticVar.mainBattle._0024gdd());
	}

	private void OnSkipBattleButtonClick(UIControllerBase _1)
	{
		Singleton<BattleManager>.Instance.SkipLogic();
	}

	private void OnWithdrawButtonClick(UIControllerBase _1)
	{
		if (m_isClickedWithdrawButtonWait4Execute)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WaitActionEndUseWithdrawButton);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_Regret, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Regret);
			return;
		}
		SetAutoCombat(false, true);
		m_isClickedWithdrawButtonWait4Execute = true;
		Singleton<BattleManager>.Instance.AddEndClip(CallbackProcessClip.Create(OnWithdraw));
	}

	private void OnContinueBattleButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl.IsAutoFight)
		{
			Singleton<BattleManager>.Instance.IsActiveContinuousBattle = !Singleton<BattleManager>.Instance.IsActiveContinuousBattle;
			m_mainCtrl.UpdateContinueBattleState(Singleton<BattleManager>.Instance.IsActiveContinuousBattle);
		}
	}

	private void OnGridBorderButtonClick(UIControllerBase _1)
	{
		m_isShowGridBorderLine = !m_isShowGridBorderLine;
		Singleton<BattleSceneGridManager>.Instance.ShowOrHideGridBorderLine(m_isShowGridBorderLine);
		m_mainCtrl.UpdateGridBorderButtonUIState(m_isShowGridBorderLine);
	}

	private void OnBeastBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnBeastBtnClick");
		if (!Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou() || m_mainCtrl.IsAutoFight)
		{
			return;
		}
		try
		{
			int huanShouId = Singleton<BattleManager>.Instance.mainBattle._0024CyC(BattleStaticVar.hostTeamControllerId).HuanShouId;
			if (!Singleton<BattleManager>.Instance.mainBattle._0024kzC(BattleStaticVar.hostTeamControllerId, huanShouId, out var _2))
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
				return;
			}
			IEnumerable<BattleGrid> enumerable = Singleton<BattleManager>.Instance.mainBattle._0024lzC(BattleStaticVar.hostTeamControllerId, huanShouId);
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

	private void OnBeastBtnLongPressBegin(UIControllerBase _1)
	{
		Debug.Log("OnBeastBtnLongPressBegin");
		if (Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou() && !m_mainCtrl.IsAutoFight && !m_mainCtrl.IsBeastPreviewUIOpen())
		{
			m_mainCtrl.ShowOrHideBeastPreviewUI(true, false);
		}
	}

	private void OnResetBattleClick(UIControllerBase _1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview)
		{
			Singleton<BattleManager>.Instance.ResetBattle(() =>
			{
				Singleton<BattleManager>.Instance.RestartBattle(_1: true);
			});
		}
	}

	private void OnBeastInfoUIBgBtnClick()
	{
		Debug.Log("OnBeastInfoUIBgBtnClick");
		if (Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou() && m_mainCtrl.IsBeastPreviewUIOpen())
		{
			m_mainCtrl.ShowOrHideBeastPreviewUI(false, false);
		}
	}

	private void OnCouponClick(UIControllerBase _1)
	{
		Singleton<BattleManager>.Instance.OnUseWorldRiftTicket();
	}

	private void OnRelicMissionClick(UIControllerBase _1)
	{
		int num = GameStaticVar.gamePlayer._0024FZd();
		int num2 = GameStaticVar.gamePlayer._0024gZd();
		RelicBattleLevelInfo levelInfo = RelicBattleMainUtil.GetLevelInfo(num, num2);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num2);
		RelicBattleMissionUITask.StartTask(levelInfo, configDataRelicBattleLevelInfo);
	}

	private void OnWithdraw()
	{
		m_isClickedWithdrawButtonWait4Execute = false;
		if (BattleStaticVar.isCutsceneExcuting)
		{
			return;
		}
		SetAutoCombat(false, true);
		if (!Singleton<WithdrawLocalHandler>.Instance.CanWithdraw())
		{
			if (!m_playerContext.GamePlayer._0024AZD(m_mouthCardId))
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
			m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(false, false, false);
			StartWithdraw(_1: true);
		}
	}

	private void OnPreTurnButtonClicked(UIControllerBase _1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("PreTurn");
			if (Singleton<BattleWithdrawManager>.Instance.PreTurn(_1: true))
			{
				LogWithdrawPost();
				ForcesSelectLast();
				m_withdrawUIController.UpdateActionNumText();
				m_withdrawUIController.UpdateBtnState();
			}
		}
	}

	private void OnNextTurnButtonClicked(UIControllerBase _1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("NextTurn");
			if (Singleton<BattleWithdrawManager>.Instance.NextTurn(_1: true))
			{
				LogWithdrawPost();
				ForcesSelectLast();
				m_withdrawUIController.UpdateActionNumText();
				m_withdrawUIController.UpdateBtnState();
			}
		}
	}

	private void OnPreStepButtonClicked(UIControllerBase _1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("PreStep");
			if (Singleton<BattleWithdrawManager>.Instance.PreStep(_1: true))
			{
				LogWithdrawPost();
				ForcesSelectLast();
				m_withdrawUIController.UpdateActionNumText();
				m_withdrawUIController.UpdateBtnState();
				EventOnBattleWinConditionChange();
			}
		}
	}

	private void OnNextStepButtonClicked(UIControllerBase _1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("NextStep");
			if (Singleton<BattleWithdrawManager>.Instance.NextStep(_1: true))
			{
				LogWithdrawPost();
				ForcesSelectLast();
				m_withdrawUIController.UpdateActionNumText();
				m_withdrawUIController.UpdateBtnState();
				EventOnBattleWinConditionChange();
			}
		}
	}

	private void OnCancelButtonClicked(UIControllerBase _1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isBattleBusy)
		{
			LogWithdrawPre("Cancel");
			Singleton<BattleWithdrawManager>.Instance.ResetStep(_1: true);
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

	private void OnConfirmButtonClicked(UIControllerBase _1)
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
		if (BattleStaticVar.curTurnNum < maxTurnIndex + 1 && BattleHelper._0024WUb())
		{
			MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.DeleteRangeTurn(BattleStaticVar.curTurnNum + 1, maxTurnIndex + 1);
		}
	}

	private void LogWithdrawPre(string _1)
	{
		int num = Singleton<BattleWithdrawManager>.Instance.GetCurTurnIndex() + 1;
		int num2 = Singleton<BattleWithdrawManager>.Instance.GetMaxTurnIndex() + 1;
		int curCmdIndex = Singleton<BattleWithdrawManager>.Instance.GetCurCmdIndex();
		int maxCmdIndex = Singleton<BattleWithdrawManager>.Instance.GetMaxCmdIndex();
		Debug.Log($"[BattleAction]悔棋开始，从{num}/{num2}回合，第{curCmdIndex}/{maxCmdIndex}步，执行{_1}");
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

	private void OnWithDrawChooseTurnBtnClick(UIControllerBase _1)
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
		m_withdrawUIController.m_withdrawSnapShotUI.CenterOnItem(showTunIndex, _1: true);
		PlayUIProcess(m_withdrawUIController.ShowSnapShotUI(_1: true), _1: true, delegate
		{
			m_withdrawUIController.m_withdrawSnapShotUI.OnPanelOpen(showTunIndex);
		});
	}

	private void OnWithDrawSnapShotBackBtn(UIControllerBase _1)
	{
		Debug.Log("OnWithDrawSnapShotBackBtn");
		PlayUIProcess(m_withdrawUIController.ShowSnapShotUI(_1: false));
	}

	private void OnWithDrawSnapShotConfirmBtn(UIControllerBase _1)
	{
		Debug.Log("OnWithDrawSnapShotConfirmBtn");
		int selectedTurnIndex = m_withdrawUIController.m_withdrawSnapShotUI.m_selectedTurnIndex;
		Singleton<BattleWithdrawManager>.Instance.WithdrawToTargetTurn(selectedTurnIndex, _1: true);
		m_withdrawUIController.UpdateBtnState();
		PlayUIProcess(m_withdrawUIController.ShowSnapShotUI(_1: false));
		PlayUIProcess(m_withdrawUIController.m_withdrawSnapShotUI.ShowMainUI(_1: false));
	}

	private void EventOnBattleStart()
	{
		m_isClickedWithdrawButtonWait4Execute = false;
		m_mainCtrl.Reset();
		m_mainCtrl.HideBossSkillWarningTip(0, _1: true);
		if (Singleton<BattleWithdrawManager>.HasInstance && Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			return;
		}
		ShowOrHideBattleUI(true, false);
		m_mainCtrl.UpdateWeatherSkill(null);
		m_mainCtrl.UpdateEnclosureSkill(null);
		m_mainCtrl.UpdateButtonDefaultState();
		m_mainCtrl.UpdateWithdrawNumText();
		m_mainCtrl.UpdateFaBaoSkillFunctionInfo(_1: true);
		Singleton<BattleModeHandler>.Instance.Reset();
		EventOnBattleWinConditionChange();
		UpdateLingHangSkillInfo();
		m_mainCtrl.UpdateBattleTeamInfo();
		m_isShowGridBorderLine = false;
		Singleton<BattleSceneGridManager>.Instance.ShowOrHideGridBorderLine(m_isShowGridBorderLine);
		m_mainCtrl.ShowOrHideGridBorderButton(BattleHelper._0024NUb() || BattleHelper._0024nUb());
		UpdateGuildAttackInfo();
		OnSouShenBattleStart();
		m_mainCtrl.InitBossBasicInfo();
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_AbysslChallenge:
		{
			int num5 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
			IGamePlayer gamePlayer = m_playerContext.GamePlayer;
			int num6 = gamePlayer._0024jJd()[0];
			AbysslChallengeLevel abysslChallengeLevel = gamePlayer._0024RFD<AbysslChallengeLevel>(num6);
			m_mainCtrl.InitBossDamageNum(num5, abysslChallengeLevel);
			break;
		}
		case BattleType.BattleType_AbysslChallengeNewHard:
			if (!BattleHelper._0024ZUb())
			{
				int num4 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
				m_mainCtrl.InitBossDamageNum(num4, null);
			}
			else
			{
				m_mainCtrl.DisableBossDamageNum();
			}
			break;
		case BattleType.BattleType_SouShenBoss:
		case BattleType.BattleType_XiyouBoss:
		{
			int num2 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(num2, null);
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
			int num7 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(num7, null);
			break;
		}
		case BattleType.BattleType_BossChallenge:
		{
			if (!BattleHelper._0024Evb())
			{
				m_mainCtrl.DisableBossDamageNum();
				break;
			}
			int num3 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(num3, null);
			break;
		}
		case BattleType.BattleType_SixXuanXu:
			if (SixXuanXuUtil.IsChallengeBattle())
			{
				int num = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
				m_mainCtrl.InitBossDamageNum(num, null);
			}
			break;
		default:
			m_mainCtrl.DisableBossDamageNum();
			break;
		}
	}

	private void EventOnBattleTurnStarting()
	{
		if (Singleton<BattleManager>.Instance.mainBattle._0024izC() == 0)
		{
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		}
	}

	private void EventOnBattleEnd(BattleResultDataCollection _1)
	{
		EmotionUITask.StopEmotionUITask();
		m_withdrawUIController.SetActiveSafely(_1: false);
		Singleton<BattleModeHandler>.Instance.SetUIState2Default();
	}

	private void OnSkillButtonClick(int _1, SkillTypeEnum _1)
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
		if (ConfigDataLoader.Instance.IsHomologySkillParentId(_1))
		{
			Singleton<BattleModeHandler>.Instance.SetParentSkillId(_1);
			m_mainCtrl.SetCommonButtonState(BattleUILayoutEnum.Actor_Skill, actionActor);
		}
		else
		{
			if (!actionActor._0024MTb(_1, out var _))
			{
				return;
			}
			ActorSkillBase actorSkillBase = actionActor._0024PTb(_1);
			if (actorSkillBase == null || actorSkillBase._0024YsC() > 0)
			{
				Debug.LogError("skill is null skillConfig is null or skill is cding");
				return;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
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

	private void OnFaBaoSkillButtonClick(BattleActorInfo _1, ISkill _1)
	{
		if (!Singleton<BattleManager>.Instance.isBusy && IsValid && _1 != null && _1 != null)
		{
			Singleton<BattleModeHandler>.Instance.ActionActor = _1;
			int num = _1._0024XsC();
			ActorSkillBase actorSkillBase = _1 as ActorSkillBase;
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(num).GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf)
			{
				Singleton<BattleModeHandler>.Instance.SetCastSkillInfo(actorSkillBase);
				Singleton<BattleModeHandler>.Instance.SetUIState2ConfirmSkill(_1.RawLocation);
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

	private void OnFingerClick(Vector2 _1)
	{
		if (IsValid)
		{
			Singleton<BattleModeHandler>.Instance.OnFingerClick(_1);
		}
	}

	private void EventOnMoveSectionBegin(int _1)
	{
		if (IsValid)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
			if (actor == null)
			{
				Debug.LogError($"EventOnMoveSectionBegin {_1} actorId is not Exist");
			}
			else if (actor._0024xtb() || Singleton<BattleManager>.Instance.mainBattle._0024iCd() || !ControllerUtility.HasControllerPermission(actor))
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

	private void EventOnMoveSectionEnd(int _1)
	{
		if (!IsValid)
		{
			return;
		}
		Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
		BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1) as BattleSceneActor;
		if (actor == null || battleSceneActor == null)
		{
			Debug.LogError("in EventOnMoveSectionEnd, actorInfo or sceneActor is null! ");
			return;
		}
		if (Grid2D._0024bfb(actor.Location, actor.RawLocation))
		{
			Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(actor.Location, GridEffectType.Active);
			Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		}
		if (!battleSceneActor.IsCancelMoveAction && Grid2D._0024bfb(Singleton<BattleModeHandler>.Instance.TargetGrid, actor.RawLocation) && EventOnMoveEnd != null)
		{
			EventOnMoveEnd();
			EventOnMoveEnd = null;
		}
	}

	private void EventOnCombatBegin(bool _1)
	{
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictLockActorEffect(_1: false);
		MessageBox.Close(m_turnFinashMessageBoxId);
		EmotionUITask.StopEmotionUITask();
		if (!CheckIsInBattle())
		{
			return;
		}
		FinishActorActionRemainTimingForPeakArea();
		Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(false);
		Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
		if (_1)
		{
			SetCommonButtonState(BattleUILayoutEnum.None);
			if (!BattleStaticVar.isCutsceneExcuting)
			{
				ShowOrHideBattleUI(false, false);
			}
		}
		else
		{
			SetCommonButtonState(BattleUILayoutEnum.CastSkill);
			if (!BattleStaticVar.isCutsceneExcuting)
			{
				ShowOrHideBattleUI(true, false);
			}
		}
	}

	private void EventOnWithDrawEnd()
	{
		UpdateSmartFocusButtonInfo();
		m_mainCtrl.UpdateCtriditionStyleTotalScore();
		UpdateLingHangSkillInfo();
	}

	private void EventOnCombatEnd(List<int> _1, bool _1)
	{
		Singleton<BattlePredictManager>.Instance.ShowOrHidePredictLockActorEffect(_1: true);
		if (CheckIsInBattle())
		{
			m_combatBloodUIController.HideUIPanel();
			m_battleCombatUIController.HideCombatInfo();
			if (!BattleStaticVar.isCutsceneExcuting)
			{
				ShowOrHideBattleUI(true, false);
			}
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
			UpdateSmartFocusButtonInfo();
			if (_1)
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

	private void EventOnCastSkillBegin(int _1, Grid2D _1)
	{
		EmotionUITask.StopEmotionUITask();
		if (CheckIsInBattle())
		{
			FinishActorActionRemainTimingForPeakArea();
			Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
			Singleton<BattleModeHandler>.Instance.ResumeActorMaterial2Default();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
			SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor(_1, ActorType.Actor);
			if ((sceneActor != null && sceneActor.IsVisible) || (sceneActor2 != null && sceneActor2.IsVisible))
			{
				bool flag = sceneActor != null && sceneActor2 != null && TeamUtility.IsSameTeam(sceneActor.ActorId, sceneActor2.ActorId);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(_1, flag ? GridEffectType.SkillCureRange : GridEffectType.Attackable);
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
			m_mainCtrl.UpdateFaBaoSkillFunctionInfo(_1: false);
			m_mainCtrl.UpdateCtriditionStyleTotalScore();
		}
	}

	private void EventOnActorExtraAction(int _1)
	{
		UpdateSmartFocusButtonInfo();
	}

	private void EventOnSetAutoState(bool _1, bool _1)
	{
		SetAutoCombat(_1, _1);
	}

	private void EventOnShowCombatUIPane(CombatActorWrap _1)
	{
		if (!CheckIsInBattle())
		{
			if (_1.onEnd != null)
			{
				_1.onEnd();
			}
		}
		else
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1.attackerId);
			BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(_1.cooperateAttackerId);
			BattleActorInfo actor3 = BattleActorInfoManager.Instance.GetActor(_1.hitterId);
			ShowCombatUIPanel(actor, actor2, actor3, _1.skillId, _1.onEnd);
		}
	}

	private void EventOnShowActorBattleInfo(BattleActorInfo _1, BattleActorInfo _1, int _1)
	{
		if (CheckIsInBattle())
		{
			ShowActorBattleInfo(_1, _1, _1);
		}
	}

	private void EventOnCampActionStarting(BattleCamp _1, bool _1, bool _1, Action _1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			return;
		}
		if ((BattleHelper._0024jUb() && BattleHelper._0024JUb()) & _1)
		{
			if (!BattleHelper._0024KUb() && BattleStaticVar.curTurnNum == 1 && !BattleReportWallUtil.IsShowCurReportDanmoku)
			{
				StartGetDanmuReqNetTask();
			}
			else
			{
				ShowCurTurnDanmaku(BattleStaticVar.curTurnNum);
			}
		}
		m_mainCtrl.UpdateWeatherSkill(Singleton<BattleManager>.Instance.mainBattle._0024Vdd());
		m_mainCtrl.UpdateEnclosureSkill(Singleton<BattleManager>.Instance.mainBattle._0024Wdd());
		Singleton<BattleModeHandler>.Instance.ActionEnd(_1: false);
		Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		m_mainCtrl.ShowOrHideFaBaoSkillFunctionUI(_1 == BattleStaticVar.hostTeamCamp, false, false);
		SetCommonButtonState(BattleUILayoutEnum.None);
	}

	private void BattleTeamActiving(BattleTeamBase _1, bool _1, Action _1)
	{
		if (!CheckIsInBattle())
		{
			return;
		}
		UpdateSmartFocusButtonInfo();
		if (!_1)
		{
			Singleton<BattleModeHandler>.Instance.Reset();
			if (BattleCardGameHelper.IsCardGame() && BattleStaticVar.ActiveTeamControllerId == BattleStaticVar.hostTeamControllerId)
			{
				BattleCardGameHelper.SetSkipNextActorActiveProcess(_1: true);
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
		if (CheckIsInBattle() && BattleStaticVar.isInMainBattleState && BattleHelper._0024nUb())
		{
			m_timingFlag = true;
			m_timeOutFireEventFlag = true;
			if (m_lastExecuteTime > 0)
			{
				m_battleActionTime = (float)(new DateTime(m_lastExecuteTime).AddMilliseconds(m_lastNextTurnEndTime) - m_playerContext.GetCurrServerTime()).TotalSeconds;
			}
			else
			{
				m_battleActionTime = (float)(BattleBase._0024IYC() - m_playerContext.GetCurrServerTime()).TotalSeconds;
			}
			m_mainCtrl.StartActorActionRemainTiming(BattleStaticVar.ActiveTeamControllerId);
			m_mainCtrl.UpdateActorActionRemainTime(m_battleActionTime, 0f, BattleStaticVar.ActiveTeamControllerId);
		}
	}

	private void BattleActorOperatingTimeOut(ControllerId _1)
	{
		if (_1 != BattleStaticVar.hostTeamControllerId || !ControllerUtility.HasControllerPermission(_1))
		{
			return;
		}
		if (m_timeOut2ActorWaitOperation && (BattleHelper._0024NUb() || BattleHelper._0024nUb()))
		{
			if (BattleHelper._0024NUb())
			{
				m_timeOut2ActorWaitOperation = false;
				BattleActorInfo battleActorInfo = Singleton<BattleModeHandler>.Instance.ActionActor;
				if (IsHaveForceActionActor)
				{
					battleActorInfo = ForceActionActor;
				}
				else if (battleActorInfo == null || !battleActorInfo._0024Vtb() || !ControllerUtility.HasControllerPermission(battleActorInfo))
				{
					UpdateSmartFocusButtonInfo();
					if (m_hostTeamCanMoveActors.Count > 0)
					{
						battleActorInfo = m_hostTeamCanMoveActors.get_Item(0);
					}
				}
				ActorActionEnd(battleActorInfo, _1: true);
			}
			else if (BattleHelper._0024nUb())
			{
				ConfirmEndTurn();
			}
		}
		else
		{
			Singleton<BattleModeHandler>.Instance.ActionEnd();
			m_mainCtrl.OnAutoBattleStateChange(BattleStaticVar.hostTeamControllerId, true, false);
			if (m_autoBattleMessageBoxId != 0)
			{
				MessageBox.Close(m_autoBattleMessageBoxId);
				m_autoBattleMessageBoxId = 0;
			}
		}
	}

	private void RedPointOfChatMessage(ChatChannelType _1, ChatInfo _1)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
			if (_1.m_playerInfo.UserId != m_playerContext.GamePlayer._0024ojD())
			{
				Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
			}
			break;
		case ChatChannelType.Guild:
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024jUd(ChatChannelType.Guild));
			break;
		}
	}

	private bool OnBuyStoreItemCallBack(int _1)
	{
		GameDoPay.GiftStoreBuyReq(ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(m_giftStoreItemInfo), _1);
		return true;
	}

	private void OnBuyStoreItemSuccess()
	{
		m_mainCtrl.UpdateWithdrawNumText();
	}

	private void EventOnGiftStoreItemBuyAck(int _1, int _1, string _1, long _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			OnBuyStoreItemSuccess();
		}
	}

	private void EventOnVoucherRechargeAck(int _1, string _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			TipWindowUITask.ShowTipWindow(_1);
		}
		else
		{
			OnBuyStoreItemSuccess();
		}
	}

	private void EventOnBattleCommandNtf(IEnumerable<IBattleCommand> _1)
	{
		m_isGameSessionReconnecting = false;
		UpdateBattleCommandTime(_1);
	}

	private void UpdateBattleCommandTime(IEnumerable<IBattleCommand> _1)
	{
		if (_1 == null)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (IBattleCommand item in _1)
		{
			BattleCommandType battleCommandType = item._0024pHd();
			IRawBattleCommand rawBattleCommand = item._0024PHd();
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

	private void EventOnGameSessionSyncAck(int _1)
	{
		if (_1 == 0)
		{
			m_isGameSessionReconnecting = true;
			UpdateForReconnect();
		}
	}

	private void EventOnGiftStoreBuyItemNtf(string _1)
	{
		OnBuyStoreItemSuccess();
	}

	private void EventOnBattleActorSelect(int _1)
	{
		if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			SetCommonButtonState(BattleUILayoutEnum.BasicCommonButton);
		}
		else if (BattleHelper._0024MUb() && !BattleHelper._0024nUb())
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
			if (actor == null)
			{
				return;
			}
			m_timingFlag = true;
			m_timeOutFireEventFlag = true;
			if (m_lastExecuteTime > 0)
			{
				TimeSpan timeSpan = m_playerContext.GetCurrServerTime() - new DateTime(m_lastExecuteTime);
				m_battleActionTime = (float)BattleBase._0024SXA() / 1000f - (float)timeSpan.TotalSeconds;
			}
			else
			{
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaFirstTurnExtraTime);
				m_battleActionTime = (float)BattleBase._0024SXA() / 1000f + (float)configDataConfigableConstInt;
				if (m_formationConfirmTime > 0)
				{
					m_battleActionTime -= (float)(m_playerContext.GetCurrServerTime() - new DateTime(m_formationConfirmTime)).TotalSeconds;
				}
			}
			if (BattleHelper._0024NUb(_1: false) && !m_isGameSessionReconnecting)
			{
				int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 2;
				if (m_battleActionTime < (float)num)
				{
					m_battleActionTime = num;
				}
			}
			m_oneSecond = 0f;
			float num2 = (float)BattleBase._0024OXA(BattleStaticVar.ActiveTeamControllerId) / 1000f;
			m_mainCtrl.StartActorActionRemainTiming(actor.ControllerId);
			m_mainCtrl.UpdateActorActionRemainTime(m_battleActionTime, num2, BattleStaticVar.ActiveTeamControllerId);
		}
		else if (!BattleStaticVar.isPlayerTurnEnd)
		{
			m_mainCtrl.UpdateFaBaoSkillFunctionInfo(_1: false);
			m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(false, false, false);
		}
	}

	private void TickPlayerTimeText(float _1)
	{
		float num = (float)(int)BattleBase._0024OXA(BattleStaticVar.ActiveTeamControllerId) / 1000f;
		if (m_battleActionTime + num > 0f)
		{
			m_oneSecond += _1;
			if (m_oneSecond > 1f)
			{
				m_oneSecond--;
				m_battleActionTime--;
				m_mainCtrl.UpdateActorActionRemainTime(m_battleActionTime, num, BattleStaticVar.ActiveTeamControllerId);
			}
		}
		else if (m_timeOutFireEventFlag && BattleStaticVar.activeTeam != null)
		{
			BattleActorOperatingTimeOut(BattleStaticVar.activeTeam._0024oHA());
			m_timingFlag = false;
			m_battleActionTime = 0f;
		}
	}

	private void EventOnBattleWinConditionChange()
	{
		string text = string.Empty;
		IBattleCompReferee battleCompReferee = Singleton<BattleManager>.Instance.mainBattle._0024UCd();
		if (battleCompReferee != null)
		{
			if (BattleHelper._0024MUb())
			{
				text = battleCompReferee._0024Pad();
			}
			else
			{
				text = (TeamUtility.IsFriendTeamType(BattleTeamType.TeamA) ? battleCompReferee._0024Pad() : battleCompReferee._0024Qad());
			}
		}
		m_mainCtrl.UpdateConditionValue(text);
	}

	public void EventOnStartTeamQuitVote(ControllerId _1)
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
			if (BattleBase._0024Oed())
			{
				TeamQuitVoteInfo teamQuitVoteInfo = BattleBase._0024ped();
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
			Singleton<EventManager>.Instance._0024vNb(EventID.BattleWinConditionChange);
		}
		m_mainCtrl.UpdateWeatherSkill(Singleton<BattleManager>.Instance.mainBattle._0024Vdd());
		m_mainCtrl.UpdateEnclosureSkill(Singleton<BattleManager>.Instance.mainBattle._0024Wdd());
		m_mainCtrl.UpdateFaBaoSkillFunctionInfo(_1: true);
		int num = Singleton<BattleManager>.Instance.mainBattle._0024aEd();
		UpdateMoraleInfo(num, num);
		UpdateBossBasicInfo();
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_AbysslChallenge:
		{
			int num6 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
			IGamePlayer gamePlayer = m_playerContext.GamePlayer;
			int num7 = gamePlayer._0024jJd()[0];
			AbysslChallengeLevel abysslChallengeLevel = gamePlayer._0024RFD<AbysslChallengeLevel>(num7);
			m_mainCtrl.InitBossDamageNum(num6, abysslChallengeLevel);
			break;
		}
		case BattleType.BattleType_AbysslChallengeNewHard:
			if (!BattleHelper._0024ZUb())
			{
				int num5 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
				m_mainCtrl.InitBossDamageNum(num5, null);
			}
			else
			{
				m_mainCtrl.DisableBossDamageNum();
			}
			break;
		case BattleType.BattleType_SouShenBoss:
		case BattleType.BattleType_XiyouBoss:
		{
			int num3 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(num3, null);
			break;
		}
		case BattleType.BattleType_AbyssReappear:
		{
			int num9 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(num9, null);
			break;
		}
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
		{
			int num8 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(num8, null);
			break;
		}
		case BattleType.BattleType_BossChallenge:
		{
			if (!BattleHelper._0024Evb())
			{
				m_mainCtrl.DisableBossDamageNum();
				break;
			}
			int num4 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
			m_mainCtrl.InitBossDamageNum(num4, null);
			break;
		}
		case BattleType.BattleType_SixXuanXu:
			if (SixXuanXuUtil.IsChallengeBattle())
			{
				int num2 = BattleStaticVar.mainBattle._0024Wed(BattleStaticVar.hostUserId);
				m_mainCtrl.InitBossDamageNum(num2, null);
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
			ShowOrHideBattleUI(false, false);
		}
	}

	private void EventOnSkillAnnounceEnd_3C()
	{
		if (!BattleStaticVar.isCutsceneExcuting)
		{
			ShowOrHideBattleUI(true, false);
		}
	}

	private void EventOnActorExtraActive(int _1)
	{
		if (m_hostTeamCanMoveActors == null)
		{
			m_hostTeamCanMoveActors = new List<BattleActorInfo>();
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
		if (actor != null && actor._0024Vtb() && actor._0024Ytb(SceneActorType.Character) && !m_hostTeamCanMoveActors.Contains(actor) && !actor._0024aTb())
		{
			m_hostTeamCanMoveActors.Add(actor);
			int totalCanMoveActorCount = GetTotalCanMoveActorCount();
			m_mainCtrl.UpdateSmartFocusButtonInfo(m_hostTeamCanMoveActors.Count, totalCanMoveActorCount);
		}
	}

	private void EventOnBattleModeTypeChange(BattleModeType _1)
	{
		if (_1 <= BattleModeType.Withdrew || _1 == BattleModeType.SelectMoveActor)
		{
			m_mainCtrl.ShowOrHideFaBaoSkillFunctionUI(m_mainCtrl.CanShowFaBaoUI, false, false);
			m_mainCtrl.ExpandOrShrinkFaBaoSkillFunctionUI(false, false, false);
		}
		else
		{
			m_mainCtrl.ShowOrHideFaBaoSkillFunctionUI(false, false, false);
		}
	}

	private void FinishActorActionRemainTimingForPeakArea()
	{
		if (!BattleHelper._0024nUb())
		{
			m_timeOutFireEventFlag = false;
			m_mainCtrl.FinishActorActionRemainTiming();
		}
	}

	private void FinishActorActionRemainTimingForSouShenPvp()
	{
		if (BattleHelper._0024nUb())
		{
			m_timeOutFireEventFlag = false;
			m_mainCtrl.FinishActorActionRemainTiming();
		}
	}

	private void ActorActionEnd(BattleActorInfo _1, bool _1 = false)
	{
		if (_1 != null && BattleBase._0024GWA(_1.ControllerId, _1.ActorId))
		{
			if (m_battleCombatUIController != null && m_battleCombatUIController.m_isOpened)
			{
				m_battleCombatUIController.HideCombatInfo();
			}
			Singleton<BattleModeHandler>.Instance.ActionEnd();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1.ActorId);
			if (sceneActor != null)
			{
				sceneActor.SaveActorCurrentDir();
			}
			uint num = (_1 ? BattleBase._0024pXA() : 0u);
			if (m_playerContext.ManualActionCtxMakeWait(_1.ControllerId, _1.ActorId, _1.RawLocation, _1: false, out var _, num))
			{
				Debug.Log($"[BattleAction] {_1.Name} ({_1.CharacterId}_{_1.ActorId}) ActorActionEnd, RawLocation {_1.RawLocation}");
			}
		}
	}

	private bool CheckIsInBattle()
	{
		if (BattleBase != null && BattleBase._0024gdd().IsSkipBattle)
		{
			return false;
		}
		if (BattleStaticVar.isInCutSceneState)
		{
			return BattleStaticVar.isPerformanceBattle;
		}
		return true;
	}

	private void ShowCurTurnDanmaku(int _1)
	{
		if (!IsWithdrawing)
		{
			m_battleDanmuUIController.ShowCurTurnDanmaku(_1);
		}
	}

	private void ShowOneDanmaku(DanmakuEntry _1)
	{
		if (!IsWithdrawing)
		{
			m_battleDanmuUIController.ShowOneDanmaku(_1);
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
			if (ControllerUtility.HasControllerPermission(item) && BattleStaticVar.activeTeam != null && item._0024Ytb(SceneActorType.Character) && item.ControllerId == BattleStaticVar.activeTeam._0024oHA() && !item._0024aTb() && item._0024Vtb())
			{
				m_hostTeamCanMoveActors.Add(item);
			}
		}
		if (m_hostTeamCanMoveActors.Count > 0)
		{
			m_hostTeamCanMoveActors.Sort((BattleActorInfo battleActorInfo, BattleActorInfo battleActorInfo2) =>
			{
				if (battleActorInfo._0024xTb() > battleActorInfo2._0024xTb())
				{
					return -1;
				}
				return (battleActorInfo._0024xTb() < battleActorInfo2._0024xTb()) ? 1 : 0;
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
			if (ControllerUtility.HasControllerPermission(item) && BattleStaticVar.activeTeam != null && item._0024Ytb(SceneActorType.Character) && item.ControllerId == BattleStaticVar.activeTeam._0024oHA() && !item._0024aTb())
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
		GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = m_playerContext.GamePlayer._0024tAe();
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
		m_mainCtrl.UpdateGuildAttackTimeText(BattleHelper._0024rUb());
		m_mainCtrl.ShowOrHideGuildAttackRemainTime(_1: true);
		m_oneSecond = 0f;
		m_guildAttackTimingFlag = true;
	}

	private void UpdateLingHangSkillInfo()
	{
		int num = 0;
		if (BattleHelper._0024uUb())
		{
			foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
			{
				if (item.ControllerId == BattleStaticVar.hostTeamControllerId && item._0024Ytb(SceneActorType.Character) && !item.BattleActor._0024MFC() && GameStaticVar.gamePlayer._0024cxd(item.CharacterId))
				{
					num = item.CharacterId;
					break;
				}
			}
		}
		m_mainCtrl.UpdateLingHangSkillInfo(num);
	}

	private void EventOnRemoveSceneActorBlood(int _1)
	{
		UpdateLingHangSkillInfo();
	}

	private void TickGuildAttackTimeText(float _1)
	{
		m_oneSecond += _1;
		if (!(m_oneSecond > 1f))
		{
			return;
		}
		m_oneSecond--;
		int num = BattleHelper._0024rUb();
		if (num > 0)
		{
			m_mainCtrl.UpdateGuildAttackTimeText(num);
			return;
		}
		Debug.LogErrorFormat("战斗阶段 公会战 战斗超时 ({0})，失败！！！！", num);
		m_mainCtrl.ShowOrHideGuildAttackRemainTime(_1: false);
		m_guildAttackTimingFlag = false;
		if (Singleton<BattleManager>.HasInstance)
		{
			m_playerContext.GiveUp(BattleStaticVar.hostTeam._0024oHA(), out var _);
		}
	}

	private void StartGetDanmuReqNetTask()
	{
		BattleType battleType = BattleStaticVar.battleType;
		int iD = Singleton<BattleManager>.Instance.mainBattle._0024gdd().ID;
		GetLevelDanmakuReqNetTask getLevelDanmakuReqNetTask = new GetLevelDanmakuReqNetTask((int)battleType, iD);
		getLevelDanmakuReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is GetLevelDanmakuReqNetTask { IsNetworkError: false, Result: 0 })
			{
				ShowCurTurnDanmaku(1);
			}
		};
		getLevelDanmakuReqNetTask.Start();
	}

	private void StartPosttDanmuReqNetTask(PostDanmakuEntry _1)
	{
		BattleType battleType = BattleStaticVar.battleType;
		int iD = Singleton<BattleManager>.Instance.mainBattle._0024gdd().ID;
		PostLevelDanmakuReqNetTask postLevelDanmakuReqNetTask = new PostLevelDanmakuReqNetTask((int)battleType, iD, _1);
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

	private void StartPostBattleReportWallDanmuReqNetTask(PostDanmakuEntry _1)
	{
		PostBattleReportWallDanmakuReqNetTask postBattleReportWallDanmakuReqNetTask = new PostBattleReportWallDanmakuReqNetTask(Singleton<BattleManager>.Instance.replayContext.peakArenaReport.ReportInfo.InstanceId, _1);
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

	public void ShowTalismanNotice(SixXuanXuTalismanRateInfo _1, Action<bool> _1)
	{
		if (m_battleSixXuanXuUICtrl == null)
		{
			_1?.Invoke(obj: true);
		}
		else
		{
			m_battleSixXuanXuUICtrl.ShowTalismanNotice(_1, _1);
		}
	}

	public void UpdateTalismanTaskCount(int _1, int _1, bool _1, bool _1, Action<bool> _1)
	{
		if (m_battleSixXuanXuUICtrl == null)
		{
			_1?.Invoke(obj: true);
		}
		else
		{
			m_battleSixXuanXuUICtrl.UpdateTalismanTaskCount(_1, _1, _1, _1, _1);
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
			m_battleSixXuanXuUICtrl.ShowOrHide(false, true);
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

	private void OnSixXuanXuUIShowOrHide(bool _1, BattleActorChar _1, bool _1)
	{
		if (_1)
		{
			if (m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.BasicCommonButton)
			{
				if (m_mainCtrl.CurrentActiveActor != null)
				{
					m_battleSixXuanXuUICtrl?.ShowOrHide(false, false);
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
		else if (!_1 || !m_battleSixXuanXuUICtrl.IsFormationSwitching)
		{
			if (_1 && m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.BasicCommonButton && m_mainCtrl.CurrentActiveActor != null)
			{
				_1 = false;
			}
			if (_1 && !TeamUtility.IsHostTeam(BattleStaticVar.activeTeam))
			{
				_1 = false;
			}
			if (m_battleCombatUIController != null && m_battleCombatUIController.m_isOpened && _1 != null)
			{
				m_battleSixXuanXuUICtrl?.ShowOrHideRate(_1: true, _1);
			}
			else if (_1 && m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.Actor_SelectSkillTargetBtn)
			{
				m_battleSixXuanXuUICtrl?.ShowOrHideTop(_1: true);
			}
			else if (_1 && (m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.Actor_CastSkillConfirmBtn || m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.CastSkill))
			{
				m_battleSixXuanXuUICtrl?.ShowOrHideRate(_1: true, _1, m_mainCtrl.CurrentLayoutState == BattleUILayoutEnum.CastSkill);
			}
			else
			{
				m_battleSixXuanXuUICtrl?.ShowOrHide(_1);
			}
		}
	}

	private void OnCombatUIOpenStateChanged(bool _1)
	{
		if (m_battleSixXuanXuUICtrl == null)
		{
			return;
		}
		if (!_1 && m_battleCombatUIController.IsConfirmingSkill)
		{
			m_battleSixXuanXuUICtrl.IsCombatUIOpen = false;
			return;
		}
		if (_1 && !TeamUtility.IsHostTeam(BattleStaticVar.activeTeam))
		{
			_1 = false;
		}
		m_battleSixXuanXuUICtrl.IsCombatUIOpen = _1;
		m_battleSixXuanXuUICtrl.ShowOrHideRate(_1, m_mainCtrl.CurrentActiveActor?.BattleActor);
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
			Singleton<EventManager>.Instance._0024rNb<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardOnDrag, EventOnHandItemOnDrag);
			Singleton<EventManager>.Instance._0024rNb<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragBegin, EventOnHandItemDragBegin);
			Singleton<EventManager>.Instance._0024rNb<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragEnd, EventOnHandItemDragEnd);
			Singleton<EventManager>.Instance._0024QNb<BattleCardInstanceInfo>(EventID.SouShenBattleCardHistoryCardItemClick, OnCardHistoryItemClick);
			Singleton<EventManager>.Instance._0024QNb<BattleCardInstanceInfo>(EventID.SouShenBattleHandCardOnClick, OnHandItemClick);
			Singleton<EventManager>.Instance._0024QNb<bool>(EventID.SouShenBattleHistoryCloseEnd, OnCardHistoryCloseEnd);
			Singleton<EventManager>.Instance._0024RNb<BattleSouShenCard, bool, Action>(EventID.SouShenBattlePutCardIntoHand, OnPlayPutCardIntoHand);
			Singleton<EventManager>.Instance._0024rNb<BattleSouShenCard, Action>(EventID.SouShenBattleCardDiscard, OnPlayCardDiscard);
			Singleton<EventManager>.Instance._0024qNb(EventID.SouShenBattleRefinerSkillBtnClick, OnRefinerSkillBtnClick);
			Singleton<EventManager>.Instance._0024QNb<SouShenCardTargetData>(EventID.SouShenBattlePlayerStartPlayCard, OnPlayerStartPlayCard);
			Singleton<EventManager>.Instance._0024rNb<BattleSouShenCard, Action>(EventID.SouShenBattlePlayerPlayedCard, OnPlayerPlayedCard);
			Singleton<EventManager>.Instance._0024RNb<List<BattleSouShenCard>, SouShenCardRemoveSrcType, Action>(EventID.SouShenBattleRemoveCardFromHand, OnPlayerRemoveCard);
			Singleton<EventManager>.Instance._0024qNb(EventID.SouShenBattleRefreshFinishBtn, RefreshFinishBtn);
			Singleton<EventManager>.Instance._0024rNb<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillOnDrag, EventOnRefinerSkillOnDrag);
			Singleton<EventManager>.Instance._0024rNb<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillDragBegin, EventOnRefinerSkillDragBegin);
			Singleton<EventManager>.Instance._0024rNb<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillDragEnd, EventOnRefinerSkillDragEnd);
			Singleton<EventManager>.Instance._0024RNb<int, Action, bool>(EventID.SouShenBattleCardCostUpdate, OnPlayerCardCostManaUpdate);
			Singleton<EventManager>.Instance._0024rNb<List<int>, Action>(EventID.SouShenBattlePutHandCardIntoLib, OnPlayerPutHandCardIntoLib);
			Singleton<EventManager>.Instance._0024QNb<CardRecord>(EventID.SouShenBattleCardHistoryRefinerSkillItemClick, OnCardHistoryRefinerSkillItemClick);
			Singleton<EventManager>.Instance._0024QNb<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnTeamFormationEnd);
			Singleton<EventManager>.Instance._0024RNb<List<BattleSouShenCard>, List<BattleSouShenCard>, Action>(EventID.SouShenBattleReplaceHandCards, OnReplaceHandCards);
			Singleton<EventManager>.Instance._0024QNb<Action>(EventID.SouShenBattleDamageToRefiner, OnDamageToRefiner);
			if (BattleHelper._0024wUb())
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
			Singleton<EventManager>.Instance._0024TNb<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardOnDrag, EventOnHandItemOnDrag);
			Singleton<EventManager>.Instance._0024TNb<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragBegin, EventOnHandItemDragBegin);
			Singleton<EventManager>.Instance._0024TNb<BattleSouShenHandItemRootUI, Vector2>(EventID.SouShenBattleHandCardDragEnd, EventOnHandItemDragEnd);
			Singleton<EventManager>.Instance._0024tNb<BattleCardInstanceInfo>(EventID.SouShenBattleCardHistoryCardItemClick, OnCardHistoryItemClick);
			Singleton<EventManager>.Instance._0024tNb<BattleCardInstanceInfo>(EventID.SouShenBattleHandCardOnClick, OnHandItemClick);
			Singleton<EventManager>.Instance._0024tNb<bool>(EventID.SouShenBattleHistoryCloseEnd, OnCardHistoryCloseEnd);
			Singleton<EventManager>.Instance._0024uNb<BattleSouShenCard, bool, Action>(EventID.SouShenBattlePutCardIntoHand, OnPlayPutCardIntoHand);
			Singleton<EventManager>.Instance._0024TNb<BattleSouShenCard, Action>(EventID.SouShenBattleCardDiscard, OnPlayCardDiscard);
			Singleton<EventManager>.Instance._0024SNb(EventID.SouShenBattleRefinerSkillBtnClick, OnRefinerSkillBtnClick);
			Singleton<EventManager>.Instance._0024tNb<SouShenCardTargetData>(EventID.SouShenBattlePlayerStartPlayCard, OnPlayerStartPlayCard);
			Singleton<EventManager>.Instance._0024TNb<BattleSouShenCard, Action>(EventID.SouShenBattlePlayerPlayedCard, OnPlayerPlayedCard);
			Singleton<EventManager>.Instance._0024uNb<List<BattleSouShenCard>, SouShenCardRemoveSrcType, Action>(EventID.SouShenBattleRemoveCardFromHand, OnPlayerRemoveCard);
			Singleton<EventManager>.Instance._0024SNb(EventID.SouShenBattleRefreshFinishBtn, RefreshFinishBtn);
			Singleton<EventManager>.Instance._0024tNb<BattleCardDetailInfoUIBase>(EventID.SouShenBattleCardInfoUIClose, OnCardInfoUIClose);
			Singleton<EventManager>.Instance._0024TNb<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillOnDrag, EventOnRefinerSkillOnDrag);
			Singleton<EventManager>.Instance._0024TNb<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillDragBegin, EventOnRefinerSkillDragBegin);
			Singleton<EventManager>.Instance._0024TNb<BattleSouShenRefinerSKillItemUI, Vector2>(EventID.SouShenBattleRefinerSKillDragEnd, EventOnRefinerSkillDragEnd);
			Singleton<EventManager>.Instance._0024uNb<int, Action, bool>(EventID.SouShenBattleCardCostUpdate, OnPlayerCardCostManaUpdate);
			Singleton<EventManager>.Instance._0024TNb<List<int>, Action>(EventID.SouShenBattlePutHandCardIntoLib, OnPlayerPutHandCardIntoLib);
			Singleton<EventManager>.Instance._0024tNb<CardRecord>(EventID.SouShenBattleCardHistoryRefinerSkillItemClick, OnCardHistoryRefinerSkillItemClick);
			Singleton<EventManager>.Instance._0024tNb<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnTeamFormationEnd);
			Singleton<EventManager>.Instance._0024uNb<List<BattleSouShenCard>, List<BattleSouShenCard>, Action>(EventID.SouShenBattleReplaceHandCards, OnReplaceHandCards);
			Singleton<EventManager>.Instance._0024tNb<Action>(EventID.SouShenBattleDamageToRefiner, OnDamageToRefiner);
		}
	}

	private void EventOnHandItemOnDrag(BattleSouShenHandItemRootUI _1, Vector2 _1)
	{
		m_mainCtrl.dragHandItemRootUI.SetRectPosition(_1);
		OnDragCardItemUpdateGrid();
	}

	private void EventOnHandItemDragBegin(BattleSouShenHandItemRootUI _1, Vector2 _1)
	{
		Singleton<BattleModeHandler>.Instance.ResetActionActor();
		_1.m_mainUIState.SetToUIStateExtra("Fume");
		BattleStaticVar.CurrentDragCard = _1.m_cardInstanceInfo;
		m_mainCtrl.dragHandItemRootUI.SetRectPosition(_1);
		m_mainCtrl.dragHandItemRootUI.SetData(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1.m_cardInstanceInfo.CardInstanceId, true, true);
		m_mainCtrl.dragHandItemRootUI.m_internalUI.m_holdHighLightEfx.SetActiveSafely(_1: true);
		m_mainCtrl.dragHandItemRootUI.SetActiveSafely(_1: true);
		if (BattleCardGameHelper.CardGameCurrentCostLeft() >= _1.m_cardInstanceInfo.CurrentCostMana)
		{
			m_mainCtrl.m_battleCardGameHandUIController.ShowPlayCardManaCostPreview(_1.m_cardInstanceInfo.CurrentCostMana);
		}
		BattleCardGameHelper.ShowCardTargetGridEffect(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1.m_cardInstanceInfo.CardInstanceId);
	}

	private void EventOnHandItemDragEnd(BattleSouShenHandItemRootUI _1, Vector2 _1)
	{
		Debug.Log("EventOnHandItemDragEnd");
		int dragCardInstanceId = BattleStaticVar.CurrentDragCard.CardInstanceId;
		Grid2D dragGrid = BattleStaticVar.LastDragTouchGrid;
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(null);
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		BattleStaticVar.CurrentDragCard = null;
		BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
		_1.RefreshUI();
		if (m_mainCtrl.m_battleCardGameHandUIController.IsMouseInCancelArea() || !BattleCardGameHelper.CanDragCardOrRefinerSkill(dragGrid))
		{
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(_1: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshManaUI();
			m_mainCtrl.m_battleCardGameHandUIController.ShowCancelPlayCardManaCostUI(_1.m_cardInstanceInfo.CurrentCostMana);
			return;
		}
		if (!BattleStaticVar.mainBattle._0024SWA(BattleStaticVar.ActiveTeamControllerId, dragCardInstanceId, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(_1: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshManaUI();
			m_mainCtrl.m_battleCardGameHandUIController.ShowCancelPlayCardManaCostUI(_1.m_cardInstanceInfo.CurrentCostMana);
			return;
		}
		int _3 = 0;
		bool isNormalSkillSpellCard = BattleCardGameHelper.IsNormalSkillSpellCard(_1.m_cardInstanceInfo.CardConfigId, out _3);
		if (!BattleStaticVar.mainBattle._0024TYC(BattleStaticVar.ActiveTeamControllerId, dragCardInstanceId, out _2, out var _4))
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
		else if (Grid2D._0024bfb(dragGrid, Grid2D.Null))
		{
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(_1: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
		}
		else if (!_4.Contains(dragGrid))
		{
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(_1: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
		}
		else
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(dragGrid, _1: true, _1: false, () =>
			{
				PlayCardHasTarget(dragCardInstanceId, dragGrid);
			});
		}
	}

	private void PlayCardHasTarget(int _1, Grid2D _1)
	{
		if (BattleStaticVar.mainBattle._0024bVC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1)._0024SLA() == SouShenCardType.SouShenCardType_Spell)
		{
			PlayCardEffectWhenDragEnd(() =>
			{
				Singleton<BattleModeHandler>.Instance.SetUIState2SelectSouShenCardTarget(BattleStaticVar.ActiveTeamControllerId, _1, _1);
			});
		}
		else
		{
			PlayCardEffectWhenDragEnd(() =>
			{
				PlayerPlayCardInternal(_1, 0, _1, Grid2D.Null);
			});
		}
	}

	private void PlayCardEffectWhenDragEnd(Action _1)
	{
		PlayUIProcess(m_mainCtrl.dragHandItemRootUI.ShowPlayCardEffect(), _1: true, delegate
		{
			m_mainCtrl.dragHandItemRootUI.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void EventOnRefinerSkillOnDrag(BattleSouShenRefinerSKillItemUI _1, Vector2 _1)
	{
		m_mainCtrl.mDragDragRefinerSkillUI.SetRectPosition(_1);
		OnDragRefinerSkillItemUpdateGrid();
	}

	private void EventOnRefinerSkillDragBegin(BattleSouShenRefinerSKillItemUI _1, Vector2 _1)
	{
		Singleton<BattleModeHandler>.Instance.ResetActionActor();
		m_mainCtrl.mDragDragRefinerSkillUI.SetRectPosition(_1);
		m_mainCtrl.mDragDragRefinerSkillUI.RefreshUI();
		m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(_1: true);
		int num = BattleCardGameHelper.PlayerRefinerSkillCost();
		if (BattleCardGameHelper.CardGameCurrentCostLeft() >= num)
		{
			m_mainCtrl.m_battleCardGameHandUIController.ShowPlayCardManaCostPreview(num);
		}
		BattleCardGameHelper.ShowRefinerSkillTargetGridEffect(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	private void EventOnRefinerSkillDragEnd(BattleSouShenRefinerSKillItemUI _1, Vector2 _1)
	{
		Grid2D lastDragTouchGrid = BattleStaticVar.LastDragTouchGrid;
		Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(null);
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
		int num = BattleCardGameHelper.PlayerRefinerSkillCost();
		int _2;
		List<Grid2D> _3;
		if (m_mainCtrl.m_battleCardGameHandUIController.IsMouseInCancelArea() || !BattleCardGameHelper.CanDragCardOrRefinerSkill(lastDragTouchGrid))
		{
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(_1: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshManaUI();
			m_mainCtrl.m_battleCardGameHandUIController.ShowCancelPlayCardManaCostUI(num);
		}
		else if (!BattleStaticVar.mainBattle._0024eUC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)._0024whA(out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(_1: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshManaUI();
			m_mainCtrl.m_battleCardGameHandUIController.ShowCancelPlayCardManaCostUI(num);
		}
		else if (!BattleStaticVar.mainBattle._0024vYC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, out _2, out _3))
		{
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(_1: false);
			Singleton<BattleModeHandler>.Instance.SetUiState2RefinerSkillTargetConfirm(Grid2D.Null, _1: false);
		}
		else if (Grid2D._0024bfb(lastDragTouchGrid, Grid2D.Null) || !_3.Contains(lastDragTouchGrid))
		{
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(_1: false);
			SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
		}
		else
		{
			Singleton<BattleModeHandler>.Instance.SetUiState2RefinerSkillTargetConfirm(lastDragTouchGrid, _1: true);
			m_mainCtrl.mDragDragRefinerSkillUI.SetActiveSafely(_1: false);
		}
	}

	private void OnDragRefinerSkillItemUpdateGrid()
	{
		if (m_mainCtrl.m_battleCardGameHandUIController.IsMouseInCancelArea())
		{
			BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
			List<GridDecalData> dragRefinerSkillGridDecal = BattleCardGameHelper.GetDragRefinerSkillGridDecal(BattleStaticVar.ActiveTeamControllerId, Grid2D.Null);
			Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragRefinerSkillGridDecal, _1: true);
			return;
		}
		Vector2 vector = BattleCardGameHelper.GetCurrentTouchPosition();
		if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(vector, out var ))
		{
			if (Grid2D._0024Bfb(BattleStaticVar.LastDragTouchGrid, Grid2D.Null))
			{
				List<GridDecalData> dragRefinerSkillGridDecal = BattleCardGameHelper.GetDragRefinerSkillGridDecal(BattleStaticVar.ActiveTeamControllerId, Grid2D.Null);
				Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragRefinerSkillGridDecal, _1: true);
			}
			BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
		}
		else if (!Grid2D._0024bfb(BattleStaticVar.LastDragTouchGrid, ))
		{
			BattleStaticVar.LastDragTouchGrid = ;
			List<GridDecalData> dragRefinerSkillGridDecal = BattleCardGameHelper.GetDragRefinerSkillGridDecal(BattleStaticVar.ActiveTeamControllerId, BattleStaticVar.LastDragTouchGrid);
			Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragRefinerSkillGridDecal, _1: true);
		}
	}

	private void OnSouShenCardInvokeBtnClick(UIControllerBase _1)
	{
		Singleton<BattleModeHandler>.Instance.SetUIState2Default();
		SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
	}

	private void OnSouShenCardHistoryBtnClick(UIControllerBase _1)
	{
		IEnumerable<CardRecord> source = BattleStaticVar.mainBattle._0024eVC();
		if (!source.Any())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenNoCardHistory);
		}
		else if (!m_currentShowCardHistoryUI)
		{
			m_currentShowCardHistoryUI = true;
			m_mainCtrl.m_cardHistoryUIController.RefreshUI(source.Reverse().ToList());
			PlayUIProcess(m_mainCtrl.m_cardHistoryUIController.ShowMainUI(true, false));
		}
	}

	private void OnCardHistoryItemClick(BattleCardInstanceInfo _1)
	{
		if (_1 != null)
		{
			ShowCardDetailUI(_1, false, true);
		}
	}

	private void OnHandItemClick(BattleCardInstanceInfo _1)
	{
		ShowCardDetailUI(_1, true, true);
	}

	private void OnCardHistoryCloseEnd(bool _1)
	{
		if (_1)
		{
			m_mainCtrl.ShowCardHistoryBtnUIAnim();
		}
		m_currentShowCardHistoryUI = false;
	}

	private void OnSkillDescBtnClick(BattleCardInstanceInfo _1, bool _1)
	{
		m_mainCtrl.m_skillDescUIController.ShowSouShenCardSkillDesc(_1, _1);
	}

	public BattleSouShenHandItemRootUI GetHandCardItemUIByCardId(int _1)
	{
		try
		{
			foreach (BattleSouShenHandItemRootUI handItem in m_mainCtrl.m_battleCardGameHandUIController.m_handItemList)
			{
				if (handItem.m_cardInstanceInfo.CardConfigId == _1)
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

	public BattleSouShenHandItemRootUI GetHandCardItemUIByIndex(int _1)
	{
		try
		{
			return m_mainCtrl.m_battleCardGameHandUIController.m_handItemList.get_Item(_1);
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
			handItem.RefreshUI(_1: true);
		}
	}

	public void SetSouShenUI(BattleCardUIMask _1, bool _1 = false, Action<bool> _1 = null)
	{
		m_mainCtrl.ShowBattleCardUIMode(_1, _1, _1);
	}

	public BattleSouShenRefinerSKillItemUI GetRefinerSkillItemUI()
	{
		return m_mainCtrl.m_battleCardGameHandUIController.m_refinerSkillItemUI;
	}

	public void TryUpdateCardCost(Action _1)
	{
		UpdateSmartFocusButtonInfo();
		UIProcess uiProcess = null;
		if (!m_mainCtrl.m_battleCardGameHandUIController.TryUpdateCardCost(out uiProcess) && _1 != null)
		{
			_1();
			return;
		}
		m_mainCtrl.SwitchToPutHandToHandUI(delegate
		{
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
			PlayUIProcess(uiProcess, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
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
			Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragCardGridDecal, _1: true);
			return;
		}
		Vector2 vector = BattleCardGameHelper.GetCurrentTouchPosition();
		if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(vector, out var ))
		{
			 = Grid2D.Null;
			if (Grid2D._0024Bfb(BattleStaticVar.LastDragTouchGrid, Grid2D.Null))
			{
				List<GridDecalData> dragCardGridDecal = BattleCardGameHelper.GetDragCardGridDecal(BattleStaticVar.ActiveTeamControllerId, BattleStaticVar.CurrentDragCard.CardInstanceId, , Grid2D.Null);
				Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragCardGridDecal, _1: true);
			}
			BattleStaticVar.LastDragTouchGrid = Grid2D.Null;
		}
		else if (!Grid2D._0024bfb(BattleStaticVar.LastDragTouchGrid, ))
		{
			BattleStaticVar.LastDragTouchGrid = ;
			List<GridDecalData> dragCardGridDecal = BattleCardGameHelper.GetDragCardGridDecal(BattleStaticVar.ActiveTeamControllerId, BattleStaticVar.CurrentDragCard.CardInstanceId, , Grid2D.Null);
			Singleton<BattleSceneGridManager>.Instance.ShowGridDecal(dragCardGridDecal, _1: true);
		}
	}

	private void ShowCardDetailUI(BattleCardInstanceInfo _1, bool _1, bool _1 = true)
	{
		BattleCardDetailInfoUIBase battleCardDetailInfoUIBase = null;
		switch (_1.CardType)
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
		if (_1 && m_currentShowCardInstanceId == _1.CardInstanceId)
		{
			m_currentShowCardInstanceId = 0;
			return;
		}
		m_currentShowCardInstanceId = _1.CardInstanceId;
		if (!_1)
		{
			battleCardDetailInfoUIBase.RefreshUI(_1, _1: true);
		}
		else
		{
			bool flag = BattleCardGameHelper.GetCurrentTouchPosition().x > (float)Screen.width / 2f;
			battleCardDetailInfoUIBase.RefreshUI(_1, flag);
		}
		PlayUIProcess(battleCardDetailInfoUIBase.ShowMainUI(_1: true));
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
				m_turnFinashMessageBoxId = MessageBox.Show(text, ConfirmEndTurn, null, (bool flag3) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SoushenTurnFinish, !flag3);
				}, ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNotHint));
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
		if (!GameStaticVar.playerContext.ManualActionCtxMakeEndTurn(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, BattleStaticVar.hostTeam._0024GHA(), out var ))
		{
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnPlayPutCardIntoHand(BattleSouShenCard _1, bool _1, Action _1)
	{
		m_mainCtrl.SwitchToPutHandToHandUI(delegate
		{
			if (_1)
			{
				m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(_1: true);
				Singleton<SouShenBattleClientManager>.Instance.AddCardToHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1._0024sLA());
				PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayPutCardInHandProcess(_1), _1: true, delegate
				{
					m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else
			{
				m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
				Singleton<SouShenBattleClientManager>.Instance.AddCardToHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1._0024sLA());
				PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardAppearProcess(_1), _1: true, delegate
				{
					if (_1 != null)
					{
						_1();
					}
				});
			}
		});
	}

	private void OnPlayCardDiscard(BattleSouShenCard _1, Action _1)
	{
		m_mainCtrl.SwitchToPutHandToHandUI(delegate
		{
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(_1: true);
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDiscardProcess(new BattleCardInstanceInfo(_1._0024sLA(), _1._0024rLA(), Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)), _1: true, delegate
			{
				m_mainCtrl.m_battleCardGameHandUIController.m_discardCardUI.SetActiveSafely(_1: false);
				m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
				if (_1 != null)
				{
					_1();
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
			PlayUIProcess(m_mainCtrl.m_battleCardSpellInfoUI.ShowMainUI(_1: true));
		}
	}

	private void OnPlayerStartPlayCard(SouShenCardTargetData _1)
	{
		PlayerPlayCardInternal(_1.CardInstanceId, 0, _1.FirstTarget, _1.SecondTarget);
	}

	private void PlayerPlayCardInternal(int _1, int _1, Grid2D _1, Grid2D _1)
	{
		ControllerId activeHandCardControllerId = Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId;
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		BattleSouShenCard battleSouShenCard = mainBattle._0024bVC(activeHandCardControllerId, _1);
		if (battleSouShenCard != null && battleSouShenCard._0024XLA())
		{
			List<int> list = mainBattle._0024JVC(activeHandCardControllerId, battleSouShenCard);
			if (list.IsNullOrEmpty())
			{
				PlayerPlayCardInternalDirect(_1, _1, _1, _1);
				return;
			}
			SetCommonButtonState(BattleUILayoutEnum.CastSkill);
			BattleFirstHandUITask.StartTask((int num) =>
			{
				if (num != -1)
				{
					PlayerPlayCardInternalDirect(_1, num, _1, _1);
				}
			}, BattleFirstHandUITask.SelectType.CardSelect, list);
		}
		else
		{
			PlayerPlayCardInternalDirect(_1, _1, _1, _1);
		}
	}

	private void PlayerPlayCardInternalDirect(int _1, int _1, Grid2D _1, Grid2D _1)
	{
		BattleCardGameHelper.SetSkipNextActorActiveProcess(_1: true);
		if (!GameStaticVar.playerContext.ManualActionCtxMakePlayCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1, _1, _1, _1, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnPlayerPlayedCard(BattleSouShenCard _1, Action _1)
	{
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDisappearProcess(_1._0024sLA()), _1: true, delegate
		{
			PlayerRightCardMoveToLeft(_1, _1);
		});
	}

	private void PlayerRightCardMoveToLeft(BattleSouShenCard _1, Action _1)
	{
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDummyDecreaseProcess(_1._0024sLA()), _1: true, delegate
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardFromHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1._0024sLA());
			m_mainCtrl.m_battleCardGameHandUIController.RefreshUI();
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void PlayerRightCardMoveToLeft(List<int> _1, Action _1)
	{
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDummyDecreaseProcess(_1), _1: true, delegate
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardsFromHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnPlayerRemoveCard(List<BattleSouShenCard> _1, SouShenCardRemoveSrcType _1, Action _1)
	{
		if (_1 == SouShenCardRemoveSrcType.None)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in _1)
		{
			if (item != null)
			{
				list.Add(item._0024sLA());
			}
		}
		m_mainCtrl.SwitchToPutHandToHandUI(delegate
		{
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardDisappearProcess(list, _1), _1: true, delegate
			{
				PlayerRightCardMoveToLeft(list, _1);
			});
		});
	}

	private void OnPlayerRemoveFumeCardFromHand(List<BattleSouShenCard> _1, Action _1)
	{
	}

	private void RefreshFinishBtn()
	{
		m_mainCtrl.RefreshFinishBtnUIInSouShen();
	}

	private void OnCardInfoUIClose(BattleCardDetailInfoUIBase _1)
	{
		int cardInstanceId = ((_1.m_cardInstanceInfo != null) ? _1.m_cardInstanceInfo.CardInstanceId : 0);
		PlayUIProcess(_1.ShowMainUI(_1: false), _1: false, delegate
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

	private void OnPlayerCardCostManaUpdate(int _1, Action _1, bool _1)
	{
		int num = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1);
		List<BattleSouShenHandItemRootUI> handItemList = m_mainCtrl.m_battleCardGameHandUIController.m_handItemList;
		if (num < 0 || handItemList.Count <= num)
		{
			Debug.LogError($"cardInstanceId:{_1} 不在手牌中");
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		BattleSouShenHandItemRootUI cardItemUI = handItemList.get_Item(num);
		if (_1)
		{
			cardItemUI.m_cardInstanceInfo.UpdateViewData();
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		m_mainCtrl.SwitchToPutHandToHandUI(delegate
		{
			cardItemUI.m_cardInstanceInfo.UpdateViewData();
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayCardCostUpdateProcess(_1), _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
		});
	}

	private void OnPlayerPutHandCardIntoLib(List<int> _1, Action _1)
	{
		m_mainCtrl.SwitchToPutHandToHandUI(delegate
		{
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(_1: true);
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayPutHandCardIntoLibProcess(_1), _1: true, delegate
			{
				Singleton<SouShenBattleClientManager>.Instance.RemoveCardsFromHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1);
				m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
				Singleton<TimerManager>.Instance.Start(0.2f, () =>
				{
					if (_1 != null)
					{
						_1();
					}
				});
			});
		});
	}

	private void OnCardHistoryRefinerSkillItemClick(CardRecord _1)
	{
		if (_1 != null && !m_currentShowRefinerSkillUI)
		{
			m_currentShowRefinerSkillUI = true;
			m_mainCtrl.m_battleCardSpellInfoUI.RefreshRefinerSkill(_1.ControllerId);
			PlayUIProcess(m_mainCtrl.m_battleCardSpellInfoUI.ShowMainUI(_1: true));
		}
	}

	private void OnTeamFormationEnd(BattleTeamPlayer _1)
	{
	}

	private void OnReplaceHandCards(List<BattleSouShenCard> _1, List<BattleSouShenCard> _1, Action _1)
	{
		m_mainCtrl.SwitchToPutHandToHandUI(delegate
		{
			PlayRemoveHandCards(_1, () =>
			{
				PlayAddHandCards(_1, _1);
			});
		});
	}

	private void PlayRemoveHandCards(List<BattleSouShenCard> _1, Action _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(_1: true);
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayRemoveHandCardsProcess(_1), _1: true, delegate
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardsFromHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1);
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void PlayAddHandCards(List<BattleSouShenCard> _1, Action _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		Singleton<SouShenBattleClientManager>.Instance.AddCardsToHand(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, _1);
		m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI(_1: true);
		PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayAddHandCardsProcess(_1), _1: true, delegate
		{
			m_mainCtrl.m_battleCardGameHandUIController.RefreshHandUI();
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnSouShenBattleStart()
	{
		if (BattleCardGameHelper.IsCardGame())
		{
			Singleton<SouShenBattleClientManager>.Instance.SetActiveHandCardController(BattleStaticVar.hostTeamControllerId);
			Singleton<SouShenBattleClientManager>.Instance.InitHandCardData();
			m_mainCtrl.ShowBattleCardUIMode(BattleCardUIMask.None, true);
		}
	}

	private void OnSouShenReplayEnd()
	{
		if (BattleCardGameHelper.IsCardGame())
		{
			Singleton<SouShenBattleClientManager>.Instance.InitHandCardData();
		}
	}

	private void OnXiYouRelicBagBtnClick(UIControllerBase _1)
	{
		if (BattleHelper._0024wUb())
		{
			Debug.Log("OnXiYouRelicBagBtnClick");
			if (m_mainCtrl.m_xiyouRelicBagUI.m_closeSelfUIWhenClickOut.m_isOpen)
			{
				m_mainCtrl.m_xiyouRelicBagUI.m_closeSelfUIWhenClickOut.Close();
				return;
			}
			m_mainCtrl.m_xiyouRelicBagUI.RefreshUI();
			PlayUIProcess(m_mainCtrl.m_xiyouRelicBagUI.ShowMainUI(_1: true));
		}
	}

	private void OnXiYouRelicBagItemClick(XiyouRelicInfo _1)
	{
		Debug.Log($"OnXiYouRelicBagItemClick relicId:{_1.m_id}");
		GameObject gameObject = m_mainCtrl.m_xiyouRelicBagUI.m_tipsPanelDummy.gameObject;
		List<XiyouRelicInfo> list = BattleStaticVar.mainBattle._0024kVC().ToList();
		XiYouRelicTipUITask.StartUITask(m_currIntent, _1, gameObject, list, (bool flag) =>
		{
			if (flag)
			{
				XiYouRelicTipUITask xiYouRelicTipUITask = UIManager.Instance.FindUITaskWithName(typeof(XiYouRelicTipUITask).Name) as XiYouRelicTipUITask;
				m_mainCtrl.m_xiyouRelicBagUI.m_closeSelfUIWhenClickOut.TryAddSelfObj(xiYouRelicTipUITask.m_mainCtrl.m_backButton.gameObject);
			}
		});
	}

	private void OnDamageToRefiner(Action _1)
	{
		m_mainCtrl.SwitchToPutHandToHandUI(delegate
		{
			PlayUIProcess(m_mainCtrl.m_battleCardGameHandUIController.PlayDamageToRefinerProcess(), _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
		});
	}
}
