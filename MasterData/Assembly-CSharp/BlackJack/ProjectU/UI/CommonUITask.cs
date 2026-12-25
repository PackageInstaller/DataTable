using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using EZ_Pooling;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonUITask(string p1) : UITask(typeof(CommonUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		UpdateLoading
	}

	private readonly HashSet<string> m_disableFullBagBannerTipTaskNames = new HashSet<string>
	{
		typeof(StoreUITask).Name,
		typeof(SoulMergeUITask).Name,
		typeof(BagUITask).Name
	};

	private readonly HashSet<string> m_disableFullBagBannerTipQueue = new HashSet<string>();

	private float m_askPollingTime = 100f;

	private float m_askPollingLeftTime;

	private int m_askStatus;

	public const int GameServerShutdownContextReasonServerClose = -1;

	public const int GameServerShutdownContextReasonSameAccountLogin = -2;

	public const int GameServerShutdownContextReasonCriticalFail = -3;

	public const int GameServerShutdownContextReasonGM = -4;

	public const int GameServerShutdownContextReasonBan = -5;

	public const int GameServerShutdownContextReasonGameLogicLimited = -6;

	public const int GameServerShutdownContextReasonCheat = -11;

	public const int GameServerShutdownContextReasonDisconnect = -12;

	public const int GameServerShutdownContextReasonFrameworkEnd = 100;

	public CommonUIController m_mainCtrl;

	private ItemDescContentUIController m_itemDescCtrl;

	public CampExpGetUIController m_campexpgetCtrl;

	public ReputationGetUIController m_reputationGetCtrl;

	public VideoCtrl m_videoCtrl;

	public CharacterValueAddUIController m_charactervalueCtrl;

	private TeamInviteDialogUIController m_teamInviteCtrl;

	private PVPInviteUIController m_pvpInviteCtrl;

	private ArenaKOTipUIController m_koTipCtrl;

	private static CommonUITask m_instance;

	private List<TeamInviteInfo> m_teamInviteList = new List<TeamInviteInfo>();

	private List<int> m_teamInviteLockList = new List<int>();

	public MapStateMachine m_stateMachine = new MapStateMachine();

	private int m_prevBagSoulCount;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/CommonUI.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[9]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CommonUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonUIController"),
			m_ctrlName = "CommonUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CommonUILayer",
			m_attachPath = "./ItemContent",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ItemDescContentUIController"),
			m_ctrlName = "ItemDescContentUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CommonUILayer",
			m_attachPath = "./CampExpUpUIPrefab",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampExpGetUIController"),
			m_ctrlName = "CampExpGetUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CommonUILayer",
			m_attachPath = "./TeamAndPvpTips/TeamTips",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TeamInviteDialogUIController"),
			m_ctrlName = "TeamInviteDialogUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CommonUILayer",
			m_attachPath = "./Video",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.VideoCtrl"),
			m_ctrlName = "VideoCtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CommonUILayer",
			m_attachPath = "./HeroValueUpUI",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterValueAddUIController"),
			m_ctrlName = "CharacterValueAddUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CommonUILayer",
			m_attachPath = "./ReputionExpUpUIPrefab",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ReputationGetUIController"),
			m_ctrlName = "ReputationGetUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CommonUILayer",
			m_attachPath = "./TeamAndPvpTips/PvpTips",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PVPInviteUIController"),
			m_ctrlName = "PVPInviteUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CommonUILayer",
			m_attachPath = "./TeamAndPvpTips/KnockOutTips",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaKOTipUIController"),
			m_ctrlName = "ArenaKOTipUIController"
		}
	};

	private float m_lastLowMemoryUnloadTime;

	public static int s_itestCampID;

	private CommonSkillDescUIControllder m_commonSkillDescCtrl;

	private BattleSkillDescItemUIController m_autoBattleSkillDescCtrl;

	private BuffDescItemUIController m_autoBattleBufDescCtrl;

	private readonly Vector3[] m_corners = new Vector3[4];

	private List<long> m_discardIds = new List<long>();

	private List<long> m_markIds = new List<long>();

	private float m_nextSendAutoMarkTime = float.MaxValue;

	public static CommonUITask Instance => m_instance;

	public int AskStatus => m_askStatus;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UITaskBase InitShowSubTask { get; set; }

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public EnterMapType EnterMapType { get; set; }

	public static CommonUITask StartTask()
	{
		UIIntentCustom p = new UIIntentCustom("CommonUITask");
		if (!(UIManager.Instance.StartUITask(p) is CommonUITask result))
		{
			Debug.LogError("start CommonUITask error! ");
			return null;
		}
		return result;
	}

	public static void ClearContextAndReturn2Login()
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		XianJianMapTask.StopTask();
		ActivityCampMapTask.StopTask();
		BaoQingTianMapTask.StopTask();
		WorldMapStrangeMapTask.StopTask();
		TaskManager.Instance.StopTaskWithTaskName("MultiplexLinearActivityMapTask");
		MonoSingleton<TimelineManager>.DestroyInstance();
		if (Singleton<BattleManager>.HasInstance)
		{
			Singleton<BattleManager>.DestroyInstance();
		}
		CleanCacheSwitchUser();
		if (GameManager.Instance != null)
		{
			GameManager.Instance.Return2Login(p1: true);
		}
	}

	public static void CleanCacheSwitchUser()
	{
		HuanShouSaveUITask.CleanCahce();
		XiYouUtils.ClearInfo();
		FaBaoUtility.m_originFaBao.Clear();
		FaBaoUtility.m_newLinBaoIds.Clear();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_instance = this;
		AudioPlayUtility.ClearMusicStack();
		Singleton<HappeningManager>.CreateInstance();
		Singleton<FunctionOpenManager>.CreateInstance();
		Singleton<FunctionAchTipManager>.CreateInstance();
		MonoSingleton<BlackBoard>.CreateInstance();
		m_isInTaskPool = false;
		m_stateMachine.Init(this);
		PlayerSettingUITask.StopUITask();
		PDSDK.Instance.m_eventOnMemoryWarning += OnMemoryWarning;
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		m_instance = null;
		AudioPlayUtility.ClearMusicStack();
		Singleton<FunctionOpenManager>.DestroyInstance();
		Singleton<FunctionAchTipManager>.DestroyInstance();
		Singleton<HappeningManager>.DestroyInstance();
		MonoSingleton<BlackBoard>.DestroyInstance();
		m_stateMachine.UnInit();
		m_stateMachine = null;
		PDSDK.Instance.m_eventOnMemoryWarning -= OnMemoryWarning;
		UnregisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override void OnTick()
	{
		float deltaTime = Time.deltaTime;
		if (m_mainCtrl != null && m_mainCtrl.m_screenFade != null)
		{
			m_mainCtrl.m_screenFade.Update(deltaTime);
		}
		if (GameStaticVar.playerContext != null)
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			for (int num = m_teamInviteList.Count - 1; num >= 0; num--)
			{
				if ((m_teamInviteList.get_Item(num).TimeOut - currServerTime).TotalSeconds < 0.0)
				{
					m_teamInviteList.RemoveAt(num);
					if (num == 0)
					{
						m_teamInviteCtrl.SetActiveSafely(p2: false);
						HandleCurTeamInvite();
					}
				}
			}
		}
		if (m_pvpInviteCtrl != null)
		{
			m_pvpInviteCtrl.Tick(deltaTime);
		}
		if (m_koTipCtrl != null)
		{
			m_koTipCtrl.Tick(deltaTime);
		}
		m_stateMachine.Update();
		AskUserCenterTick();
		TickSendSoulItemAutoMark();
		base.OnTick();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_prevBagSoulCount = GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
		RegisterEvent();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CommonUIController;
			UIUtility.SetLayerProperty(m_layerArray[0], 100);
			if (m_uiCtrlArray.Length > 1)
			{
				m_itemDescCtrl = m_uiCtrlArray[1] as ItemDescContentUIController;
			}
			if (m_uiCtrlArray.Length > 2)
			{
				m_campexpgetCtrl = m_uiCtrlArray[2] as CampExpGetUIController;
			}
			if (m_uiCtrlArray.Length >= 3)
			{
				m_teamInviteCtrl = m_uiCtrlArray[3] as TeamInviteDialogUIController;
				m_teamInviteCtrl.actionOnConfirmBtnClicked = TeamInviteDialogUIController_OnConfirmBtnClicked;
				m_teamInviteCtrl.actionOnCancelBtnClicked = TeamInviteDialogUIController_OnCancelBtnClicked;
			}
			m_videoCtrl = m_uiCtrlArray[4] as VideoCtrl;
			m_videoCtrl.AutoFitScreenRatio = true;
			m_charactervalueCtrl = m_uiCtrlArray[5] as CharacterValueAddUIController;
			m_charactervalueCtrl.SetActiveSafely(p2: true);
			m_charactervalueCtrl.SetActiveSafely(p2: false);
			m_reputationGetCtrl = m_uiCtrlArray[6] as ReputationGetUIController;
			m_reputationGetCtrl.SetActiveSafely(p2: false);
			if (m_uiCtrlArray.Length >= 7)
			{
				m_pvpInviteCtrl = m_uiCtrlArray[7] as PVPInviteUIController;
				m_pvpInviteCtrl.SetActiveSafely(p2: false);
			}
			if (m_uiCtrlArray.Length >= 8)
			{
				m_koTipCtrl = m_uiCtrlArray[8] as ArenaKOTipUIController;
				m_koTipCtrl.SetActiveSafely(p2: false);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			TaskInit();
		}
		if (GMManager.Instance.IsOpen && !m_mainCtrl.IsOpenDebugGUI)
		{
			m_mainCtrl.OpenDebugGUI(p1: true);
		}
		m_mainCtrl.HideFadeOutLoadingFadeIn();
	}

	public void TaskInit()
	{
		LocalConfig.Instance.ApplyVolume(BlackJack.BJFramework.Runtime.AudioType.BGMusic);
		LocalConfig.Instance.ApplyVolume(BlackJack.BJFramework.Runtime.AudioType.Sound);
		LocalConfig.Instance.ApplyVolume(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		AskUserCenter();
		WebInfoUIUtil.AskUserInfo();
	}

	private void StartFriendNet()
	{
		GetFriendSocialRelationNetTask getFriendSocialRelationNetTask = new GetFriendSocialRelationNetTask(FriendSocialRelationFlag.Invited);
		getFriendSocialRelationNetTask.EventOnStop += (Task p1) =>
		{
			_ = (p1 as GetFriendSocialRelationNetTask).Result;
		};
		getFriendSocialRelationNetTask.Start();
	}

	public void PlayerContext_OnNewMarqueeNtf(Marquee p1)
	{
		m_mainCtrl.ShowMarquee(p1.Content);
	}

	private void OnChatInWorldChannelMessageNtf(ChatChannelType p1, ChatInfo p2)
	{
		switch (p1)
		{
		case ChatChannelType.Wisper:
			OnChatChannelMessageNtf(p2, ChatChannelType.Wisper);
			break;
		case ChatChannelType.Guild:
			OnChatChannelMessageNtf(p2, ChatChannelType.Guild);
			break;
		case ChatChannelType.World:
			OnChatChannelMessageNtf(p2, ChatChannelType.World);
			break;
		case ChatChannelType.System:
			ShowListChatNotice(p2);
			break;
		case ChatChannelType.Team:
		case ChatChannelType.Danmaku:
			break;
		}
	}

	private void OnChatChannelMessageNtf(ChatInfo p1, ChatChannelType p2)
	{
		if (p1 != null)
		{
			UIUtility.FindUITaskWithType<WorldMapUITask>()?.ShowChatContent(p1, p2);
			Singleton<EventManager>.Instance._0024cOb(EventID.ChatChannelMessage, p1, p2);
		}
	}

	public void ShowListChatNotice(ChatInfo p1)
	{
		if (ProjectUPlayerContext.IsNeedShowOnMarquee(p1))
		{
			if (p1 is ChatContentText chatContentText)
			{
				m_mainCtrl.ShowMarquee(chatContentText.m_text);
			}
		}
		else if (CheckSysChatSys() && p1 is ChatContentText chatContentText2)
		{
			m_mainCtrl.ShowChatNotice(chatContentText2.m_text);
		}
	}

	private bool CheckSysChatSys()
	{
		bool flag = IsShowChatLayer();
		SelectCardUITask selectCardUITask = SelectCardUITask.Instance();
		bool flag2 = selectCardUITask != null && selectCardUITask.State == TaskState.Running && selectCardUITask.selectCardTimeScnTask == null;
		return flag | flag2;
	}

	private bool IsShowChatLayer()
	{
		string[] array = new string[6] { "WorldMapUI", "ActivityCampUI", "XianJianMapUI", "HomeMainUILayer", "HomeDecorateUILayer", "HomeCharHudUILayer" };
		for (int i = 0; i < array.Length; i++)
		{
			if (UIUtility.CheckUILayerIsTop(array[i]))
			{
				return true;
			}
		}
		return false;
	}

	private void OnUITaskStartOrResume(string p1)
	{
		if (!CheckSysChatSys())
		{
			m_mainCtrl.ClearChatNotice();
		}
		TryDisableFullBagBannerTip(p1, p2: true);
	}

	private void OnUITaskStopOrPause(string p1)
	{
		TryDisableFullBagBannerTip(p1, p2: false);
	}

	private void TryDisableFullBagBannerTip(string p1, bool p2)
	{
		if (m_disableFullBagBannerTipTaskNames.Contains(p1))
		{
			if (p2)
			{
				m_disableFullBagBannerTipQueue.Add(p1);
			}
			else if (m_disableFullBagBannerTipQueue.Contains(p1))
			{
				m_disableFullBagBannerTipQueue.Remove(p1);
			}
			else
			{
				UnityEngine.Debug.LogError(p1 + " not in m_disableFullBagBannerTipQueue!");
			}
		}
	}

	public void ShowMarquee(string p1, bool p2 = false)
	{
		m_mainCtrl.ShowMarquee(p1, p2);
	}

	public void ShowChatNotice(string p1)
	{
		m_mainCtrl.ShowChatNotice(p1);
	}

	public void ShowItemDescView(ItemType p1, int p2, GameObject p3, int p4 = 0)
	{
		if ((bool)m_itemDescCtrl)
		{
			m_itemDescCtrl.ShowDescInfo(p1, p2, p3, p4);
		}
	}

	public void ShowSpecialDescInfo(string p1, string p2, string p3, int p4, GameObject p5, int p6 = 0, string p7 = null, string p8 = null)
	{
		if ((bool)m_itemDescCtrl)
		{
			m_itemDescCtrl.ShowSpecialDescInfo(p1, p2, p3, p4, p5, p6, p7, p8);
		}
	}

	public void HideItemDescView()
	{
		if ((bool)m_itemDescCtrl)
		{
			m_itemDescCtrl.HideDesc();
		}
	}

	public void HideItemCount()
	{
		if (null != m_itemDescCtrl)
		{
			m_itemDescCtrl.HideCount();
		}
	}

	public void SetItemDescUseBtn(bool p1, ItemDescUIController.EUseBtnState p2, Action p3 = null)
	{
		if (m_itemDescCtrl != null)
		{
			m_itemDescCtrl.SetUseBtn(p1, p2, p3);
		}
	}

	public void ShowReturnBgImage(bool p1)
	{
		if (m_itemDescCtrl != null)
		{
			m_itemDescCtrl.ShowReturnBgImage(p1);
		}
	}

	public void AddPointDescComponent()
	{
		if (m_itemDescCtrl != null)
		{
			m_itemDescCtrl.AddPointDescComponent();
		}
	}

	public void ShowCampExpGet(int p1)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_YueLiIncrease");
		if (m_campexpgetCtrl != null)
		{
			m_campexpgetCtrl.Show(p1);
		}
	}

	public void ShowReputationGet(int p1)
	{
		if (m_reputationGetCtrl != null)
		{
			m_reputationGetCtrl.Show(p1);
		}
	}

	public void SetMainCtrlActive(bool p1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetActiveSafely(p1);
		}
	}

	public void ShowCharacterInnerPower(ConfigDataCharacterInfo p1, int p2)
	{
		if ((bool)m_charactervalueCtrl)
		{
			m_charactervalueCtrl.ShowInnerPower(p1, p2);
		}
	}

	public void LockTeamInvite(ETeamInviteLockType p1)
	{
		if (!m_teamInviteLockList.Contains((int)p1))
		{
			m_teamInviteLockList.Add((int)p1);
		}
		m_teamInviteCtrl.SetActiveSafely(p2: false);
	}

	public void UnLockTeamInvite(ETeamInviteLockType p1)
	{
		m_teamInviteLockList.Remove((int)p1);
		HandleCurTeamInvite();
	}

	public bool IsTeamInviteLocked()
	{
		return m_teamInviteLockList.Count > 0;
	}

	public void ClearChatNotice()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ClearChatNotice();
		}
	}

	public void EnableScreenRecordFunction(bool p1)
	{
		m_mainCtrl.EnableScreenRecordFunction(p1);
	}

	public void EnterBattleState()
	{
		m_stateMachine.EnterBattleState();
	}

	public void SetWorldMapLoadStateLoading(bool p1)
	{
		m_stateMachine.SetWorldMapLoadStateLoading(p1);
	}

	public void StartShowFadeOutLoadingFadeIn(Action p1, FadeStyle p2 = FadeStyle.Black, float p3 = -1f, float p4 = -1f)
	{
		if (m_mainCtrl.IsFading())
		{
			p3 = 0f;
		}
		m_corutineHelper.StartCorutine(m_mainCtrl.ShowFadeOutLoadingFadeIn(p1, p2, p3, p4));
	}

	public void HideFadeOutLoadingFadeIn()
	{
		m_mainCtrl.HideFadeOutLoadingFadeIn();
	}

	public void ShowFade(bool p1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowFade(p1);
		}
	}

	public bool IsFading()
	{
		return m_mainCtrl.IsFading();
	}

	public bool IsCommonVisibleGateBlocked()
	{
		if (!IsLoadingUITaskActive())
		{
			if (m_mainCtrl != null)
			{
				return m_mainCtrl.IsFadeOutLoadingFadeInActive();
			}
			return false;
		}
		return true;
	}

	public void WaitCommonVisibleGate(Action p1)
	{
		m_corutineHelper.StartCorutine(WaitCommonVisibleGateCoroutine(p1));
	}

	private IEnumerator WaitCommonVisibleGateCoroutine(Action p1)
	{
		while (IsCommonVisibleGateBlocked())
		{
			yield return null;
		}
		p1?.Invoke();
	}

	private bool IsLoadingUITaskActive()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(LoadingUITask).Name) is LoadingUITask loadingUITask)
		{
			if (loadingUITask.State != TaskState.Init)
			{
				return loadingUITask.State == TaskState.Running;
			}
			return true;
		}
		return false;
	}

	public void WaitFadingOver(Action p1)
	{
		m_corutineHelper.StartCorutine(m_mainCtrl.WaitFadingOver(p1));
	}

	private void EventOnOpenDialog(int p1)
	{
		Debug.Log("[Timeline] Event On Open Dialog： " + p1);
		DialogUITask.StartDialogUITask(p1, DialogCallType.Guide, (int num) =>
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.Timeline_Dialog_Resume);
		});
	}

	public void EventOnCloseDialog()
	{
		DialogUITask.PauseUITask();
	}

	private void EventOnBattleEnded(BattleResultDataCollection p1)
	{
		_ = p1?.isWin;
	}

	protected void RegisterEvent()
	{
		if (PlayerContext != null && PlayerContext.GamePlayer != null)
		{
			PlayerContext.GamePlayer._0024jpd(OnPlayerLevelUp);
			PlayerContext.EventOnNewMarqueeNtf += PlayerContext_OnNewMarqueeNtf;
			m_playerContext.EventOnReceiveChatMsg += OnChatInWorldChannelMessageNtf;
			m_playerContext.EventOnServerDisconnectNtf += OnServerDisconnectNtf;
			m_playerContext.EventOnTeamInviteNtf += OnTeamInvite;
			PlayerContext.GamePlayer._0024ePd(OnGameFuncOpen);
			PlayerContext.EventOnGameSessionEnterNtf += OnGameSessionEnter;
			PlayerContext.EventOnArenaBattleInvitedNtf += OnPVPInvite;
			PlayerContext.EventOnArenaBattleTimeoutNtf += OnArenaBattleTimeoutNtf;
			PlayerContext.EventOnArenaBattleCancelNtf += OnEventArenaBattleCancelNtf;
			PlayerContext.EventPeakArenaMatchingResultNtf += OnPeakArenaMatchResAckNtf;
			PlayerContext.EventOnSouShenPvPMatchingResultNtf += OnSouShenMatchResAckNtf;
			PlayerContext.EventOnPeakArenaPlayOffStart += OnPeakArenaPlayOffStartNtf;
			PlayerContext.EventOnPVPLobbyGameStart += OnPVPLobbyGameStartNtf;
			PlayerContext.EventOnAddNewOperationalActivityNtf += OnAddNewOperationalActivityNtf;
			PlayerContext.EventOnSBSectChallengeEndNtf += OnSBSectChallengeEndNtf;
			PlayerContext.GamePlayer._0024mPd(OnSoulItemChangeCb_AutoMark, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024mPd(OnSoulItemFullWaring, ItemType.ItemType_Soul, 0);
			PlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
			m_playerContext.GamePlayer._0024npd(PlayerContext_OnEnergyChange);
		}
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.Timeline_Dialog_Open, EventOnOpenDialog);
		Singleton<EventManager>.Instance._0024Wob<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnded);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.SDK_NOTIFY_REDPOINT_SUCCESS, NotifyRedPointSuccess);
		Singleton<EventManager>.Instance._0024Wob<bool>(EventID.SDK_WEBFAQ_CB, OnSdkWebView);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnInitOrResumeUpdateView, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.SDK_WEBACTION_SUCCESS, OnWebActionCB);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.SDK_WEBACTION_FAIL, OnWebActionCB);
		Singleton<EventManager>.Instance._0024wob(EventID.StopOutOfBattleUITaskBeforeEntryBattle, BeforeStopOutOfBattleUITask);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		ULRCollectUtils.RegisterEvent();
	}

	protected void UnregisterEvent()
	{
		if (PlayerContext != null && PlayerContext.GamePlayer != null)
		{
			m_playerContext.GamePlayer._0024Npd(PlayerContext_OnEnergyChange);
			PlayerContext.GamePlayer._0024Jpd(OnPlayerLevelUp);
			PlayerContext.EventOnNewMarqueeNtf -= PlayerContext_OnNewMarqueeNtf;
			m_playerContext.EventOnReceiveChatMsg -= OnChatInWorldChannelMessageNtf;
			m_playerContext.EventOnServerDisconnectNtf -= OnServerDisconnectNtf;
			m_playerContext.EventOnTeamInviteNtf -= OnTeamInvite;
			PlayerContext.GamePlayer._0024EPd(OnGameFuncOpen);
			PlayerContext.EventOnGameSessionEnterNtf -= OnGameSessionEnter;
			PlayerContext.EventOnArenaBattleInvitedNtf -= OnPVPInvite;
			PlayerContext.EventOnArenaBattleTimeoutNtf -= OnArenaBattleTimeoutNtf;
			PlayerContext.EventOnArenaBattleCancelNtf -= OnEventArenaBattleCancelNtf;
			PlayerContext.EventPeakArenaMatchingResultNtf -= OnPeakArenaMatchResAckNtf;
			PlayerContext.EventOnSouShenPvPMatchingResultNtf -= OnSouShenMatchResAckNtf;
			PlayerContext.EventOnPeakArenaPlayOffStart -= OnPeakArenaPlayOffStartNtf;
			PlayerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOperationalActivityNtf;
			PlayerContext.EventOnSBSectChallengeEndNtf -= OnSBSectChallengeEndNtf;
			PlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
			PlayerContext.GamePlayer._0024MPd(OnSoulItemChangeCb_AutoMark, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024MPd(OnSoulItemFullWaring, ItemType.ItemType_Soul, 0);
		}
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024Yob(EventID.StopOutOfBattleUITaskBeforeEntryBattle, BeforeStopOutOfBattleUITask);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.Timeline_Dialog_Open, EventOnOpenDialog);
		Singleton<EventManager>.Instance._0024zob<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnded);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_NOTIFY_REDPOINT_SUCCESS, NotifyRedPointSuccess);
		Singleton<EventManager>.Instance._0024zob<bool>(EventID.SDK_WEBFAQ_CB, OnSdkWebView);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnInitOrResumeUpdateView, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_WEBACTION_SUCCESS, OnWebActionCB);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_WEBACTION_FAIL, OnWebActionCB);
		ULRCollectUtils.UnRegisterEvent();
	}

	private void OnPlayerInfoInitEnd()
	{
		ProjectUPlayerContext playerContext = PlayerContext;
		if (playerContext != null && playerContext.GamePlayer != null)
		{
			PlayerContext.GamePlayer._0024MPd(OnSoulItemChangeCb_AutoMark, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024MPd(OnSoulItemFullWaring, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024mPd(OnSoulItemChangeCb_AutoMark, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024mPd(OnSoulItemFullWaring, ItemType.ItemType_Soul, 0);
		}
	}

	private void OnSoulItemFullWaring(BagItem p1)
	{
		if (m_disableFullBagBannerTipQueue.Count == 0)
		{
			BagUtilty.TryShowBagSoulFullWarning(null, p2: true);
		}
	}

	private void OnGameFuncOpen(GameFunctionType p1)
	{
		Singleton<FunctionOpenManager>.Instance.RefreshAllUI();
	}

	private void OnPlayerLevelUp(int p1)
	{
		if (Singleton<SDKProxy>.Instance.IsInit)
		{
			LoginUIServerInfo.ServerInfo currentPlayerServerInfo = LoginUITask.GetCurrentPlayerServerInfo();
			if (currentPlayerServerInfo != null)
			{
				Singleton<SDKProxy>.Instance.DoSetExtData(Singleton<SDKProxy>.Instance.GetStartGameOrCreateRoleJsonString(currentPlayerServerInfo, 2), "RoleLevelUp");
			}
		}
		if (!Singleton<BattleManager>.HasInstance)
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(JianghuPracticeSweepUITask.TaskName);
			if (uITaskBase == null || uITaskBase.State != TaskState.Running)
			{
				HandlePlayerLevelUp(p1, null);
			}
		}
	}

	private void PlayerContext_OnEnergyChange(int p1, int p2)
	{
	}

	public void HandlePlayerLevelUp(int p1, Action p2)
	{
		int num = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024xjD();
		m_mainCtrl.ShowLevelUp(p2);
		Debug.Log($"当前等级{p1}，当前经验{num}");
		Singleton<EventManager>.Instance._0024bOb(EventID.Player_OnLevelUp);
	}

	private void PreLoadAsset(List<string> p1)
	{
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_N.png@Font_N");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroR.png@Frame_HeroR");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSR.png@Frame_HeroSR");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSSR.png@Frame_HeroSSR");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/Material/GrayUIMaterial.mat");
		p1.Add("Assets/GameProject/RuntimeAssets/Materials_ABS/UIMaterial/UIGrayFliter.mat");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillN.png@Pattern_SkillN");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillR.png@Pattern_SkillR");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSR.png@Pattern_SkillSR");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSSR.png@Pattern_SkillSSR");
		p1.Add(ConstDefine.m_bagItemResPath);
		p1.Add(ConstDefine.m_teamLevelUpUIResPath);
		p1.Add(ConstDefine.m_rewardItemWithTagResPath);
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/N.png@N");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/R.png@R");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SR.png@SR");
		p1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SSR.png@SSR");
		foreach (KeyValuePair<int, ConfigDataCurrencyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCurrencyInfo())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			p1.Add(configDataItemInfo.ItemIcon);
		}
	}

	private void OnWebActionCB(string p1)
	{
		if (p1 == "userInfo")
		{
			WebInfoUIUtil.AskUserInfo();
		}
	}

	private void OnSdkWebView(bool p1)
	{
		AskUserCenter();
	}

	private void AskUserCenter()
	{
		Singleton<SDKProxy>.Instance.SDKRedPointNotify(0, "root_usercenter");
		m_askPollingLeftTime = m_askPollingTime;
	}

	private void AskUserCenterTick()
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			m_askPollingLeftTime -= Time.unscaledDeltaTime;
			m_askPollingLeftTime = ((m_askPollingLeftTime < 0f) ? 0f : m_askPollingLeftTime);
			if (m_askPollingLeftTime <= 0f)
			{
				AskUserCenter();
			}
			WebInfoUIUtil.m_askPollingLeftTime -= Time.unscaledDeltaTime;
			if (WebInfoUIUtil.m_askPollingLeftTime <= 0f)
			{
				WebInfoUIUtil.AskUserInfo();
			}
		}
	}

	public void NotifyRedPointSuccess(string p1)
	{
		JsonData jsonData = JsonMapper.ToObject(p1);
		int p2 = 0;
		JsonData jsonData2 = jsonData["redInfo"];
		if (((IDictionary)jsonData2).Contains((object)"root_usercenter"))
		{
			JsonData jsonData3 = jsonData2["root_usercenter"];
			if (((IDictionary)jsonData3).Contains((object)"status"))
			{
				m_askStatus = (int)jsonData3["status"];
			}
			double num = double.Parse(jsonData["polling"].ToString());
			m_askPollingTime = (((float)num > 0f) ? ((float)num) : 60f);
			m_askPollingLeftTime = m_askPollingTime;
			UpdateAskState();
		}
		if (((IDictionary)jsonData2).Contains((object)"root_info"))
		{
			JsonData jsonData4 = jsonData2["root_info"];
			if (((IDictionary)jsonData4).Contains((object)"status"))
			{
				p2 = (int)jsonData4["status"];
			}
			double num2 = double.Parse(jsonData["polling"].ToString());
			num2 = ((num2 > 0.0) ? num2 : 60.0);
			WebInfoUIUtil.UpdateUserInfoRed((float)num2, p2);
		}
	}

	private void UpdateAskState()
	{
		if (WorldMapUITask.Instance != null)
		{
			WorldMapUITask.Instance.UpdateAskState();
		}
	}

	private void OnServerDisconnectNtf(int p1)
	{
		switch (p1)
		{
		case -2:
			Debug.LogError("[Login] ShutdownContextReasonSameAccountLogin");
			ClearContextAndReturn2Login();
			CommonUtility.ShowVitalErrorCodeMessageBox(-40, null);
			break;
		case -11:
			ClearContextAndReturn2Login();
			CommonUtility.ShowVitalErrorCodeMessageBox(-41, null);
			break;
		case -12:
			ClearContextAndReturn2Login();
			CommonUtility.ShowVitalErrorCodeMessageBox(-42, null);
			break;
		}
	}

	private void OnTeamInvite(TeamInviteInfo p1)
	{
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_TeamQuitVoteCD);
		p1.TimeOut = GameStaticVar.playerContext.GetCurrServerTime().AddSeconds(num);
		for (int i = 0; i < m_teamInviteList.Count; i++)
		{
			if (m_teamInviteList.get_Item(i).Inviter.UserId == p1.Inviter.UserId)
			{
				return;
			}
		}
		m_teamInviteList.Add(p1);
		HandleCurTeamInvite();
	}

	private void HandleCurTeamInvite()
	{
		if (m_teamInviteLockList.Count > 0)
		{
			LogTeamInviteLock();
		}
		else if (m_teamInviteList.Count != 0)
		{
			TeamInviteInfo p = m_teamInviteList.get_Item(0);
			m_teamInviteCtrl.SetActiveSafely(p2: true);
			m_teamInviteCtrl.UpdateView(p);
		}
	}

	public void LogTeamInviteLock()
	{
		if (m_teamInviteLockList.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < m_teamInviteLockList.Count; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append((ETeamInviteLockType)m_teamInviteLockList.get_Item(i));
		}
		string text = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			Debug.Log($"LogTeamInviteLock: {text}");
		}
	}

	private void TeamInviteDialogUIController_OnConfirmBtnClicked(TeamInviteInfo p1)
	{
		TeamInvitationAcceptNetTask netTask = new TeamInvitationAcceptNetTask(p1.TeamInstanceId, p1.Inviter.UserId, p1.GameFunctionType, p1.SectionId);
		netTask.Start(() =>
		{
			if (netTask.Result == 0 || netTask.Result == 6002)
			{
				if (m_teamInviteList.Count > 0)
				{
					m_teamInviteList.RemoveAt(0);
				}
				m_teamInviteCtrl.SetActiveSafely(p2: false);
				ISectionTeam sectionTeam = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024lDD();
				if (sectionTeam != null)
				{
					TeamReadyUITask.StartTask(null, sectionTeam);
				}
				DialogUITask.PauseUITask();
				Singleton<EventManager>.Instance._0024bOb(EventID.TeamCamp_Enter);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
		});
	}

	private void TeamInviteDialogUIController_OnCancelBtnClicked(TeamInviteInfo p1)
	{
		(PlayerContextBase.GetInstance() as ProjectUPlayerContext).SendTeamInvitationRefusedReq(p1.TeamInstanceId, p1.Inviter.UserId);
		if (m_teamInviteList.Count > 0)
		{
			m_teamInviteList.RemoveAt(0);
		}
		m_teamInviteCtrl.SetActiveSafely(p2: false);
		HandleCurTeamInvite();
	}

	public void OnPVPInvite(int p1, string p2, string p3, int p4, int p5, int p6, int p7, int p8)
	{
		if (m_pvpInviteCtrl != null)
		{
			PVPInviteInfo p9 = new PVPInviteInfo(p1, p2, p3, p4, p5, p6, p7, p8);
			m_pvpInviteCtrl.ShowInvite(p9);
		}
	}

	private void OnArenaBattleTimeoutNtf()
	{
		if ((bool)m_pvpInviteCtrl)
		{
			m_pvpInviteCtrl.CloseInvite();
		}
		else
		{
			BattlePracticeMapDetailsUITask.PauseTask();
		}
	}

	private void OnEventArenaBattleCancelNtf(int p1, string p2)
	{
		if (p1 != 0)
		{
			Debug.Log($"[OnEventArenaBattleCancelNtf]ErrorCode{p1}:{ConfigDataUtils._0024Thb(p1)}");
		}
	}

	public void OnPeakArenaMatchResAckNtf(int p1, int p2, ulong p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			OnGameSessionEnter(p3, p2);
		}
	}

	public void OnSouShenMatchResAckNtf(int p1, int p2, ulong p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			OnGameSessionEnter(p3, p2);
		}
	}

	private void OnGameSessionEnter(ulong p1, int p2)
	{
		if (p2 == 17 || p2 == 22 || p2 == 60 || p2 == 75 || p2 == 23 || p2 == 49 || p2 == 70)
		{
			StarGameSessionInfo(p1);
		}
	}

	private void StarGameSessionInfo(ulong p1)
	{
		SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(p1);
		sendGameSessionInitInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask2))
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask == null");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask.IsNetworkError");
			}
			else
			{
				Debug.LogWarningFormat("SendGameSessionInitInfoGetReqNetTask.Result={0}", sendGameSessionInitInfoGetReqNetTask2.Result);
				if (sendGameSessionInitInfoGetReqNetTask2.Result == 0)
				{
					EnterPvpBattle();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(sendGameSessionInitInfoGetReqNetTask2.Result);
				}
			}
		};
		sendGameSessionInitInfoGetReqNetTask.Start();
	}

	private void OnPeakArenaPlayOffStartNtf(ulong p1, int p2, int p3)
	{
		SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(p1);
		sendGameSessionInitInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask2))
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask == null");
				Singleton<EventManager>.Instance._0024cOb(EventID.PeakArena_OnEnterBattleMsgResult, -1, "NetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask.IsNetworkError");
				Singleton<EventManager>.Instance._0024cOb(EventID.PeakArena_OnEnterBattleMsgResult, -1, "NetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.Result == 0)
			{
				EnterPvpBattle();
				Singleton<EventManager>.Instance._0024cOb(EventID.PeakArena_OnEnterBattleMsgResult, 0, string.Empty);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sendGameSessionInitInfoGetReqNetTask2.Result);
				Singleton<EventManager>.Instance._0024cOb(EventID.PeakArena_OnEnterBattleMsgResult, sendGameSessionInitInfoGetReqNetTask2.Result, "requestGameSessionInfoFail");
			}
		};
		sendGameSessionInitInfoGetReqNetTask.Start();
	}

	private void OnPVPLobbyGameStartNtf(ulong p1)
	{
		SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(p1);
		sendGameSessionInitInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask2))
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask == null");
				Singleton<EventManager>.Instance._0024cOb(EventID.PeakArena_OnEnterBattleMsgResult, -1, "NetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask.IsNetworkError");
				Singleton<EventManager>.Instance._0024cOb(EventID.PeakArena_OnEnterBattleMsgResult, -1, "NetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.Result == 0)
			{
				EnterPvpBattle();
				Singleton<EventManager>.Instance._0024cOb(EventID.PeakArena_OnEnterBattleMsgResult, 0, string.Empty);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sendGameSessionInitInfoGetReqNetTask2.Result);
				Singleton<EventManager>.Instance._0024cOb(EventID.PeakArena_OnEnterBattleMsgResult, sendGameSessionInitInfoGetReqNetTask2.Result, "requestGameSessionInfoFail");
			}
		};
		sendGameSessionInitInfoGetReqNetTask.Start();
	}

	public void OnAddNewOperationalActivityNtf(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() != OperationalActivityType.OperationalActivityType_XianJian)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
		if (operationalActivityParms.Count >= 1)
		{
			int p2 = operationalActivityParms.get_Item(0).P3;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
			if (configDataWorldMapInfo != null)
			{
				m_playerContext.GamePlayer._0024DXD(p2, configDataWorldMapInfo);
			}
		}
	}

	protected override void OnReconnectInitEnd()
	{
		bool hasInstance = Singleton<BattleManager>.HasInstance;
		if (m_playerContext.GamePlayer._0024WKd() && !hasInstance)
		{
			ulong p = m_playerContext.GamePlayer._0024VKd();
			Debug.Log("CheckPVPReconnect StarGameSessionInfo GameSessionId:" + p);
			StarGameSessionInfo(p);
		}
	}

	private void OnSBSectChallengeEndNtf(bool p1, bool p2, int p3, ulong p4)
	{
		Singleton<SBSectAttackResultLocalDataManager>.Instance.Save(p4, p1, p2, p3);
		Singleton<EventManager>.Instance._0024bOb(EventID.SBSect_ChallengeEnd);
	}

	public void EnterWorldMap()
	{
		EnterWorldMap(0);
	}

	public void EnterWorldMap(int p1, int p2 = 0, bool p3 = true, Action p4 = null)
	{
		WorldMapType type = WorldMapUtil.GetCurMapInfo().Type;
		if (p2 == 0 && !WorldMapUtil.IsWorldMapByType(type) && WorldMapUtil.GetCurMapInfo().Type != WorldMapType.WorldMapType_Maze && WorldMapUtil.GetCurMapInfo().Type != WorldMapType.WorldMapType_Maze2)
		{
			p2 = WorldMapUtil.GetCurMapInfo().ReturnWorldMapId;
		}
		if (p2 == 0)
		{
			EnterMapType = EnterMapType.World;
			m_stateMachine.EnterWorldMap(p1, p2, p3, p4);
			return;
		}
		Singleton<HappeningManager>.Instance.ChangeWorldMap(p2, WorldMapPipeType.MapChange, (WorldMapPipeType worldMapPipeType) =>
		{
			EnterMapType = EnterMapType.World;
			m_stateMachine.EnterWorldMap(p1, p2, p3, p4);
		});
	}

	public void EnterCamp(Func<bool> p1 = null)
	{
		EnterMapType = EnterMapType.Camp;
		m_stateMachine.EnterCamp(p1);
	}

	private void EnterPvpBattle()
	{
		m_stateMachine.WaitPrevStateIsDone(() =>
		{
			Debug.Log("[CommonUITask]EnterPvpBattle. IsInBattle=" + Singleton<BattleManager>.HasInstance);
			if (Singleton<BattleManager>.HasInstance)
			{
				LoadingUITask.StartLoadingUITask(LoadingType.Normal, m_stateMachine.EnterPvpBattleAgainState);
			}
			else
			{
				Singleton<BattleManager>.Instance.StartBattleByGameSession();
			}
		});
	}

	public void EnterMLScene(int p1, UIIntent p2 = null)
	{
		EnterMapType = EnterMapType.MLSceneMap;
		m_stateMachine.EnterMLSceneMap(p1, p2);
	}

	public bool FirstEnterXianJianCamp(Func<bool> p1 = null)
	{
		int p2 = 16;
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
		if (configDataWorldMapInfo == null)
		{
			Debug.LogError("in OnShowCampActivity, conf Error !");
			return false;
		}
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024eXD(configDataWorldMapInfo.StartWayPoint);
		int firstXianJianEventId = WorldMapUtil.GetFirstXianJianEventId();
		bool flag = false;
		if (!m_playerContext.GamePlayer._0024fXD(firstXianJianEventId) && wayPointInfo != null)
		{
			flag = true;
			OperationalActivityType operationalActivityType = configDataWorldMapInfo.Type._0024pNb();
			if (operationalActivityType != OperationalActivityType.OperationalActivityType_None && m_playerContext.GamePlayer is GamePlayerBase gamePlayerBase && !gamePlayerBase._0024DAe(operationalActivityType))
			{
				flag = false;
			}
		}
		if (flag)
		{
			Singleton<HappeningManager>.Instance.StartWaypointEvent(firstXianJianEventId, wayPointInfo, null);
		}
		else
		{
			Instance.EnterActivityCamp();
		}
		return true;
	}

	public bool EnterActivityCamp(int p1 = 0, Func<bool> p2 = null, UIIntent p3 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == p1)
			{
				configDataUnrealSeaSetting = item.Value;
				break;
			}
		}
		if (configDataUnrealSeaSetting != null)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaSetting.StartID);
			if (configDataUnrealSeaInfo != null)
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
					if (configDataUnrealSeaLevelInfo != null && !PlayerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID) && !OperateActivityUIUtil.IsActivityRunning(OperateActivityUIUtil.GetActivityInfo(p1)))
					{
						TipWindowUITask.ShowTipWindow(7311, TipWindowUITask.TipType.Normal);
						return false;
					}
				}
			}
		}
		EnterMapType = EnterMapType.ActivityCamp;
		m_stateMachine.EnterActivityCampMap(p1, p2, p3);
		return true;
	}

	public IEnumerator OnReleaseAssetWhenEnterCamp(Action p1 = null)
	{
		MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool();
		yield return null;
		yield return ResourceManager.Instance.UnloadUnusedAssetDirectWithoutBundle();
		if (p1 != null)
		{
			p1();
			p1 = null;
		}
	}

	protected override void OnMemoryWarning()
	{
		if (!DeviceInfoRatingHelper._0024sob() || Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (!(realtimeSinceStartup - m_lastLowMemoryUnloadTime < 180f))
		{
			m_lastLowMemoryUnloadTime = realtimeSinceStartup;
			MonoSingleton<UITaskPoolManager>.Instance._0024LQb();
			if (Singleton<EZ_PoolManager>.HasInstance)
			{
				Singleton<EZ_PoolManager>.Instance.ClearUnusedPool();
			}
			if (MonoSingleton<TimelineManager>.HasInstance())
			{
				MonoSingleton<TimelineManager>.Instance.Clear();
			}
			if (Singleton<BattleResourceScheduler>.HasInstance)
			{
				Singleton<BattleResourceScheduler>.Instance.Clear();
			}
			AssetUtility.Clear();
			StartUnLoadUnUseAsset();
			base.OnMemoryWarning();
		}
	}

	public void StartUnLoadUnUseAsset()
	{
		m_corutineHelper.StartCorutine(ReleaseUnUsedAsset);
	}

	public void StartUnLoadUnUseAssetWithoutBundle(Action p1)
	{
		m_corutineHelper.StartCorutine(OnReleaseAssetWhenEnterCamp(p1));
	}

	private IEnumerator ReleaseUnUsedAsset()
	{
		MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool();
		yield return null;
		ResourceManager.Instance.UnloadUnusedResourceAll();
		yield return null;
		ResourceManager.Instance.CleanUnusedAssetsCache();
	}

	public void EnterXianJianMap(bool p1 = true, Action p2 = null)
	{
		EnterMapType = EnterMapType.XianJianMap;
		m_stateMachine.EnterXianJianMap(p1, p2);
	}

	public void EnterBaoQTMap(bool p1 = true, Action p2 = null)
	{
		EnterMapType = EnterMapType.BaoQingTian;
		m_stateMachine.EnterBaoQingTianMap(p1, p2);
	}

	public void EnterBaoQT(UIIntent p1)
	{
		int p2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BaoQingTianFirstWayPointId);
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024eXD(p2);
		int firstWayPointEvent = WorldMapUtil.GetHappeningEventIdOnWayPoint(p2);
		if (firstWayPointEvent != 0 && wayPointInfo != null && !m_playerContext.GamePlayer._0024fXD(firstWayPointEvent))
		{
			EnterBaoQTMap(p1: true, () =>
			{
				Singleton<HappeningManager>.Instance.StartWaypointEvent(firstWayPointEvent, wayPointInfo, null);
			});
		}
		else
		{
			BaoQTBookUITask.StartUITask(p1);
		}
	}

	public void EnterMidAutomn(int p1, int p2 = 1, Action p3 = null)
	{
		EnterMapType = EnterMapType.MidAutumn;
		m_stateMachine.EnterMidAutumnMap(p1, p2, p3);
	}

	public void EnterStrangeMaze2()
	{
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().ChangeToStrangeMaze();
		}
		else
		{
			EnterWorldMap(0, StrangeMazeUtil.GetStrangeMazeMapId());
		}
	}

	public void EnterMazeMap(bool p1 = true, Action p2 = null)
	{
		EnterMapType = EnterMapType.NewStrangeMaze;
		m_stateMachine.EnterStrangeMazeMap(p1, p2);
	}

	public void StartFirstWayPointEvent()
	{
		StartWayPointScenario(WorldMapUtil.GetFirstWayPointEventId(), 20100100, WorldMapUtil.GetFirstWayPointId());
	}

	public void StartWayPointScenario(int p1, int p2, int p3)
	{
		WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(p1, null);
		Happening happening = Singleton<HappeningManager>.Instance.Happening;
		happening.Clear();
		WayPointInfo p4 = PlayerContext.GamePlayer._0024eXD(p3);
		happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, wayPointEventInfo, p4, null, wayPointEventInfo.m_battleSceneId);
		happening.SetBattleAfter(BattleType.BattleType_WayPointEvent, wayPointEventInfo.m_battleSceneId, wayPointEventInfo.m_dialogInfoAfter, wayPointEventInfo.m_videoAfter);
		WayPointEventStartNetTask wayPointEventStartNetTask = new WayPointEventStartNetTask(p3, p1);
		wayPointEventStartNetTask.EventOnStop += (Task task) =>
		{
			WayPointEventStartNetTask wayPointEventStartNetTask2 = task as WayPointEventStartNetTask;
			if (wayPointEventStartNetTask2 != null && wayPointEventStartNetTask2.Result == 0)
			{
				Singleton<BattleManager>.Instance.StartBattle(p2);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(wayPointEventStartNetTask2.Result);
			}
		};
		wayPointEventStartNetTask.Start();
	}

	private void BeforeStopOutOfBattleUITask()
	{
		if (!ActivityIntegrationEntryUITask.StartRecordIntentPath)
		{
			return;
		}
		UnityEngine.Debug.Log("BeforeStopOutOfBattleUITask Entry");
		ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle = null;
		int num = MonoSingleton<UITaskPoolManager>.Instance.RunningAndPausedTaskLst.FindLastIndex((string p1) =>
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(p1);
			if (!(uITaskBase.CurrentIntent is UIIntentReturnable))
			{
				return false;
			}
			string text = uITaskBase.CurrentIntent.TargetTaskName;
			UIIntent prevTaskIntent = ((UIIntentReturnable)uITaskBase.CurrentIntent).PrevTaskIntent;
			while (prevTaskIntent is UIIntentReturnable && prevTaskIntent.TargetTaskName != typeof(WorldMapUITask).Name)
			{
				if (prevTaskIntent.TargetTaskName == typeof(SelectCardUITask).Name)
				{
					return false;
				}
				text = text + "/" + prevTaskIntent.TargetTaskName;
				if (prevTaskIntent.TargetTaskName == typeof(ActivityIntegrationEntryUITask).Name)
				{
					Debug.Log("BeforeStopOutOfBattleUITask Exit: " + text);
					return true;
				}
				prevTaskIntent = ((UIIntentReturnable)prevTaskIntent).PrevTaskIntent;
			}
			return false;
		});
		if (num >= 0)
		{
			UIIntent uIIntent = UIManager.Instance.FindUITaskWithName(MonoSingleton<UITaskPoolManager>.Instance.RunningAndPausedTaskLst.get_Item(num))?.CurrentIntent;
			while (uIIntent is UIIntentReturnable && uIIntent.TargetTaskName != typeof(ActivityIntegrationEntryUITask).Name)
			{
				uIIntent = ((UIIntentReturnable)uIIntent).PrevTaskIntent;
			}
			if (uIIntent != null)
			{
				ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle = uIIntent;
			}
		}
	}

	public void InitWhenEnterMap()
	{
		HideItemDescView();
		AudioPlayUtility.ClearMusicStack();
		if (UIUtility.FindUITaskWithType<QuickEnterUITask>() == null)
		{
			QuickEnterUITask.StartTask();
		}
	}

	public void BattleReturn(EReturnTarget p1)
	{
		switch (p1)
		{
		case EReturnTarget.Camp:
			EnterCamp();
			break;
		case EReturnTarget.ActivityCamp:
			EnterActivityCamp();
			break;
		case EReturnTarget.XianJianMap:
			EnterXianJianMap();
			break;
		case EReturnTarget.BaoQTMap:
			EnterBaoQTMap();
			break;
		case EReturnTarget.StrangeMaze:
			EnterMazeMap();
			break;
		case EReturnTarget.SpringFestival:
			Singleton<BattleManager>.DestroyInstance();
			if (CampCharacterActivityEntry.IsSpringFestivalActivityOpen(p1: true))
			{
				CampCharacterActivityEntry.EnterActivity(null);
			}
			else
			{
				EnterCamp();
			}
			break;
		default:
			EnterWorldMap(0);
			break;
		}
	}

	public void AlignCommonSkillDescCtrl(RectTransform p1)
	{
		if (!(null == m_commonSkillDescCtrl))
		{
			RectTransform component = m_commonSkillDescCtrl.m_detail.GetComponent<RectTransform>();
			LayoutRebuilder.ForceRebuildLayoutImmediate(component);
			component.anchoredPosition = new Vector2(GetAnchorPosx(p1, component), component.anchoredPosition.y);
		}
	}

	public void AlignCommonSkillDescCtrl(Vector2 p1)
	{
		if (!(null == m_commonSkillDescCtrl))
		{
			m_commonSkillDescCtrl.m_detail.GetComponent<RectTransform>().anchoredPosition = p1;
		}
	}

	public CommonSkillDescUIControllder GetCommonSkillDescCtrl()
	{
		if (null == m_commonSkillDescCtrl)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
			m_commonSkillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
			gameObject.transform.SetParent(m_mainCtrl.transform, worldPositionStays: false);
		}
		return m_commonSkillDescCtrl;
	}

	public BattleSkillDescItemUIController GetBattleSkillDescCtrl(RectTransform p1)
	{
		if (null == m_autoBattleSkillDescCtrl)
		{
			m_autoBattleSkillDescCtrl = BattleSkillDescItemUIController.Create(m_mainCtrl.transform);
		}
		RectTransform component = m_autoBattleSkillDescCtrl.GetComponent<RectTransform>();
		component.anchoredPosition = new Vector2(GetAnchorPosx(p1, component), component.anchoredPosition.y);
		return m_autoBattleSkillDescCtrl;
	}

	public BattleSkillDescItemUIController GetBattleSkillDescCtrl(Vector2 p1)
	{
		if (null == m_autoBattleSkillDescCtrl)
		{
			m_autoBattleSkillDescCtrl = BattleSkillDescItemUIController.Create(m_mainCtrl.transform);
		}
		m_autoBattleSkillDescCtrl.GetComponent<RectTransform>().anchoredPosition = p1;
		return m_autoBattleSkillDescCtrl;
	}

	public BuffDescItemUIController GetBattleBufDescCtrl(RectTransform p1)
	{
		if (null == m_autoBattleBufDescCtrl)
		{
			m_autoBattleBufDescCtrl = BuffDescItemUIController.Create(m_mainCtrl.transform);
		}
		RectTransform bufMainRoot = m_autoBattleBufDescCtrl.m_bufMainRoot;
		bufMainRoot.anchoredPosition = new Vector2(GetAnchorPosx(p1, bufMainRoot), bufMainRoot.anchoredPosition.y);
		return m_autoBattleBufDescCtrl;
	}

	public BuffDescItemUIController GetBattleBufDescCtrl(Vector2 p1)
	{
		if (null == m_autoBattleBufDescCtrl)
		{
			m_autoBattleBufDescCtrl = BuffDescItemUIController.Create(m_mainCtrl.transform);
		}
		m_autoBattleBufDescCtrl.m_bufMainRoot.anchoredPosition = p1;
		return m_autoBattleBufDescCtrl;
	}

	private float GetAnchorPosx(RectTransform p1, RectTransform p2)
	{
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = m_mainCtrl.transform.worldToLocalMatrix;
		p1.GetWorldCorners(m_corners);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(m_corners[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		Bounds bounds = new Bounds(vector, Vector3.zero);
		bounds.Encapsulate(vector2);
		float num = bounds.center.x - bounds.size.x / 2f - (1f - p2.pivot.x) * p2.rect.width;
		float num2 = bounds.center.x + bounds.size.x / 2f + p2.pivot.x * p2.rect.width;
		if (!(Mathf.Abs(num) < Mathf.Abs(num2)))
		{
			return num2;
		}
		return num;
	}

	public static Vector2 GetAlignAnchorPos(RectTransform p1, Vector3 p2, bool p3 = false, bool p4 = false)
	{
		if (null == p1 || null == p1.parent || Instance == null)
		{
			return Vector2.zero;
		}
		Vector3 vector = p1.parent.worldToLocalMatrix.MultiplyPoint3x4(p2);
		Vector2 anchoredPosition = p1.anchoredPosition;
		Vector2 vector2 = anchoredPosition;
		if (p3)
		{
			vector2.x = vector.x;
		}
		else if (p4)
		{
			vector2.y = vector.y;
		}
		else
		{
			vector2 = vector;
		}
		p1.anchoredPosition = vector2;
		Vector3 vector3 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector4 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = Instance.m_mainCtrl.transform.worldToLocalMatrix;
		Vector3[] array = new Vector3[4];
		p1.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(array[i]);
			vector3 = Vector3.Min(lhs, vector3);
			vector4 = Vector3.Max(lhs, vector4);
		}
		Bounds bounds = new Bounds(vector3, Vector3.zero);
		bounds.Encapsulate(vector4);
		RectTransform component = Instance.m_mainCtrl.transform.GetComponent<RectTransform>();
		Bounds bounds2 = new Bounds(component.rect.center, component.rect.size);
		float num = 0f;
		float num2 = 0f;
		if (bounds.min.x < bounds2.min.x)
		{
			num = bounds2.min.x - bounds.min.x;
		}
		else if (bounds.max.x > bounds2.max.x)
		{
			num = bounds2.max.x - bounds.max.x;
		}
		if (bounds.min.y < bounds2.min.y)
		{
			num2 = bounds2.min.y - bounds.min.y;
		}
		else if (bounds.max.y > bounds2.max.y)
		{
			num2 = bounds2.max.y - bounds.max.y;
		}
		vector2.x += num;
		vector2.y += num2;
		p1.anchoredPosition = anchoredPosition;
		return vector2;
	}

	public void OnSoulItemChangeCb_AutoMark(BagItem p1)
	{
		SoulItemInfo soulItemInfo = p1 as SoulItemInfo;
		Debug.LogWarning("soulfilterplan auto enter.ID=" + ((soulItemInfo == null) ? "null" : soulItemInfo.InstanceId.ToString()) + " IsLocked=" + (soulItemInfo?.IsLocked ?? false) + " PreDiscard=" + (soulItemInfo?.PreDiscard ?? false));
		if (soulItemInfo == null || soulItemInfo.IsLocked || soulItemInfo.PreDiscard || p1.m_count <= 0 || p1.ItemConfig == null)
		{
			return;
		}
		IEnumerable<SoulFilterPlanInfo> enumerable = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024vdD() : null);
		if (enumerable == null || enumerable.Count() < 1)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int num = -1;
		List<string> list = new List<string>();
		foreach (SoulFilterPlanInfo item in enumerable)
		{
			num++;
			if (item.FilterInfos.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark) && SoulFilterPlanFilterUIUtil.MatchSoulFilterPlan(soulItemInfo, item.FilterInfos, item.NameIds))
			{
				bool flag4 = item.FilterInfos.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark, 1);
				list.Add(string.Format("Index={0},Name={1},Action={2}", num, item.Name, flag4 ? "Discard" : "Lock"));
				Debug.LogWarning("soulfilterplan auto match.ID=" + soulItemInfo.InstanceId + " Plan=" + list.get_Item(list.Count - 1));
				flag3 = (flag && !flag4) || (flag2 & flag4);
				if (flag3)
				{
					Debug.LogWarning("soulfilterplan auto fail,conflict.ID=" + soulItemInfo.InstanceId + " MatchedPlans=[" + string.Join(";", list.ToArray()) + "]");
					break;
				}
				flag = flag4;
				flag2 = !flag4;
			}
		}
		if (!flag3)
		{
			if (flag)
			{
				m_discardIds.Add(soulItemInfo.InstanceId);
				soulItemInfo.PreDiscard = true;
				Debug.LogWarning("soulfilterplan auto discard in next 0.1s,ID=" + soulItemInfo.InstanceId);
			}
			else if (flag2)
			{
				m_markIds.Add(soulItemInfo.InstanceId);
				soulItemInfo.IsLocked = true;
				Debug.LogWarning("soulfilterplan auto mark in next 0.1s,ID=" + soulItemInfo.InstanceId);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogWarning("soulfilterplan auto no match.ID=" + soulItemInfo.InstanceId);
		}
		m_nextSendAutoMarkTime = Time.realtimeSinceStartup + 0.01f;
	}

	private void TickSendSoulItemAutoMark()
	{
		if ((m_discardIds.Count < 1 && m_markIds.Count < 1) || !(Time.realtimeSinceStartup > m_nextSendAutoMarkTime))
		{
			return;
		}
		m_nextSendAutoMarkTime = float.MaxValue;
		bool flag = m_discardIds.Count > 0;
		bool flag2 = m_markIds.Count > 0;
		if (flag)
		{
			Debug.LogWarning("soulfilterplan auto batch.Action=Discard InstanceIds=[" + string.Join(",", m_discardIds.Select((long p1) => p1.ToString()).ToArray()) + "]");
			ItemDiscardNetTask itemDiscardNetTask = new ItemDiscardNetTask(m_discardIds, p2: true);
			itemDiscardNetTask.EventOnStop += (Task p1) =>
			{
				if (p1 is ItemDiscardNetTask { Result: 0 })
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulFilterPlanTip6, TipWindowUITask.TipType.Loop);
				}
			};
			itemDiscardNetTask.Start();
			m_discardIds.Clear();
		}
		if (!flag2)
		{
			return;
		}
		Debug.LogWarning("soulfilterplan auto batch.Action=Lock InstanceIds=[" + string.Join(",", m_markIds.Select((long p1) => p1.ToString()).ToArray()) + "]");
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(m_markIds, p2: true);
		itemLockNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is ItemLockNetTask { Result: 0 })
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulFilterPlanTip7, TipWindowUITask.TipType.Loop);
			}
		};
		itemLockNetTask.Start();
		m_markIds.Clear();
	}
}
