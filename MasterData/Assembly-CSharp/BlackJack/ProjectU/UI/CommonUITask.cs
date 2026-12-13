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

public class CommonUITask(string _1) : UITask(typeof(CommonUITask).Name)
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
		UIIntentCustom uIIntentCustom = new UIIntentCustom("CommonUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is CommonUITask result))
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
			GameManager.Instance.Return2Login(_1: true);
		}
	}

	public static void CleanCacheSwitchUser()
	{
		HuanShouSaveUITask.CleanCahce();
		XiYouUtils.ClearInfo();
		FaBaoUtility.m_originFaBao.Clear();
		FaBaoUtility.m_newLinBaoIds.Clear();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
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
		return base.OnStart(_1, _1);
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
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
						m_teamInviteCtrl.SetActiveSafely(_1: false);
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
		m_prevBagSoulCount = GameStaticVar.gamePlayer._0024lhD<SoulItemInfo>().Count();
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
			m_charactervalueCtrl.SetActiveSafely(_1: true);
			m_charactervalueCtrl.SetActiveSafely(_1: false);
			m_reputationGetCtrl = m_uiCtrlArray[6] as ReputationGetUIController;
			m_reputationGetCtrl.SetActiveSafely(_1: false);
			if (m_uiCtrlArray.Length >= 7)
			{
				m_pvpInviteCtrl = m_uiCtrlArray[7] as PVPInviteUIController;
				m_pvpInviteCtrl.SetActiveSafely(_1: false);
			}
			if (m_uiCtrlArray.Length >= 8)
			{
				m_koTipCtrl = m_uiCtrlArray[8] as ArenaKOTipUIController;
				m_koTipCtrl.SetActiveSafely(_1: false);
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
			m_mainCtrl.OpenDebugGUI(_1: true);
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
		getFriendSocialRelationNetTask.EventOnStop += (Task task) =>
		{
			_ = (task as GetFriendSocialRelationNetTask).Result;
		};
		getFriendSocialRelationNetTask.Start();
	}

	public void PlayerContext_OnNewMarqueeNtf(Marquee _1)
	{
		m_mainCtrl.ShowMarquee(_1.Content);
	}

	private void OnChatInWorldChannelMessageNtf(ChatChannelType _1, ChatInfo _1)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
			OnChatChannelMessageNtf(_1, ChatChannelType.Wisper);
			break;
		case ChatChannelType.Guild:
			OnChatChannelMessageNtf(_1, ChatChannelType.Guild);
			break;
		case ChatChannelType.World:
			OnChatChannelMessageNtf(_1, ChatChannelType.World);
			break;
		case ChatChannelType.System:
			ShowListChatNotice(_1);
			break;
		case ChatChannelType.Team:
		case ChatChannelType.Danmaku:
			break;
		}
	}

	private void OnChatChannelMessageNtf(ChatInfo _1, ChatChannelType _1)
	{
		if (_1 != null)
		{
			UIUtility.FindUITaskWithType<WorldMapUITask>()?.ShowChatContent(_1, _1);
			Singleton<EventManager>.Instance._0024wNb(EventID.ChatChannelMessage, _1, _1);
		}
	}

	public void ShowListChatNotice(ChatInfo _1)
	{
		if (ProjectUPlayerContext.IsNeedShowOnMarquee(_1))
		{
			if (_1 is ChatContentText chatContentText)
			{
				m_mainCtrl.ShowMarquee(chatContentText.m_text);
			}
		}
		else if (CheckSysChatSys() && _1 is ChatContentText chatContentText2)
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

	private void OnUITaskStartOrResume(string _1)
	{
		if (!CheckSysChatSys())
		{
			m_mainCtrl.ClearChatNotice();
		}
		TryDisableFullBagBannerTip(_1, _1: true);
	}

	private void OnUITaskStopOrPause(string _1)
	{
		TryDisableFullBagBannerTip(_1, _1: false);
	}

	private void TryDisableFullBagBannerTip(string _1, bool _1)
	{
		if (m_disableFullBagBannerTipTaskNames.Contains(_1))
		{
			if (_1)
			{
				m_disableFullBagBannerTipQueue.Add(_1);
			}
			else if (m_disableFullBagBannerTipQueue.Contains(_1))
			{
				m_disableFullBagBannerTipQueue.Remove(_1);
			}
			else
			{
				UnityEngine.Debug.LogError(_1 + " not in m_disableFullBagBannerTipQueue!");
			}
		}
	}

	public void ShowMarquee(string _1, bool _1 = false)
	{
		m_mainCtrl.ShowMarquee(_1, _1);
	}

	public void ShowChatNotice(string _1)
	{
		m_mainCtrl.ShowChatNotice(_1);
	}

	public void ShowItemDescView(ItemType _1, int _1, GameObject _1, int _1 = 0)
	{
		if ((bool)m_itemDescCtrl)
		{
			m_itemDescCtrl.ShowDescInfo(_1, _1, _1, _1);
		}
	}

	public void ShowSpecialDescInfo(string _1, string _1, string _1, int _1, GameObject _1, int _1 = 0, string _1 = null, string _1 = null)
	{
		if ((bool)m_itemDescCtrl)
		{
			m_itemDescCtrl.ShowSpecialDescInfo(_1, _1, _1, _1, _1, _1, _1, _1);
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

	public void SetItemDescUseBtn(bool _1, ItemDescUIController.EUseBtnState _1, Action _1 = null)
	{
		if (m_itemDescCtrl != null)
		{
			m_itemDescCtrl.SetUseBtn(_1, _1, _1);
		}
	}

	public void ShowReturnBgImage(bool _1)
	{
		if (m_itemDescCtrl != null)
		{
			m_itemDescCtrl.ShowReturnBgImage(_1);
		}
	}

	public void AddPointDescComponent()
	{
		if (m_itemDescCtrl != null)
		{
			m_itemDescCtrl.AddPointDescComponent();
		}
	}

	public void ShowCampExpGet(int _1)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_YueLiIncrease");
		if (m_campexpgetCtrl != null)
		{
			m_campexpgetCtrl.Show(_1);
		}
	}

	public void ShowReputationGet(int _1)
	{
		if (m_reputationGetCtrl != null)
		{
			m_reputationGetCtrl.Show(_1);
		}
	}

	public void SetMainCtrlActive(bool _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetActiveSafely(_1);
		}
	}

	public void ShowCharacterInnerPower(ConfigDataCharacterInfo _1, int _1)
	{
		if ((bool)m_charactervalueCtrl)
		{
			m_charactervalueCtrl.ShowInnerPower(_1, _1);
		}
	}

	public void LockTeamInvite(ETeamInviteLockType _1)
	{
		if (!m_teamInviteLockList.Contains((int)_1))
		{
			m_teamInviteLockList.Add((int)_1);
		}
		m_teamInviteCtrl.SetActiveSafely(_1: false);
	}

	public void UnLockTeamInvite(ETeamInviteLockType _1)
	{
		m_teamInviteLockList.Remove((int)_1);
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

	public void EnableScreenRecordFunction(bool _1)
	{
		m_mainCtrl.EnableScreenRecordFunction(_1);
	}

	public void EnterBattleState()
	{
		m_stateMachine.EnterBattleState();
	}

	public void SetWorldMapLoadStateLoading(bool _1)
	{
		m_stateMachine.SetWorldMapLoadStateLoading(_1);
	}

	public void StartShowFadeOutLoadingFadeIn(Action _1, FadeStyle _1 = FadeStyle.Black, float _1 = -1f, float _1 = -1f)
	{
		if (m_mainCtrl.IsFading())
		{
			_1 = 0f;
		}
		m_corutineHelper.StartCorutine(m_mainCtrl.ShowFadeOutLoadingFadeIn(_1, _1, _1, _1));
	}

	public void HideFadeOutLoadingFadeIn()
	{
		m_mainCtrl.HideFadeOutLoadingFadeIn();
	}

	public void ShowFade(bool _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowFade(_1);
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

	public void WaitCommonVisibleGate(Action _1)
	{
		m_corutineHelper.StartCorutine(WaitCommonVisibleGateCoroutine(_1));
	}

	private IEnumerator WaitCommonVisibleGateCoroutine(Action _1)
	{
		while (IsCommonVisibleGateBlocked())
		{
			yield return null;
		}
		_1?.Invoke();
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

	public void WaitFadingOver(Action _1)
	{
		m_corutineHelper.StartCorutine(m_mainCtrl.WaitFadingOver(_1));
	}

	private void EventOnOpenDialog(int _1)
	{
		Debug.Log("[Timeline] Event On Open Dialog： " + _1);
		DialogUITask.StartDialogUITask(_1, DialogCallType.Guide, delegate
		{
			Singleton<EventManager>.Instance._0024vNb(EventID.Timeline_Dialog_Resume);
		});
	}

	public void EventOnCloseDialog()
	{
		DialogUITask.PauseUITask();
	}

	private void EventOnBattleEnded(BattleResultDataCollection _1)
	{
		_ = _1?.isWin;
	}

	protected void RegisterEvent()
	{
		if (PlayerContext != null && PlayerContext.GamePlayer != null)
		{
			PlayerContext.GamePlayer._0024hod(OnPlayerLevelUp);
			PlayerContext.EventOnNewMarqueeNtf += PlayerContext_OnNewMarqueeNtf;
			m_playerContext.EventOnReceiveChatMsg += OnChatInWorldChannelMessageNtf;
			m_playerContext.EventOnServerDisconnectNtf += OnServerDisconnectNtf;
			m_playerContext.EventOnTeamInviteNtf += OnTeamInvite;
			PlayerContext.GamePlayer._0024cOd(OnGameFuncOpen);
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
			PlayerContext.GamePlayer._0024kOd(OnSoulItemChangeCb_AutoMark, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024kOd(OnSoulItemFullWaring, ItemType.ItemType_Soul, 0);
			PlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
			m_playerContext.GamePlayer._0024lod(PlayerContext_OnEnergyChange);
		}
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.Timeline_Dialog_Open, EventOnOpenDialog);
		Singleton<EventManager>.Instance._0024QNb<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnded);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.SDK_NOTIFY_REDPOINT_SUCCESS, NotifyRedPointSuccess);
		Singleton<EventManager>.Instance._0024QNb<bool>(EventID.SDK_WEBFAQ_CB, OnSdkWebView);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnInitOrResumeUpdateView, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.SDK_WEBACTION_SUCCESS, OnWebActionCB);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.SDK_WEBACTION_FAIL, OnWebActionCB);
		Singleton<EventManager>.Instance._0024qNb(EventID.StopOutOfBattleUITaskBeforeEntryBattle, BeforeStopOutOfBattleUITask);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		ULRCollectUtils.RegisterEvent();
	}

	protected void UnregisterEvent()
	{
		if (PlayerContext != null && PlayerContext.GamePlayer != null)
		{
			m_playerContext.GamePlayer._0024Lod(PlayerContext_OnEnergyChange);
			PlayerContext.GamePlayer._0024Hod(OnPlayerLevelUp);
			PlayerContext.EventOnNewMarqueeNtf -= PlayerContext_OnNewMarqueeNtf;
			m_playerContext.EventOnReceiveChatMsg -= OnChatInWorldChannelMessageNtf;
			m_playerContext.EventOnServerDisconnectNtf -= OnServerDisconnectNtf;
			m_playerContext.EventOnTeamInviteNtf -= OnTeamInvite;
			PlayerContext.GamePlayer._0024COd(OnGameFuncOpen);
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
			PlayerContext.GamePlayer._0024KOd(OnSoulItemChangeCb_AutoMark, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024KOd(OnSoulItemFullWaring, ItemType.ItemType_Soul, 0);
		}
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024SNb(EventID.StopOutOfBattleUITaskBeforeEntryBattle, BeforeStopOutOfBattleUITask);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.Timeline_Dialog_Open, EventOnOpenDialog);
		Singleton<EventManager>.Instance._0024tNb<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnded);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.SDK_NOTIFY_REDPOINT_SUCCESS, NotifyRedPointSuccess);
		Singleton<EventManager>.Instance._0024tNb<bool>(EventID.SDK_WEBFAQ_CB, OnSdkWebView);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnInitOrResumeUpdateView, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.SDK_WEBACTION_SUCCESS, OnWebActionCB);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.SDK_WEBACTION_FAIL, OnWebActionCB);
		ULRCollectUtils.UnRegisterEvent();
	}

	private void OnPlayerInfoInitEnd()
	{
		ProjectUPlayerContext playerContext = PlayerContext;
		if (playerContext != null && playerContext.GamePlayer != null)
		{
			PlayerContext.GamePlayer._0024KOd(OnSoulItemChangeCb_AutoMark, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024KOd(OnSoulItemFullWaring, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024kOd(OnSoulItemChangeCb_AutoMark, ItemType.ItemType_Soul, 0);
			PlayerContext.GamePlayer._0024kOd(OnSoulItemFullWaring, ItemType.ItemType_Soul, 0);
		}
	}

	private void OnSoulItemFullWaring(BagItem _1)
	{
		if (m_disableFullBagBannerTipQueue.Count == 0)
		{
			BagUtilty.TryShowBagSoulFullWarning(null, _1: true);
		}
	}

	private void OnGameFuncOpen(GameFunctionType _1)
	{
		Singleton<FunctionOpenManager>.Instance.RefreshAllUI();
	}

	private void OnPlayerLevelUp(int _1)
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
				HandlePlayerLevelUp(_1, null);
			}
		}
	}

	private void PlayerContext_OnEnergyChange(int _1, int _1)
	{
	}

	public void HandlePlayerLevelUp(int _1, Action _1)
	{
		int num = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024viD();
		m_mainCtrl.ShowLevelUp(_1);
		Debug.Log($"当前等级{_1}，当前经验{num}");
		Singleton<EventManager>.Instance._0024vNb(EventID.Player_OnLevelUp);
	}

	private void PreLoadAsset(List<string> _1)
	{
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_N.png@Font_N");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroR.png@Frame_HeroR");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSR.png@Frame_HeroSR");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSSR.png@Frame_HeroSSR");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/Material/GrayUIMaterial.mat");
		_1.Add("Assets/GameProject/RuntimeAssets/Materials_ABS/UIMaterial/UIGrayFliter.mat");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillN.png@Pattern_SkillN");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillR.png@Pattern_SkillR");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSR.png@Pattern_SkillSR");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSSR.png@Pattern_SkillSSR");
		_1.Add(ConstDefine.m_bagItemResPath);
		_1.Add(ConstDefine.m_teamLevelUpUIResPath);
		_1.Add(ConstDefine.m_rewardItemWithTagResPath);
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/N.png@N");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/R.png@R");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SR.png@SR");
		_1.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SSR.png@SSR");
		foreach (KeyValuePair<int, ConfigDataCurrencyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCurrencyInfo())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			_1.Add(configDataItemInfo.ItemIcon);
		}
	}

	private void OnWebActionCB(string _1)
	{
		if (_1 == "userInfo")
		{
			WebInfoUIUtil.AskUserInfo();
		}
	}

	private void OnSdkWebView(bool _1)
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

	public void NotifyRedPointSuccess(string _1)
	{
		JsonData jsonData = JsonMapper.ToObject(_1);
		int num = 0;
		JsonData jsonData2 = jsonData["redInfo"];
		if (((IDictionary)jsonData2).Contains((object)"root_usercenter"))
		{
			JsonData jsonData3 = jsonData2["root_usercenter"];
			if (((IDictionary)jsonData3).Contains((object)"status"))
			{
				m_askStatus = (int)jsonData3["status"];
			}
			double num2 = double.Parse(jsonData["polling"].ToString());
			m_askPollingTime = (((float)num2 > 0f) ? ((float)num2) : 60f);
			m_askPollingLeftTime = m_askPollingTime;
			UpdateAskState();
		}
		if (((IDictionary)jsonData2).Contains((object)"root_info"))
		{
			JsonData jsonData4 = jsonData2["root_info"];
			if (((IDictionary)jsonData4).Contains((object)"status"))
			{
				num = (int)jsonData4["status"];
			}
			double num3 = double.Parse(jsonData["polling"].ToString());
			num3 = ((num3 > 0.0) ? num3 : 60.0);
			WebInfoUIUtil.UpdateUserInfoRed((float)num3, num);
		}
	}

	private void UpdateAskState()
	{
		if (WorldMapUITask.Instance != null)
		{
			WorldMapUITask.Instance.UpdateAskState();
		}
	}

	private void OnServerDisconnectNtf(int _1)
	{
		switch (_1)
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

	private void OnTeamInvite(TeamInviteInfo _1)
	{
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_TeamQuitVoteCD);
		_1.TimeOut = GameStaticVar.playerContext.GetCurrServerTime().AddSeconds(num);
		for (int i = 0; i < m_teamInviteList.Count; i++)
		{
			if (m_teamInviteList.get_Item(i).Inviter.UserId == _1.Inviter.UserId)
			{
				return;
			}
		}
		m_teamInviteList.Add(_1);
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
			TeamInviteInfo teamInviteInfo = m_teamInviteList.get_Item(0);
			m_teamInviteCtrl.SetActiveSafely(_1: true);
			m_teamInviteCtrl.UpdateView(teamInviteInfo);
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

	private void TeamInviteDialogUIController_OnConfirmBtnClicked(TeamInviteInfo _1)
	{
		TeamInvitationAcceptNetTask netTask = new TeamInvitationAcceptNetTask(_1.TeamInstanceId, _1.Inviter.UserId, _1.GameFunctionType, _1.SectionId);
		netTask.Start(() =>
		{
			if (netTask.Result == 0 || netTask.Result == 6002)
			{
				if (m_teamInviteList.Count > 0)
				{
					m_teamInviteList.RemoveAt(0);
				}
				m_teamInviteCtrl.SetActiveSafely(_1: false);
				ISectionTeam sectionTeam = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024jCD();
				if (sectionTeam != null)
				{
					TeamReadyUITask.StartTask(null, sectionTeam);
				}
				DialogUITask.PauseUITask();
				Singleton<EventManager>.Instance._0024vNb(EventID.TeamCamp_Enter);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
		});
	}

	private void TeamInviteDialogUIController_OnCancelBtnClicked(TeamInviteInfo _1)
	{
		(PlayerContextBase.GetInstance() as ProjectUPlayerContext).SendTeamInvitationRefusedReq(_1.TeamInstanceId, _1.Inviter.UserId);
		if (m_teamInviteList.Count > 0)
		{
			m_teamInviteList.RemoveAt(0);
		}
		m_teamInviteCtrl.SetActiveSafely(_1: false);
		HandleCurTeamInvite();
	}

	public void OnPVPInvite(int _1, string _1, string _1, int _1, int _1, int _1, int _1, int _1)
	{
		if (m_pvpInviteCtrl != null)
		{
			PVPInviteInfo pVPInviteInfo = new PVPInviteInfo(_1, _1, _1, _1, _1, _1, _1, _1);
			m_pvpInviteCtrl.ShowInvite(pVPInviteInfo);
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

	private void OnEventArenaBattleCancelNtf(int _1, string _1)
	{
		if (_1 != 0)
		{
			Debug.Log($"[OnEventArenaBattleCancelNtf]ErrorCode{_1}:{ConfigDataUtils._0024NGb(_1)}");
		}
	}

	public void OnPeakArenaMatchResAckNtf(int _1, int _1, ulong _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			OnGameSessionEnter(_1, _1);
		}
	}

	public void OnSouShenMatchResAckNtf(int _1, int _1, ulong _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			OnGameSessionEnter(_1, _1);
		}
	}

	private void OnGameSessionEnter(ulong _1, int _1)
	{
		if (_1 == 17 || _1 == 22 || _1 == 60 || _1 == 75 || _1 == 23 || _1 == 49 || _1 == 70)
		{
			StarGameSessionInfo(_1);
		}
	}

	private void StarGameSessionInfo(ulong _1)
	{
		SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(_1);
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

	private void OnPeakArenaPlayOffStartNtf(ulong _1, int _1, int _1)
	{
		SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(_1);
		sendGameSessionInitInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask2))
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask == null");
				Singleton<EventManager>.Instance._0024wNb(EventID.PeakArena_OnEnterBattleMsgResult, -1, "NetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask.IsNetworkError");
				Singleton<EventManager>.Instance._0024wNb(EventID.PeakArena_OnEnterBattleMsgResult, -1, "NetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.Result == 0)
			{
				EnterPvpBattle();
				Singleton<EventManager>.Instance._0024wNb(EventID.PeakArena_OnEnterBattleMsgResult, 0, string.Empty);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sendGameSessionInitInfoGetReqNetTask2.Result);
				Singleton<EventManager>.Instance._0024wNb(EventID.PeakArena_OnEnterBattleMsgResult, sendGameSessionInitInfoGetReqNetTask2.Result, "requestGameSessionInfoFail");
			}
		};
		sendGameSessionInitInfoGetReqNetTask.Start();
	}

	private void OnPVPLobbyGameStartNtf(ulong _1)
	{
		SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(_1);
		sendGameSessionInitInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask2))
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask == null");
				Singleton<EventManager>.Instance._0024wNb(EventID.PeakArena_OnEnterBattleMsgResult, -1, "NetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask.IsNetworkError");
				Singleton<EventManager>.Instance._0024wNb(EventID.PeakArena_OnEnterBattleMsgResult, -1, "NetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.Result == 0)
			{
				EnterPvpBattle();
				Singleton<EventManager>.Instance._0024wNb(EventID.PeakArena_OnEnterBattleMsgResult, 0, string.Empty);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(sendGameSessionInitInfoGetReqNetTask2.Result);
				Singleton<EventManager>.Instance._0024wNb(EventID.PeakArena_OnEnterBattleMsgResult, sendGameSessionInitInfoGetReqNetTask2.Result, "requestGameSessionInfoFail");
			}
		};
		sendGameSessionInitInfoGetReqNetTask.Start();
	}

	public void OnAddNewOperationalActivityNtf(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() != OperationalActivityType.OperationalActivityType_XianJian)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
		if (operationalActivityParms.Count >= 1)
		{
			int p = operationalActivityParms.get_Item(0).P3;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
			if (configDataWorldMapInfo != null)
			{
				m_playerContext.GamePlayer._0024BWD(p, configDataWorldMapInfo);
			}
		}
	}

	protected override void OnReconnectInitEnd()
	{
		bool hasInstance = Singleton<BattleManager>.HasInstance;
		if (m_playerContext.GamePlayer._0024UJd() && !hasInstance)
		{
			ulong num = m_playerContext.GamePlayer._0024TJd();
			Debug.Log("CheckPVPReconnect StarGameSessionInfo GameSessionId:" + num);
			StarGameSessionInfo(num);
		}
	}

	private void OnSBSectChallengeEndNtf(bool _1, bool _1, int _1, ulong _1)
	{
		Singleton<SBSectAttackResultLocalDataManager>.Instance.Save(_1, _1, _1, _1);
		Singleton<EventManager>.Instance._0024vNb(EventID.SBSect_ChallengeEnd);
	}

	public void EnterWorldMap()
	{
		EnterWorldMap(0);
	}

	public void EnterWorldMap(int _1, int _1 = 0, bool _1 = true, Action _1 = null)
	{
		WorldMapType type = WorldMapUtil.GetCurMapInfo().Type;
		if (_1 == 0 && !WorldMapUtil.IsWorldMapByType(type) && WorldMapUtil.GetCurMapInfo().Type != WorldMapType.WorldMapType_Maze && WorldMapUtil.GetCurMapInfo().Type != WorldMapType.WorldMapType_Maze2)
		{
			_1 = WorldMapUtil.GetCurMapInfo().ReturnWorldMapId;
		}
		if (_1 == 0)
		{
			EnterMapType = EnterMapType.World;
			m_stateMachine.EnterWorldMap(_1, _1, _1, _1);
			return;
		}
		Singleton<HappeningManager>.Instance.ChangeWorldMap(_1, WorldMapPipeType.MapChange, delegate
		{
			EnterMapType = EnterMapType.World;
			m_stateMachine.EnterWorldMap(_1, _1, _1, _1);
		});
	}

	public void EnterCamp(Func<bool> _1 = null)
	{
		EnterMapType = EnterMapType.Camp;
		m_stateMachine.EnterCamp(_1);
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

	public void EnterMLScene(int _1, UIIntent _1 = null)
	{
		EnterMapType = EnterMapType.MLSceneMap;
		m_stateMachine.EnterMLSceneMap(_1, _1);
	}

	public bool FirstEnterXianJianCamp(Func<bool> _1 = null)
	{
		int num = 16;
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		if (configDataWorldMapInfo == null)
		{
			Debug.LogError("in OnShowCampActivity, conf Error !");
			return false;
		}
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024cWD(configDataWorldMapInfo.StartWayPoint);
		int firstXianJianEventId = WorldMapUtil.GetFirstXianJianEventId();
		bool flag = false;
		if (!m_playerContext.GamePlayer._0024dWD(firstXianJianEventId) && wayPointInfo != null)
		{
			flag = true;
			OperationalActivityType operationalActivityType = configDataWorldMapInfo.Type._0024jnb();
			if (operationalActivityType != OperationalActivityType.OperationalActivityType_None && m_playerContext.GamePlayer is GamePlayerBase gamePlayerBase && !gamePlayerBase._0024BZD(operationalActivityType))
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

	public bool EnterActivityCamp(int _1 = 0, Func<bool> _1 = null, UIIntent _1 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == _1)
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
					if (configDataUnrealSeaLevelInfo != null && !PlayerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID) && !OperateActivityUIUtil.IsActivityRunning(OperateActivityUIUtil.GetActivityInfo(_1)))
					{
						TipWindowUITask.ShowTipWindow(7311, TipWindowUITask.TipType.Normal);
						return false;
					}
				}
			}
		}
		EnterMapType = EnterMapType.ActivityCamp;
		m_stateMachine.EnterActivityCampMap(_1, _1, _1);
		return true;
	}

	public IEnumerator OnReleaseAssetWhenEnterCamp(Action _1 = null)
	{
		MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool();
		yield return null;
		yield return ResourceManager.Instance.UnloadUnusedAssetDirectWithoutBundle();
		if (_1 != null)
		{
			_1();
			_1 = null;
		}
	}

	protected override void OnMemoryWarning()
	{
		if (!DeviceInfoRatingHelper._0024mNb() || Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (!(realtimeSinceStartup - m_lastLowMemoryUnloadTime < 180f))
		{
			m_lastLowMemoryUnloadTime = realtimeSinceStartup;
			MonoSingleton<UITaskPoolManager>.Instance._0024eqb();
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

	public void StartUnLoadUnUseAssetWithoutBundle(Action _1)
	{
		m_corutineHelper.StartCorutine(OnReleaseAssetWhenEnterCamp(_1));
	}

	private IEnumerator ReleaseUnUsedAsset()
	{
		MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool();
		yield return null;
		ResourceManager.Instance.UnloadUnusedResourceAll();
		yield return null;
		ResourceManager.Instance.CleanUnusedAssetsCache();
	}

	public void EnterXianJianMap(bool _1 = true, Action _1 = null)
	{
		EnterMapType = EnterMapType.XianJianMap;
		m_stateMachine.EnterXianJianMap(_1, _1);
	}

	public void EnterBaoQTMap(bool _1 = true, Action _1 = null)
	{
		EnterMapType = EnterMapType.BaoQingTian;
		m_stateMachine.EnterBaoQingTianMap(_1, _1);
	}

	public void EnterBaoQT(UIIntent _1)
	{
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BaoQingTianFirstWayPointId);
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024cWD(num);
		int firstWayPointEvent = WorldMapUtil.GetHappeningEventIdOnWayPoint(num);
		if (firstWayPointEvent != 0 && wayPointInfo != null && !m_playerContext.GamePlayer._0024dWD(firstWayPointEvent))
		{
			EnterBaoQTMap(_1: true, () =>
			{
				Singleton<HappeningManager>.Instance.StartWaypointEvent(firstWayPointEvent, wayPointInfo, null);
			});
		}
		else
		{
			BaoQTBookUITask.StartUITask(_1);
		}
	}

	public void EnterMidAutomn(int _1, int _1 = 1, Action _1 = null)
	{
		EnterMapType = EnterMapType.MidAutumn;
		m_stateMachine.EnterMidAutumnMap(_1, _1, _1);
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

	public void EnterMazeMap(bool _1 = true, Action _1 = null)
	{
		EnterMapType = EnterMapType.NewStrangeMaze;
		m_stateMachine.EnterStrangeMazeMap(_1, _1);
	}

	public void StartFirstWayPointEvent()
	{
		StartWayPointScenario(WorldMapUtil.GetFirstWayPointEventId(), 20100100, WorldMapUtil.GetFirstWayPointId());
	}

	public void StartWayPointScenario(int _1, int _1, int _1)
	{
		WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(_1, null);
		Happening happening = Singleton<HappeningManager>.Instance.Happening;
		happening.Clear();
		WayPointInfo wayPointInfo = PlayerContext.GamePlayer._0024cWD(_1);
		happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, wayPointEventInfo, wayPointInfo, null, wayPointEventInfo.m_battleSceneId);
		happening.SetBattleAfter(BattleType.BattleType_WayPointEvent, wayPointEventInfo.m_battleSceneId, wayPointEventInfo.m_dialogInfoAfter, wayPointEventInfo.m_videoAfter);
		WayPointEventStartNetTask wayPointEventStartNetTask = new WayPointEventStartNetTask(_1, _1);
		wayPointEventStartNetTask.EventOnStop += (Task task) =>
		{
			WayPointEventStartNetTask wayPointEventStartNetTask2 = task as WayPointEventStartNetTask;
			if (wayPointEventStartNetTask2 != null && wayPointEventStartNetTask2.Result == 0)
			{
				Singleton<BattleManager>.Instance.StartBattle(_1);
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
		int num = MonoSingleton<UITaskPoolManager>.Instance.RunningAndPausedTaskLst.FindLastIndex((string text) =>
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(text);
			if (!(uITaskBase.CurrentIntent is UIIntentReturnable))
			{
				return false;
			}
			string text2 = uITaskBase.CurrentIntent.TargetTaskName;
			UIIntent prevTaskIntent = ((UIIntentReturnable)uITaskBase.CurrentIntent).PrevTaskIntent;
			while (prevTaskIntent is UIIntentReturnable && prevTaskIntent.TargetTaskName != typeof(WorldMapUITask).Name)
			{
				if (prevTaskIntent.TargetTaskName == typeof(SelectCardUITask).Name)
				{
					return false;
				}
				text2 = text2 + "/" + prevTaskIntent.TargetTaskName;
				if (prevTaskIntent.TargetTaskName == typeof(ActivityIntegrationEntryUITask).Name)
				{
					Debug.Log("BeforeStopOutOfBattleUITask Exit: " + text2);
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

	public void BattleReturn(EReturnTarget _1)
	{
		switch (_1)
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
			if (CampCharacterActivityEntry.IsSpringFestivalActivityOpen(_1: true))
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

	public void AlignCommonSkillDescCtrl(RectTransform _1)
	{
		if (!(null == m_commonSkillDescCtrl))
		{
			RectTransform component = m_commonSkillDescCtrl.m_detail.GetComponent<RectTransform>();
			LayoutRebuilder.ForceRebuildLayoutImmediate(component);
			component.anchoredPosition = new Vector2(GetAnchorPosx(_1, component), component.anchoredPosition.y);
		}
	}

	public void AlignCommonSkillDescCtrl(Vector2 _1)
	{
		if (!(null == m_commonSkillDescCtrl))
		{
			m_commonSkillDescCtrl.m_detail.GetComponent<RectTransform>().anchoredPosition = _1;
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

	public BattleSkillDescItemUIController GetBattleSkillDescCtrl(RectTransform _1)
	{
		if (null == m_autoBattleSkillDescCtrl)
		{
			m_autoBattleSkillDescCtrl = BattleSkillDescItemUIController.Create(m_mainCtrl.transform);
		}
		RectTransform component = m_autoBattleSkillDescCtrl.GetComponent<RectTransform>();
		component.anchoredPosition = new Vector2(GetAnchorPosx(_1, component), component.anchoredPosition.y);
		return m_autoBattleSkillDescCtrl;
	}

	public BattleSkillDescItemUIController GetBattleSkillDescCtrl(Vector2 _1)
	{
		if (null == m_autoBattleSkillDescCtrl)
		{
			m_autoBattleSkillDescCtrl = BattleSkillDescItemUIController.Create(m_mainCtrl.transform);
		}
		m_autoBattleSkillDescCtrl.GetComponent<RectTransform>().anchoredPosition = _1;
		return m_autoBattleSkillDescCtrl;
	}

	public BuffDescItemUIController GetBattleBufDescCtrl(RectTransform _1)
	{
		if (null == m_autoBattleBufDescCtrl)
		{
			m_autoBattleBufDescCtrl = BuffDescItemUIController.Create(m_mainCtrl.transform);
		}
		RectTransform bufMainRoot = m_autoBattleBufDescCtrl.m_bufMainRoot;
		bufMainRoot.anchoredPosition = new Vector2(GetAnchorPosx(_1, bufMainRoot), bufMainRoot.anchoredPosition.y);
		return m_autoBattleBufDescCtrl;
	}

	public BuffDescItemUIController GetBattleBufDescCtrl(Vector2 _1)
	{
		if (null == m_autoBattleBufDescCtrl)
		{
			m_autoBattleBufDescCtrl = BuffDescItemUIController.Create(m_mainCtrl.transform);
		}
		m_autoBattleBufDescCtrl.m_bufMainRoot.anchoredPosition = _1;
		return m_autoBattleBufDescCtrl;
	}

	private float GetAnchorPosx(RectTransform _1, RectTransform _1)
	{
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = m_mainCtrl.transform.worldToLocalMatrix;
		_1.GetWorldCorners(m_corners);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(m_corners[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		Bounds bounds = new Bounds(vector, Vector3.zero);
		bounds.Encapsulate(vector2);
		float num = bounds.center.x - bounds.size.x / 2f - (1f - _1.pivot.x) * _1.rect.width;
		float num2 = bounds.center.x + bounds.size.x / 2f + _1.pivot.x * _1.rect.width;
		if (!(Mathf.Abs(num) < Mathf.Abs(num2)))
		{
			return num2;
		}
		return num;
	}

	public static Vector2 GetAlignAnchorPos(RectTransform _1, Vector3 _1, bool _1 = false, bool _1 = false)
	{
		if (null == _1 || null == _1.parent || Instance == null)
		{
			return Vector2.zero;
		}
		Vector3 vector = _1.parent.worldToLocalMatrix.MultiplyPoint3x4(_1);
		Vector2 anchoredPosition = _1.anchoredPosition;
		Vector2 vector2 = anchoredPosition;
		if (_1)
		{
			vector2.x = vector.x;
		}
		else if (_1)
		{
			vector2.y = vector.y;
		}
		else
		{
			vector2 = vector;
		}
		_1.anchoredPosition = vector2;
		Vector3 vector3 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector4 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = Instance.m_mainCtrl.transform.worldToLocalMatrix;
		Vector3[] array = new Vector3[4];
		_1.GetWorldCorners(array);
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
		_1.anchoredPosition = anchoredPosition;
		return vector2;
	}

	public void OnSoulItemChangeCb_AutoMark(BagItem _1)
	{
		SoulItemInfo soulItemInfo = _1 as SoulItemInfo;
		Debug.LogWarning("soulfilterplan auto enter.ID=" + ((soulItemInfo == null) ? "null" : soulItemInfo.InstanceId.ToString()) + " IsLocked=" + (soulItemInfo?.IsLocked ?? false) + " PreDiscard=" + (soulItemInfo?.PreDiscard ?? false));
		if (soulItemInfo == null || soulItemInfo.IsLocked || soulItemInfo.PreDiscard || _1.m_count <= 0 || _1.ItemConfig == null)
		{
			return;
		}
		IEnumerable<SoulFilterPlanInfo> enumerable = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024tcD() : null);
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
			Debug.LogWarning("soulfilterplan auto batch.Action=Discard InstanceIds=[" + string.Join(",", m_discardIds.Select((long num) => num.ToString()).ToArray()) + "]");
			ItemDiscardNetTask itemDiscardNetTask = new ItemDiscardNetTask(m_discardIds, _1: true);
			itemDiscardNetTask.EventOnStop += (Task task) =>
			{
				if (task is ItemDiscardNetTask { Result: 0 })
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
		Debug.LogWarning("soulfilterplan auto batch.Action=Lock InstanceIds=[" + string.Join(",", m_markIds.Select((long num) => num.ToString()).ToArray()) + "]");
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(m_markIds, _1: true);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { Result: 0 })
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulFilterPlanTip7, TipWindowUITask.TipType.Loop);
			}
		};
		itemLockNetTask.Start();
		m_markIds.Clear();
	}
}
