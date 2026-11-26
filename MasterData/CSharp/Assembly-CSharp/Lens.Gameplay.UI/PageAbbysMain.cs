using System;
using System.Collections.Generic;
using System.Threading;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Azur.Perf;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysMain")]
public class PageAbbysMain : Page, IEscSystem, IUISystem, ITopBarRefreshable, ICheckable
{
	protected const string TXT_NEWBEE_ENTRY = "txt_newbeeEntry";

	protected const string TXT_RECIDENT_ENTRY = "txt_recidentEntry";

	protected const string TXT_ROTATION_ENTRY = "txt_rotationEntry";

	protected const string TXT_LAST_TIME = "txt_lastTime";

	protected const string GO_LAST_TIME_BOX = "go_lastTimeBox";

	protected const string GO_RECIDENT_LOCK = "go_recidentLock";

	protected const string GO_ROTATION_LOCK = "go_rotationLock";

	protected const string BTN_NEWBEE = "btn_newbee";

	protected const string BTN_RECIDENT = "btn_recident";

	protected const string BTN_ROTATION = "btn_rotation";

	protected const string BTN_EXCHANGE_SHOP = "btn_exchangeShop";

	protected const string TXT_NEWBEE_STAR = "txt_newbeeStar";

	protected const string TXT_RECIDENT_STAR = "txt_recidentStar";

	protected const string TXT_ROTATION_STAR = "txt_rotationStar";

	protected const string GO_STAR_NEWBEE = "go_starNewbee";

	protected const string GO_STAR_RECIDENT = "go_starRecident";

	protected const string GO_STAR_ROTATION = "go_starRotation";

	protected const string GO_RECIDENT_LOCK_ICON = "go_recidentLockIcon";

	protected const string GO_RECIDENT_UN_LOCK_ICON = "go_recidentUnLockIcon";

	protected const string GO_ROTATIONLOCK_ICON = "go_rotationlockIcon";

	protected const string GO_ROTATION_UNLOCK_ICON = "go_rotationUnlockIcon";

	protected const string GO_RECIDENT_LOCK_TXT = "go_recidentLockTxt";

	protected const string GO_ROTATION_LOCK_TXT = "go_rotationLockTxt";

	protected const string ROTATION_NOT_OPEN_ICON = "RotationNotOpenIcon";

	protected const string GO_HIT_MASK = "go_hitMask";

	protected const string GO_FULL_PASS_NEWBEE = "go_fullPassNewbee";

	protected const string GO_FULL_PASS_RECIDENT = "go_fullPassRecident";

	protected const string GO_FULL_PASS_ROTATION = "go_fullPassRotation";

	protected const string POS_NEWBEE_MODE_ENTRY = "pos_newbeeModeEntry";

	protected const string POS_RECIDENT_MODE_ENTRY = "pos_recidentModeEntry";

	protected const string POS_ROTATION_MODE_ENTRY = "pos_rotationModeEntry";

	protected const string BTN_NEWBEE_POINT_ENTER = "btn_newbeePointEnter";

	protected const string BTN_RECIDENT_POINT_ENTER = "btn_recidentPointEnter";

	protected const string BTN_ROTATION_POINT_ENTER = "btn_rotationPointEnter";

	protected const string TXT_SELECT_NEWBEE_ENTRY = "txt_selectNewbeeEntry";

	protected const string TXT_SELECT_RECIDENT_ENTRY = "txt_selectRecidentEntry";

	protected const string TXT_SELECT_ROTATION_ENTRY = "txt_selectRotationEntry";

	protected const string TXT_SELECT_NEWBEE_STAR = "txt_selectNewbeeStar";

	protected const string TXT_SELECT_RECIDENT_STAR = "txt_selectRecidentStar";

	protected const string TXT_SELECT_ROTATION_STAR = "txt_selectRotationStar";

	protected const string TXT_SELECT_ROTATION_TIME = "txt_selectRotationTime";

	protected const string GO_LAST_TIME_BOX_SELECTED = "go_lastTimeBoxSelected";

	protected const string GO_STAR_ROTATION_SELECTED = "go_starRotationSelected";

	protected const string GO_STAR_NEWER_SELECTED = "go_starNewerSelected";

	protected const string GO_STAR_RECIDENT_SELECTED = "go_starRecidentSelected";

	protected const string BTN_MASK_HIT = "btn_maskHit";

	protected LTextMeshProUGUIBinderWrap<string> m_txtNewbeeEntry;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecidentEntry;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRotationEntry;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLastTime;

	protected GameObjectBinderWrapBool m_goLastTimeBox;

	protected GameObjectBinderWrapBool m_goRecidentLock;

	protected GameObjectBinderWrapBool m_goRotationLock;

	protected LButtonBinderWrap<UnityAction> m_btnNewbee;

	protected LButtonBinderWrap<UnityAction> m_btnRecident;

	protected LButtonBinderWrap<UnityAction> m_btnRotation;

	protected LButtonBinderWrap<UnityAction> m_btnExchangeShop;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNewbeeStar;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecidentStar;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRotationStar;

	protected GameObjectBinderWrapBool m_goStarNewbee;

	protected GameObjectBinderWrapBool m_goStarRecident;

	protected GameObjectBinderWrapBool m_goStarRotation;

	protected GameObjectBinderWrapBool m_goRecidentLockIcon;

	protected GameObjectBinderWrapBool m_goRecidentUnLockIcon;

	protected GameObjectBinderWrapBool m_goRotationlockIcon;

	protected GameObjectBinderWrapBool m_goRotationUnlockIcon;

	protected LTextMeshProUGUIBinderWrapColor m_goRecidentLockTxt;

	protected LTextMeshProUGUIBinderWrapColor m_goRotationLockTxt;

	protected GameObjectBinderWrapBool m_rotationNotOpenIcon;

	protected GameObjectBinderWrapBool m_goHitMask;

	protected GameObjectBinderWrapBool m_goFullPassNewbee;

	protected GameObjectBinderWrapBool m_goFullPassRecident;

	protected GameObjectBinderWrapBool m_goFullPassRotation;

	protected RectTransformBinderWrapVector3 m_posNewbeeModeEntry;

	protected RectTransformBinderWrapVector3 m_posRecidentModeEntry;

	protected RectTransformBinderWrapVector3 m_posRotationModeEntry;

	protected LButtonBinderWrap<UnityAction> m_btnNewbeePointEnter;

	protected LButtonBinderWrap<UnityAction> m_btnRecidentPointEnter;

	protected LButtonBinderWrap<UnityAction> m_btnRotationPointEnter;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectNewbeeEntry;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectRecidentEntry;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectRotationEntry;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectNewbeeStar;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectRecidentStar;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectRotationStar;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectRotationTime;

	protected GameObjectBinderWrapBool m_goLastTimeBoxSelected;

	protected GameObjectBinderWrapBool m_goStarRotationSelected;

	protected GameObjectBinderWrapBool m_goStarNewerSelected;

	protected GameObjectBinderWrapBool m_goStarRecidentSelected;

	protected LButtonBinderWrap<UnityAction> m_btnMaskHit;

	protected const string NEWBEE_REDDOT = "newbeeReddot";

	protected const string RECIDENT_REDDOT = "recidentReddot";

	protected const string ROTATION_REDDOT = "rotationReddot";

	protected const string ABBYS_SHOP_REDDOT = "abbysShopReddot";

	protected const string ANI_NEWBEE_MODE_ENTRY = "ani_newbeeModeEntry";

	protected const string ANI_RECIDENT_MODE_ENTRY = "ani_recidentModeEntry";

	protected const string ANI_ROTATION_MODE_ENTRY = "ani_rotationModeEntry";

	protected const string ENTRYS = "entrys";

	protected const string ANI_MAIN = "ani_Main";

	protected RectTransform m_newbeeReddot;

	protected RectTransform m_recidentReddot;

	protected RectTransform m_rotationReddot;

	protected RectTransform m_abbysShopReddot;

	protected Animator m_aniNewbeeModeEntry;

	protected Animator m_aniRecidentModeEntry;

	protected Animator m_aniRotationModeEntry;

	protected RectTransform m_entrys;

	protected Animation m_aniMain;

	private TimerComponent m_timer;

	private OnTimer m_showEntryUICallback;

	private AbbysStore m_abbysStore;

	private PageAbbysMainOptions m_option;

	private AbyssModeType m_currentHoverMode;

	private AbyssModeType m_currentAbbysMode;

	private TimelineModule m_timeline;

	private bool m_isForcePlay;

	private bool m_isInTop;

	private int m_coverCleanLv = 1;

	private const string TIMER_COUNTDOWN = "TIMER_COUNTDOWN";

	private const string TIMELINE_START_NEWBEE = "TIMELINE_START_NEWBEE";

	private const string TIMELINE_START_RECIDENT = "TIMELINE_START_RECIDENT";

	private const string TIMELINE_START_ROTATION = "TIMELINE_START_ROTATION";

	private const string ANIMATION_MAINUI_TIMER = "ANIMATION_MAINUI_TIMER";

	private const string TIMELINE_ENTER = "TIMELINE_ENTER";

	private const string HIDE_ENTRY_UI = "HIDE_ENTRY_UI";

	private const string SHOW_ENTRY_UI_DELAY = "SetEntryUIShowDelay";

	private const string ENTRY_POS_SYNC_TIMER = "ENTRY_POS_SYNC_TIMER";

	private const string FIRST_ENTER = "FIRST_ENTER";

	private const string ScenePath = "Assets/ResourcesAssets/Program/UIScene/Standlone/Event/pre_pageabbysaain_ui_01.prefab";

	private const string MobileScenePath = "Assets/ResourcesAssets/Program/UIScene/Mobile/Event/pre_pageabbysaain_ui_01.prefab";

	private bool m_isTimelineLoading;

	private Dictionary<AbyssModeType, Animator> m_entry3DAnimators;

	private Dictionary<AbyssModeType, GameObject> m_entryDarkBlock;

	private bool m_isLocalFirstEnter;

	private bool m_isGlobalFirstEnter;

	private bool m_playStar1Anim;

	private bool m_newBeeReddotState;

	private bool m_recidentReddotState;

	private bool m_rotationReddotState;

	private bool m_blockTouch;

	private bool m_isOpeningLevel;

	private bool m_skipDirectEnterOnRotationRefresh;

	private Vector2 anpos_tmp = Vector2.zero;

	public override void BindComponent()
	{
		base.BindComponent();
		m_newbeeReddot = bind.GetComponent<RectTransform>("newbeeReddot");
		m_recidentReddot = bind.GetComponent<RectTransform>("recidentReddot");
		m_rotationReddot = bind.GetComponent<RectTransform>("rotationReddot");
		m_abbysShopReddot = bind.GetComponent<RectTransform>("abbysShopReddot");
		m_aniNewbeeModeEntry = bind.GetComponent<Animator>("ani_newbeeModeEntry");
		m_aniRecidentModeEntry = bind.GetComponent<Animator>("ani_recidentModeEntry");
		m_aniRotationModeEntry = bind.GetComponent<Animator>("ani_rotationModeEntry");
		m_entrys = bind.GetComponent<RectTransform>("entrys");
		m_aniMain = bind.GetComponent<Animation>("ani_Main");
		m_txtNewbeeEntry = new LTextMeshProUGUIBinderWrap<string>("txt_newbeeEntry", bind);
		m_txtRecidentEntry = new LTextMeshProUGUIBinderWrap<string>("txt_recidentEntry", bind);
		m_txtRotationEntry = new LTextMeshProUGUIBinderWrap<string>("txt_rotationEntry", bind);
		m_txtLastTime = new LTextMeshProUGUIBinderWrap<string>("txt_lastTime", bind);
		m_goLastTimeBox = new GameObjectBinderWrapBool("go_lastTimeBox", bind);
		m_goRecidentLock = new GameObjectBinderWrapBool("go_recidentLock", bind);
		m_goRotationLock = new GameObjectBinderWrapBool("go_rotationLock", bind);
		m_btnNewbee = new LButtonBinderWrap<UnityAction>("btn_newbee", bind);
		m_btnRecident = new LButtonBinderWrap<UnityAction>("btn_recident", bind);
		m_btnRotation = new LButtonBinderWrap<UnityAction>("btn_rotation", bind);
		m_btnExchangeShop = new LButtonBinderWrap<UnityAction>("btn_exchangeShop", bind);
		m_txtNewbeeStar = new LTextMeshProUGUIBinderWrap<string>("txt_newbeeStar", bind);
		m_txtRecidentStar = new LTextMeshProUGUIBinderWrap<string>("txt_recidentStar", bind);
		m_txtRotationStar = new LTextMeshProUGUIBinderWrap<string>("txt_rotationStar", bind);
		m_goStarNewbee = new GameObjectBinderWrapBool("go_starNewbee", bind);
		m_goStarRecident = new GameObjectBinderWrapBool("go_starRecident", bind);
		m_goStarRotation = new GameObjectBinderWrapBool("go_starRotation", bind);
		m_goRecidentLockIcon = new GameObjectBinderWrapBool("go_recidentLockIcon", bind);
		m_goRecidentUnLockIcon = new GameObjectBinderWrapBool("go_recidentUnLockIcon", bind);
		m_goRotationlockIcon = new GameObjectBinderWrapBool("go_rotationlockIcon", bind);
		m_goRotationUnlockIcon = new GameObjectBinderWrapBool("go_rotationUnlockIcon", bind);
		m_goRecidentLockTxt = new LTextMeshProUGUIBinderWrapColor("go_recidentLockTxt", bind);
		m_goRotationLockTxt = new LTextMeshProUGUIBinderWrapColor("go_rotationLockTxt", bind);
		m_rotationNotOpenIcon = new GameObjectBinderWrapBool("RotationNotOpenIcon", bind);
		m_goHitMask = new GameObjectBinderWrapBool("go_hitMask", bind);
		m_goFullPassNewbee = new GameObjectBinderWrapBool("go_fullPassNewbee", bind);
		m_goFullPassRecident = new GameObjectBinderWrapBool("go_fullPassRecident", bind);
		m_goFullPassRotation = new GameObjectBinderWrapBool("go_fullPassRotation", bind);
		m_posNewbeeModeEntry = new RectTransformBinderWrapVector3("pos_newbeeModeEntry", bind);
		m_posRecidentModeEntry = new RectTransformBinderWrapVector3("pos_recidentModeEntry", bind);
		m_posRotationModeEntry = new RectTransformBinderWrapVector3("pos_rotationModeEntry", bind);
		m_btnNewbeePointEnter = new LButtonBinderWrap<UnityAction>("btn_newbeePointEnter", bind);
		m_btnRecidentPointEnter = new LButtonBinderWrap<UnityAction>("btn_recidentPointEnter", bind);
		m_btnRotationPointEnter = new LButtonBinderWrap<UnityAction>("btn_rotationPointEnter", bind);
		m_txtSelectNewbeeEntry = new LTextMeshProUGUIBinderWrap<string>("txt_selectNewbeeEntry", bind);
		m_txtSelectRecidentEntry = new LTextMeshProUGUIBinderWrap<string>("txt_selectRecidentEntry", bind);
		m_txtSelectRotationEntry = new LTextMeshProUGUIBinderWrap<string>("txt_selectRotationEntry", bind);
		m_txtSelectNewbeeStar = new LTextMeshProUGUIBinderWrap<string>("txt_selectNewbeeStar", bind);
		m_txtSelectRecidentStar = new LTextMeshProUGUIBinderWrap<string>("txt_selectRecidentStar", bind);
		m_txtSelectRotationStar = new LTextMeshProUGUIBinderWrap<string>("txt_selectRotationStar", bind);
		m_txtSelectRotationTime = new LTextMeshProUGUIBinderWrap<string>("txt_selectRotationTime", bind);
		m_goLastTimeBoxSelected = new GameObjectBinderWrapBool("go_lastTimeBoxSelected", bind);
		m_goStarRotationSelected = new GameObjectBinderWrapBool("go_starRotationSelected", bind);
		m_goStarNewerSelected = new GameObjectBinderWrapBool("go_starNewerSelected", bind);
		m_goStarRecidentSelected = new GameObjectBinderWrapBool("go_starRecidentSelected", bind);
		m_btnMaskHit = new LButtonBinderWrap<UnityAction>("btn_maskHit", bind);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.abyssMgr.isInAbyss)
		{
			return false;
		}
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70001 }, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", cond.ShowMsg());
			}
			AzurWorld.ConditionMgr.Free(condId);
			return false;
		}
		AzurWorld.ConditionMgr.Free(condId);
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDWordsTable.GetValue("notice_cannot_goscene3");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			}
			return false;
		}
		return AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1700);
	}

	private void ShowTouchMask(bool block)
	{
		m_blockTouch = block;
		m_goHitMask.Value = m_blockTouch;
		AzurWorld.IntegrateMgr.TopBarModule.SetInteractable(!m_blockTouch);
	}

	private bool IsTimelineDuring()
	{
		if (m_timeline != null)
		{
			if (m_timeline.IsTransition())
			{
				return true;
			}
			if (m_timeline.CurClipName == GetTimelineClipNameByMode(AbyssModeType.AbyssModeNewer) || m_timeline.CurClipName == GetTimelineClipNameByMode(AbyssModeType.AbyssModePersistant) || m_timeline.CurClipName == GetTimelineClipNameByMode(AbyssModeType.AbyssModeRotation))
			{
				return true;
			}
		}
		return false;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_coverCleanLv = MemoryCachePolicy.sceneCoverCleanLv;
		if (m_coverCleanLv < 1)
		{
			m_coverCleanLv = 1;
		}
		AudioManager.Play("Play_Music_GamePlay_Abyss_Loading");
		AzurWorld.IntegrateMgr.TopBarModule?.SetResourceVisible(isShow: true);
		m_isInTop = true;
		m_isForcePlay = false;
		m_isLocalFirstEnter = true;
		m_isOpeningLevel = false;
		bool flag = m_skipDirectEnterOnRotationRefresh || (m_option != null && m_option.ShowRotationResetNotice);
		m_skipDirectEnterOnRotationRefresh = false;
		m_isGlobalFirstEnter = GameUtil.GetLocalBoolValue("FIRST_ENTER");
		SetEntryUIShow(isShow: false);
		AnimHideMainUI();
		ShowTouchMask(block: false);
		m_currentAbbysMode = AbyssModeType.AbyssModeNull;
		AzurWorld.RedDotMgr.BindRedDotRenderer($"Abbys_Mode{1}", m_newbeeReddot.gameObject);
		AzurWorld.RedDotMgr.BindRedDotRenderer($"Abbys_Mode{2}", m_recidentReddot.gameObject);
		AzurWorld.RedDotMgr.BindRedDotRenderer($"Abbys_Mode{3}", m_rotationReddot.gameObject);
		AzurWorld.RedDotMgr.BindRedDotRenderer("Abbys_AbbysMainShop", m_abbysShopReddot.gameObject);
		m_abbysStore.ReqLevelData(() =>
		{
			if ((bool)gameObject)
			{
				RefreshUI();
				TryShowInterRoomProgressTipAsync().Forget();
			}
		});
		RefreshUI();
		if (m_option != null && m_option.abbysMode != AbyssModeType.AbyssModeNull)
		{
			OpenLevelSelectByMode(m_option.abbysMode, skipTimeline: true);
			if (m_currentAbbysMode != AbyssModeType.AbyssModeNull)
			{
				m_playStar1Anim = false;
				return;
			}
		}
		else if (!flag && !m_abbysStore.HasInterRoomProgress() && !m_abbysStore.RotationRefreshFlag)
		{
			AbyssModeType currentDirectEnterMode = m_abbysStore.GetCurrentDirectEnterMode();
			if (currentDirectEnterMode != AbyssModeType.AbyssModeNull)
			{
				OpenLevelSelectByMode(currentDirectEnterMode, skipTimeline: true);
				if (m_currentAbbysMode != AbyssModeType.AbyssModeNull)
				{
					m_playStar1Anim = false;
					return;
				}
			}
		}
		if (m_timeline == null || !m_timeline.IsInitialized)
		{
			UIManager.OpenCutin(1);
		}
		else
		{
			UIManager.CloseCutin();
		}
		InitTimeline();
		UISceneManager.SetUISceneEntryType(EUISceneType.AbbysMain);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
		AudioManager.Play("Stop_Music_GamePlay_Abyss_Loading");
		m_currentAbbysMode = AbyssModeType.AbyssModeNull;
		if (m_isOpeningLevel)
		{
			UIManager.CloseCutin("pageAbbysLevel");
		}
		m_isOpeningLevel = false;
		m_skipDirectEnterOnRotationRefresh = false;
		RemoveAllTimers();
		UnRegisterEvents();
		DestroyTimeline(isforce: true);
		ShowTouchMask(block: false);
	}

	public override void Destroy()
	{
		m_timeline = null;
		UISceneManager.SetSceneVisible();
		DestroyTimeline(isforce: true);
		base.Destroy();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!m_isLocalFirstEnter)
		{
			AnimHideMainUI();
		}
		_ = m_timeline;
		bool flag = !m_isOpeningLevel && (m_currentAbbysMode == AbyssModeType.AbyssModeNull || UIManager.IsPageInStackTop(name));
		if (flag && m_timeline == null)
		{
			if (!m_isLocalFirstEnter)
			{
				UIManager.OpenCutin(1);
			}
			m_isForcePlay = true;
			InitTimeline();
		}
		else if (flag && !m_isLocalFirstEnter && m_timeline.IsInitialized)
		{
			m_timeline.ClearPlayback();
			m_timeline.SetVisible(visible: true, replayCurrentClip: true);
			OnTimelineLoaded();
			UISceneManager.SetSceneVisible();
			UIManager.CloseCutin();
		}
		m_isLocalFirstEnter = false;
		RefreshReddot();
		GameUtil.SetLocalBoolValue("FIRST_ENTER", flag: false);
		UISceneManager.SetUISceneEntryType(EUISceneType.AbbysMain);
		m_newBeeReddotState = m_newbeeReddot.gameObject.activeSelf;
		m_recidentReddotState = m_recidentReddot.gameObject.activeSelf;
		m_rotationReddotState = m_rotationReddot.gameObject.activeSelf;
	}

	public override void OnHide()
	{
		base.OnHide();
		m_timer.RemoveTimer("SetEntryUIShowDelay");
		m_timeline?.SetVisible(visible: false);
		m_newbeeReddot.gameObject.SetActive(m_newBeeReddotState);
		m_recidentReddot.gameObject.SetActive(m_recidentReddotState);
		m_rotationReddot.gameObject.SetActive(m_rotationReddotState);
		SetEntryUIShow(isShow: false);
	}

	private void SetEntryUIShow(bool isShow)
	{
		m_aniNewbeeModeEntry.gameObject.SetActive(isShow);
		m_aniRecidentModeEntry.gameObject.SetActive(isShow);
		m_aniRotationModeEntry.gameObject.SetActive(isShow);
	}

	private void OnShowEntryUI(float deltaTime)
	{
		if (isShowed && m_isInTop && !m_isOpeningLevel)
		{
			SetEntryUIShow(isShow: true);
			if (InputManager.IsEnableGamePad && (bool)navigationBinding && UIPageAreaStateMachine.instance.CurrentState is PageAreaState { navigationPageArea: var navigationPageArea } pageAreaState && !(navigationPageArea?.parent != navigationBinding))
			{
				navigationBinding.EnableAndSelectArea(pageAreaState.areaName);
			}
		}
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		if (m_abbysStore.RotationRefreshFlag)
		{
			JudgeBackToSelf();
		}
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage.name == name)
		{
			m_isInTop = true;
			return;
		}
		if (UIManager.GetPageConfig(topPage.name).mode == EUIMode.Coexist)
		{
			m_isInTop = true;
			return;
		}
		m_isInTop = false;
		CheckCoverClean();
	}

	private void CheckCoverClean()
	{
		if (topLv >= m_coverCleanLv)
		{
			DestroyTimeline(isforce: false);
		}
	}

	private void RefreshReddot()
	{
		AzurWorld.RedDotMgr.RefreshRedDot($"Abbys_Mode{1}");
		AzurWorld.RedDotMgr.RefreshRedDot($"Abbys_Mode{2}");
		AzurWorld.RedDotMgr.RefreshRedDot($"Abbys_Mode{3}");
		AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustAbbys");
	}

	private void DestroyTimeline(bool isforce)
	{
		if (m_timeline != null && (isforce || !m_isTimelineLoading))
		{
			m_isForcePlay = false;
			m_isTimelineLoading = false;
			if (m_timer != null)
			{
				m_timer.RemoveTimer("ENTRY_POS_SYNC_TIMER");
			}
			if (m_timeline != null)
			{
				m_timeline.Destroy();
				RemoveModule<TimelineModule>();
				m_timeline = null;
			}
			if (m_entryDarkBlock != null)
			{
				m_entryDarkBlock.Clear();
				m_entryDarkBlock = null;
			}
			if (m_entry3DAnimators != null)
			{
				m_entry3DAnimators.Clear();
				m_entry3DAnimators = null;
			}
			UISceneManager.SetSceneVisible();
		}
	}

	public override void Created()
	{
		InitFields();
		InitUIEvents();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		m_option = null;
		if (options != null)
		{
			if (options is PageAbbysMainOptions option)
			{
				m_option = option;
			}
			m_playStar1Anim = m_option.playStar1Anim;
		}
	}

	private void RegisterEvents()
	{
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.RotationUpdate, OnRotationUpdate);
	}

	private void UnRegisterEvents()
	{
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.RotationUpdate, OnRotationUpdate);
	}

	private void InitFields()
	{
		m_timer = AddComponent<TimerComponent>();
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
	}

	private void InitTimeline()
	{
		if ((m_timeline == null || !m_timeline.IsInitialized) && !m_isTimelineLoading)
		{
			m_timeline = AddModule<TimelineModule>(this);
			m_isTimelineLoading = true;
			string scenePath = (AppConfigManager.IsMobilePlatformForUI ? "Assets/ResourcesAssets/Program/UIScene/Mobile/Event/pre_pageabbysaain_ui_01.prefab" : "Assets/ResourcesAssets/Program/UIScene/Standlone/Event/pre_pageabbysaain_ui_01.prefab");
			m_timeline.InitTimeline(new InitLoadParams
			{
				StateConfigPath = "UI/Abyss/timeline_abyss_stateMachine.asset",
				TimelinePath = "Assets/ResourcesAssets/Timeline/UI/Abyss/Abyss",
				ScenePath = scenePath,
				InitState = (m_playStar1Anim ? "loop1" : "loop2")
			}, OnTimelineLoaded);
			UISceneManager.SetSceneVisible();
		}
	}

	private void InitUIEvents()
	{
		m_btnNewbee.Add = OnClickNewbeeMode;
		m_btnRecident.Add = OnClickRecidentMode;
		m_btnRotation.Add = OnClickRotationMode;
		m_btnExchangeShop.Add = OnClickExchangeShop;
		m_btnNewbeePointEnter.Add = OnPointEnterNewbeeMode;
		m_btnRecidentPointEnter.Add = OnPointEnterRecidentMode;
		m_btnRotationPointEnter.Add = OnPointEnteRotationMode;
		m_btnMaskHit.Add = OnClickHitMask;
	}

	private void OnTimelineLoaded()
	{
		m_isTimelineLoading = false;
		if (m_isOpeningLevel)
		{
			return;
		}
		if (!m_isInTop)
		{
			CheckCoverClean();
			return;
		}
		if (m_isForcePlay)
		{
			m_timeline.Play("loop2");
		}
		else
		{
			m_timeline.Play(m_playStar1Anim ? "loop1" : "loop2");
		}
		InitTimelineData();
		SetCradUIShowAnim();
		m_playStar1Anim = false;
		RefreshEntrysLockState3D();
		if (m_timer.FindTimer("ENTRY_POS_SYNC_TIMER"))
		{
			m_timer.RemoveTimer("ENTRY_POS_SYNC_TIMER");
		}
		m_timer.AddTimer("ENTRY_POS_SYNC_TIMER", SyncEntryPos, 0.02f);
		UIManager.CloseCutin();
		if (m_showEntryUICallback == null)
		{
			m_showEntryUICallback = OnShowEntryUI;
		}
		m_timer.RemoveTimer("SetEntryUIShowDelay");
		m_timer.AddTimerOnce("SetEntryUIShowDelay", m_showEntryUICallback, 0.02f);
	}

	private void SetCradUIShowAnim()
	{
		SetModeBtnAnimStat(show: false, newbee: false, recident: false, rotation: false);
		if (m_timer.FindTimer("ANIMATION_MAINUI_TIMER"))
		{
			m_timer.RemoveTimer("ANIMATION_MAINUI_TIMER");
		}
		if (m_timer.FindTimer("TIMELINE_START_NEWBEE"))
		{
			m_timer.RemoveTimer("TIMELINE_START_NEWBEE");
		}
		if (m_timer.FindTimer("TIMELINE_START_RECIDENT"))
		{
			m_timer.RemoveTimer("TIMELINE_START_RECIDENT");
		}
		if (m_timer.FindTimer("TIMELINE_START_ROTATION"))
		{
			m_timer.RemoveTimer("TIMELINE_START_ROTATION");
		}
		bool isRecidentLock = !m_abbysStore.CheckModeIsUnlock(AbyssModeType.AbyssModePersistant);
		bool flag = !m_abbysStore.CheckRotationModeIsOpen();
		bool flag2 = !flag && !m_abbysStore.CheckModeIsUnlock(AbyssModeType.AbyssModeRotation);
		bool isRotationUnavailable = flag | flag2;
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float interval = 0f;
		if (m_playStar1Anim || m_isGlobalFirstEnter)
		{
			num = 3.43f;
			num2 = 3.55f;
			num3 = 3.78f;
			interval = 3.3f;
		}
		else
		{
			num = 0.33f;
			num2 = 0.41f;
			num3 = 0.7f;
		}
		m_timer.AddTimerOnce("ANIMATION_MAINUI_TIMER", (float _) =>
		{
			TryShowRotationResetNotice();
			m_aniMain.Play("anim_abbys_main_in");
		}, interval);
		m_timer.AddTimerOnce("TIMELINE_START_NEWBEE", (float _) =>
		{
			m_aniNewbeeModeEntry.gameObject.SetActive(value: true);
			m_goFullPassNewbee.Value = m_abbysStore.HasModeAllPass(AbyssModeType.AbyssModeNewer);
			PlayEntryAnim(AbyssModeType.AbyssModeNewer, "Show", isTrigger1: true, "Hover", isTrigger2: false);
		}, num);
		m_timer.AddTimerOnce("TIMELINE_START_RECIDENT", (float _) =>
		{
			m_aniRecidentModeEntry.gameObject.SetActive(value: true);
			m_goFullPassRecident.Value = !isRecidentLock && m_abbysStore.HasModeAllPass(AbyssModeType.AbyssModePersistant);
			PlayEntryAnim(AbyssModeType.AbyssModePersistant, "Show", isTrigger1: true, "Hover", isTrigger2: false);
		}, num2);
		m_timer.AddTimerOnce("TIMELINE_START_ROTATION", (float _) =>
		{
			m_aniRotationModeEntry.gameObject.SetActive(value: true);
			m_goFullPassRotation.Value = !isRotationUnavailable && m_abbysStore.HasModeAllPass(AbyssModeType.AbyssModeRotation);
			PlayEntryAnim(AbyssModeType.AbyssModeRotation, "Show", isTrigger1: true, "Hover", isTrigger2: false);
		}, num3);
	}

	private void SyncEntryPos(float time)
	{
		Vector3 entryUIPos = GetEntryUIPos(AbyssModeType.AbyssModeNewer);
		if (entryUIPos != Vector3.zero)
		{
			m_posNewbeeModeEntry.Value = entryUIPos;
		}
		entryUIPos = GetEntryUIPos(AbyssModeType.AbyssModePersistant);
		if (entryUIPos != Vector3.zero)
		{
			m_posRecidentModeEntry.Value = entryUIPos;
		}
		entryUIPos = GetEntryUIPos(AbyssModeType.AbyssModeRotation);
		if (entryUIPos != Vector3.zero)
		{
			m_posRotationModeEntry.Value = entryUIPos;
		}
	}

	private Vector3 GetEntryUIPos(AbyssModeType mode)
	{
		Animator animator = m_entry3DAnimators.get_Item(mode);
		if (animator == null)
		{
			return Vector3.zero;
		}
		Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(animator.transform.position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_entrys, vector, CameraManager.uiCamera, out var localPoint);
		return localPoint;
	}

	private void InitTimelineData()
	{
		if (m_timeline != null && m_timeline.IsInitialized)
		{
			GameObject timelineObj = m_timeline.TimelineObj;
			if (!(timelineObj == null))
			{
				m_entry3DAnimators = new Dictionary<AbyssModeType, Animator>(3);
				m_entry3DAnimators.Add(AbyssModeType.AbyssModeNewer, GetSubAnimator("Card_Anim_Newbee", timelineObj));
				m_entry3DAnimators.Add(AbyssModeType.AbyssModePersistant, GetSubAnimator("Card_Anim_Recident", timelineObj));
				m_entry3DAnimators.Add(AbyssModeType.AbyssModeRotation, GetSubAnimator("Card_Anim_Rotation", timelineObj));
				m_entryDarkBlock = new Dictionary<AbyssModeType, GameObject>(3);
				m_entryDarkBlock.Add(AbyssModeType.AbyssModePersistant, timelineObj.transform.FindInChildren("Locked_Abyss_Recident", includeHidden: true)?.gameObject);
				m_entryDarkBlock.Add(AbyssModeType.AbyssModeRotation, timelineObj.transform.FindInChildren("Locked_Abyss_Rotation", includeHidden: true)?.gameObject);
			}
		}
	}

	private Animator GetSubAnimator(string name, GameObject parent)
	{
		Transform transform = parent.transform.FindInChildren(name, includeHidden: true);
		if (transform == null)
		{
			return null;
		}
		if (transform.TryGetComponent<Animator>(out var component))
		{
			return component;
		}
		return null;
	}

	private void OnHideCardOtherUI()
	{
		m_aniMain.Play("anim_abbys_main_out");
		m_goFullPassNewbee.Value = false;
		m_goFullPassRecident.Value = false;
		m_goFullPassRotation.Value = false;
		m_newbeeReddot.gameObject.SetActive(value: false);
		m_recidentReddot.gameObject.SetActive(value: false);
		m_rotationReddot.gameObject.SetActive(value: false);
	}

	private void PlayEntryAnim(AbyssModeType mode, string trigger1, bool isTrigger1, string trigger2, bool isTrigger2)
	{
		Animator animator = ((m_entry3DAnimators == null) ? null : m_entry3DAnimators.get_Item(mode));
		if (animator != null)
		{
			animator.SetBool(trigger1, isTrigger1);
			animator.SetBool(trigger2, isTrigger2);
		}
		Animator uIAnimator = GetUIAnimator(mode);
		if (uIAnimator != null)
		{
			uIAnimator.SetBool(trigger1, isTrigger1);
			uIAnimator.SetBool(trigger2, isTrigger2);
		}
	}

	private Animator GetUIAnimator(AbyssModeType mode)
	{
		return mode switch
		{
			AbyssModeType.AbyssModeNewer => m_aniNewbeeModeEntry, 
			AbyssModeType.AbyssModePersistant => m_aniRecidentModeEntry, 
			AbyssModeType.AbyssModeRotation => m_aniRotationModeEntry, 
			_ => null, 
		};
	}

	private string GetTimelineClipNameByMode(AbyssModeType mode)
	{
		return mode switch
		{
			AbyssModeType.AbyssModeNewer => "enter_1", 
			AbyssModeType.AbyssModePersistant => "enter_2", 
			AbyssModeType.AbyssModeRotation => "enter_3", 
			_ => string.Empty, 
		};
	}

	private void PlayTimelineClipByMode(Action cb)
	{
		if (m_currentAbbysMode == AbyssModeType.AbyssModeNull)
		{
			return;
		}
		string timelineClipNameByMode = GetTimelineClipNameByMode(m_currentAbbysMode);
		if (!string.IsNullOrEmpty(timelineClipNameByMode))
		{
			m_timeline.Play(timelineClipNameByMode);
			ShowTouchMask(block: true);
			UIManager.PreloadPage("pageAbbysLevel");
			if (m_timer.FindTimer("TIMELINE_ENTER"))
			{
				m_timer.RemoveTimer("TIMELINE_ENTER");
			}
			m_timer.AddTimerOnce("TIMELINE_ENTER", (float deltaTime) =>
			{
				cb?.Invoke();
				ShowTouchMask(block: false);
			}, 4f);
			if (m_timer.FindTimer("HIDE_ENTRY_UI"))
			{
				m_timer.RemoveTimer("HIDE_ENTRY_UI");
			}
			m_timer.AddTimerOnce("HIDE_ENTRY_UI", (float deltaTime) =>
			{
				SetEntryUIShow(isShow: false);
			}, 1f);
		}
	}

	public void OnClickExchangeShop()
	{
		UIManager.OpenCutin(1);
		ShopUIOptions shopUIOptions = ClassManager.Get<ShopUIOptions>();
		shopUIOptions.mainTabId = 5;
		shopUIOptions.sumTabId = 504;
		UIManager.Open<PageShopUI>(shopUIOptions, (bool success) =>
		{
			UIManager.CloseCutin();
		});
	}

	private void AnimHideMainUI()
	{
		AnimationClip clip = m_aniMain.get_Item("anim_abbys_main_out").clip;
		m_aniMain.Play("anim_abbys_main_out");
		m_aniMain.get_Item("anim_abbys_main_out").time = clip.length;
		m_aniMain.Sample();
	}

	private void SetModeBtnAnimStat(bool show, bool newbee, bool recident, bool rotation)
	{
		PlayEntryAnim(AbyssModeType.AbyssModeNewer, "Show", show, "Hover", newbee);
		PlayEntryAnim(AbyssModeType.AbyssModePersistant, "Show", show, "Hover", recident);
		PlayEntryAnim(AbyssModeType.AbyssModeRotation, "Show", show, "Hover", rotation);
	}

	public void OnClickNewbeeMode()
	{
		OpenLevelSelectByMode(AbyssModeType.AbyssModeNewer);
	}

	public void OnClickRecidentMode()
	{
		OpenLevelSelectByMode(AbyssModeType.AbyssModePersistant);
	}

	public void OnClickRotationMode()
	{
		if (!m_abbysStore.CheckRotationModeIsOpen())
		{
			ShowRotationModeNotOpenTip();
		}
		else
		{
			OpenLevelSelectByMode(AbyssModeType.AbyssModeRotation);
		}
	}

	private void OnHoverEnterMode(AbyssModeType modeType)
	{
		if (m_currentHoverMode != modeType)
		{
			AudioManager.Play("Play_SFX_System_UI_ABBYS_Hover_01");
			m_currentHoverMode = modeType;
		}
	}

	private void OnPointEnterNewbeeMode()
	{
		if (!IsTimelineDuring())
		{
			OnHoverEnterMode(AbyssModeType.AbyssModeNewer);
			SetModeBtnAnimStat(show: true, newbee: true, recident: false, rotation: false);
		}
	}

	private void OnPointEnterRecidentMode()
	{
		if (!IsTimelineDuring())
		{
			OnHoverEnterMode(AbyssModeType.AbyssModePersistant);
			SetModeBtnAnimStat(show: true, newbee: false, recident: true, rotation: false);
		}
	}

	private void OnPointEnteRotationMode()
	{
		if (!IsTimelineDuring())
		{
			OnHoverEnterMode(AbyssModeType.AbyssModeRotation);
			SetModeBtnAnimStat(show: true, newbee: false, recident: false, rotation: true);
		}
	}

	private void OnClickHitMask()
	{
		if (m_blockTouch && m_timer.FindTimer("TIMELINE_ENTER") && m_timeline != null && (m_timeline.CurClipName == GetTimelineClipNameByMode(AbyssModeType.AbyssModeNewer) || m_timeline.CurClipName == GetTimelineClipNameByMode(AbyssModeType.AbyssModePersistant) || m_timeline.CurClipName == GetTimelineClipNameByMode(AbyssModeType.AbyssModeRotation)))
		{
			m_timer.RemoveTimer("TIMELINE_ENTER");
			PageAbbysLevelOptions pageAbbysLevelOptions = ClassManager.Get<PageAbbysLevelOptions>();
			pageAbbysLevelOptions.levelMode = m_currentAbbysMode;
			UIManager.Open("pageAbbysLevel", pageAbbysLevelOptions);
			UIManager.CloseCutin();
			ShowTouchMask(block: false);
		}
	}

	public void OpenLevelSelectByMode(AbyssModeType mode, bool skipTimeline = false)
	{
		if (IsTimelineDuring())
		{
			return;
		}
		if (mode == AbyssModeType.AbyssModeRotation && !m_abbysStore.CheckRotationModeIsOpen())
		{
			ShowRotationModeNotOpenTip();
			return;
		}
		if (!m_abbysStore.CheckModeIsUnlock(mode))
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_ui_abyys_3"));
			return;
		}
		PageAbbysLevelOptions options = ClassManager.Get<PageAbbysLevelOptions>();
		options.levelMode = mode;
		m_currentAbbysMode = mode;
		if (skipTimeline)
		{
			m_isOpeningLevel = true;
			UIManager.OpenCutin("pageAbbysLevel", 1, 2);
			UIManager.CloseCutin();
			UIManager.Open("pageAbbysLevel", options, OnLevelSelectOpened);
		}
		else
		{
			SetModeBtnAnimStat(show: false, mode == AbyssModeType.AbyssModeNewer, mode == AbyssModeType.AbyssModePersistant, mode == AbyssModeType.AbyssModeRotation);
			OnHideCardOtherUI();
			PlayTimelineClipByMode(() =>
			{
				UIManager.Open("pageAbbysLevel", options);
			});
		}
	}

	private void OnLevelSelectOpened(bool loaded)
	{
		m_isOpeningLevel = false;
		if (!loaded)
		{
			m_currentAbbysMode = AbyssModeType.AbyssModeNull;
			UIManager.CloseCutin("pageAbbysLevel");
		}
	}

	private void ShowRotationModeNotOpenTip()
	{
		CommonInfoTipParams commonInfoTipParams = ClassManager.Get<CommonInfoTipParams>();
		commonInfoTipParams.Title = TDWordsTable.GetValue("ui_abyss_close_title");
		commonInfoTipParams.Content = TDWordsTable.GetValue("ui_abyss_close_desc");
		UIManager.Open("pageAbbysRotationModeNotOpenTip", commonInfoTipParams);
	}

	public void OnEsc()
	{
		if (!m_blockTouch)
		{
			ClosePage();
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void RefreshUI()
	{
		RefreshEntrys();
		RefreshEntrysLockState();
		RefreshRotation();
		RefreshModesStar();
	}

	private async UniTask TryShowInterRoomProgressTipAsync()
	{
		if (!gameObject)
		{
			return;
		}
		CancellationToken cancellationToken = gameObject.GetCancellationTokenOnDestroy();
		while (isShowed && status != EUIStatus.Showed)
		{
			if (await UniTask.NextFrame(cancellationToken, cancelImmediately: true).SuppressCancellationThrow())
			{
				return;
			}
		}
		if (status == EUIStatus.Showed && !(await UniTask.NextFrame(cancellationToken, cancelImmediately: true).SuppressCancellationThrow()) && status == EUIStatus.Showed)
		{
			TryShowInterRoomProgressTip();
		}
	}

	private void TryShowInterRoomProgressTip()
	{
		if (status != EUIStatus.Showed || !CheckUIOptionShouldShowInterRoomProgressTip() || !m_abbysStore.TryGetInterRoomProgress(out var _, out var levelId, out var roadIndex))
		{
			return;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		if (TDUiTopBarTable.TryGetDataByPageName("pageAbbysMain", out var cfgData) && cfgData != null)
		{
			List<LangString> backTxt = cfgData.backTxt;
			if (backTxt != null && backTxt.Count > 0)
			{
				pageCommonTipParams.txtTitle = cfgData.backTxt.get_Item(0).value;
			}
		}
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_abyys_execution_status_tips1");
		pageCommonTipParams.txtSubContent = GetInterRoomProgressSubContent(levelId, roadIndex);
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_abyys_execution_status_continue");
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_abyys_execution_status_cancel");
		pageCommonTipParams.confirmCallback = () =>
		{
			ContinueInterRoomProgress();
		};
		pageCommonTipParams.cancelCallback = () =>
		{
			m_abbysStore.ReqResetInterRoomProgress((int errorCode, object msgData) =>
			{
				if (errorCode <= 0)
				{
					m_abbysStore.ReqLevelData(RefreshUI);
				}
			});
		};
		pageCommonTipParams.closeCallback = ClosePage;
		UIManager.Open("pageAbbysAwayTips", pageCommonTipParams);
	}

	private bool CheckUIOptionShouldShowInterRoomProgressTip()
	{
		if (m_option == null)
		{
			return true;
		}
		if (m_option.abbysMode != AbyssModeType.AbyssModeNull || m_option.ShowRotationResetNotice)
		{
			return false;
		}
		return true;
	}

	private void TryShowRotationResetNotice()
	{
		if (m_option != null && m_option.ShowRotationResetNotice)
		{
			m_option.ShowRotationResetNotice = false;
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_abyss_reset_notice"));
		}
	}

	private string GetInterRoomProgressSubContent(uint levelId, int roadIndex)
	{
		string value = TDWordsTable.GetValue("ui_abyys_execution_status_tips2");
		string text = string.Format(TDWordsTable.GetData("ui_notice_abbys_levelsub_name").words.value, roadIndex + 1);
		TDAbbysLevel data = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData((int)levelId);
		string text2 = ((data == null) ? string.Empty : data.name.value);
		string text3 = (string.IsNullOrEmpty(text2) ? text : (text2 + "·" + text));
		if (!string.IsNullOrEmpty(value))
		{
			return string.Format(value, text3);
		}
		return text3;
	}

	private void ContinueInterRoomProgress()
	{
		m_abbysStore.TryStartInterRoomProgressChallenge();
	}

	private void RefreshEntrys()
	{
		TDAbbysMode abbysMode = m_abbysStore.GetAbbysMode(AbyssModeType.AbyssModeNewer);
		m_txtNewbeeEntry.Value = abbysMode.name.value;
		m_txtSelectNewbeeEntry.Value = abbysMode.name.value;
		abbysMode = m_abbysStore.GetAbbysMode(AbyssModeType.AbyssModePersistant);
		m_txtRecidentEntry.Value = abbysMode.name.value;
		m_txtSelectRecidentEntry.Value = abbysMode.name.value;
		abbysMode = m_abbysStore.GetAbbysMode(AbyssModeType.AbyssModeRotation);
		m_txtRotationEntry.Value = abbysMode.name.value;
		m_txtSelectRotationEntry.Value = abbysMode.name.value;
	}

	private void RefreshEntrysLockState()
	{
		bool flag = !m_abbysStore.CheckModeIsUnlock(AbyssModeType.AbyssModePersistant);
		bool flag2 = !m_abbysStore.CheckRotationModeIsOpen();
		bool flag3 = !flag2 && !m_abbysStore.CheckModeIsUnlock(AbyssModeType.AbyssModeRotation);
		bool flag4 = flag2 | flag3;
		ColorUtility.TryParseHtmlString("#8A8A8A", out var color);
		ColorUtility.TryParseHtmlString("#FFFFFF", out var color2);
		m_goRecidentLock.Value = flag;
		SetEntry3DDark(AbyssModeType.AbyssModePersistant, flag);
		m_goRotationLock.Value = flag3;
		SetEntry3DDark(AbyssModeType.AbyssModeRotation, flag4);
		m_rotationNotOpenIcon.Value = flag2;
		m_goRecidentLockIcon.Value = flag;
		m_goRecidentUnLockIcon.Value = !flag;
		m_goRotationlockIcon.Value = flag4;
		m_goRotationUnlockIcon.Value = !flag4;
		m_goRecidentLockTxt.Value = (flag ? color : color2);
		m_goRotationLockTxt.Value = (flag4 ? color : color2);
		m_goFullPassRotation.Value = !flag4 && m_abbysStore.HasModeAllPass(AbyssModeType.AbyssModeRotation);
	}

	private void RefreshEntrysLockState3D()
	{
		bool isShow = !m_abbysStore.CheckModeIsUnlock(AbyssModeType.AbyssModePersistant);
		bool flag = !m_abbysStore.CheckRotationModeIsOpen();
		bool flag2 = !flag && !m_abbysStore.CheckModeIsUnlock(AbyssModeType.AbyssModeRotation);
		bool isShow2 = flag | flag2;
		SetEntry3DDark(AbyssModeType.AbyssModePersistant, isShow);
		SetEntry3DDark(AbyssModeType.AbyssModeRotation, isShow2);
	}

	private void SetEntry3DDark(AbyssModeType mode, bool isShow)
	{
		if (m_entryDarkBlock != null && m_entryDarkBlock.TryGetValue(mode, out var value) && value != null)
		{
			value.SetActive(isShow);
		}
	}

	private void RefreshRotation()
	{
		RefreshCountDownTime(0f);
		if (m_timer.FindTimer("TIMER_COUNTDOWN"))
		{
			m_timer.RemoveTimer("TIMER_COUNTDOWN");
		}
		m_timer.AddTimer("TIMER_COUNTDOWN", RefreshCountDownTime, 1f);
	}

	private void RefreshModesStar()
	{
		RefreshModeStarShow(AbyssModeType.AbyssModeNewer, m_goStarNewbee, m_txtNewbeeStar);
		RefreshModeStarShow(AbyssModeType.AbyssModePersistant, m_goStarRecident, m_txtRecidentStar);
		RefreshModeStarShow(AbyssModeType.AbyssModeRotation, m_goStarRotation, m_txtRotationStar);
		RefreshModeStarShow(AbyssModeType.AbyssModeNewer, m_goStarNewerSelected, m_txtSelectNewbeeStar);
		RefreshModeStarShow(AbyssModeType.AbyssModePersistant, m_goStarRecidentSelected, m_txtSelectRecidentStar);
		RefreshModeStarShow(AbyssModeType.AbyssModeRotation, m_goStarRotationSelected, m_txtSelectRotationStar);
	}

	private void RefreshModeStarShow(AbyssModeType mode, GameObjectBinderWrapBool go, LTextMeshProUGUIBinderWrap<string> txt)
	{
		if ((mode == AbyssModeType.AbyssModeRotation) ? m_abbysStore.CheckRotationModeIsOpen() : m_abbysStore.CheckModeIsUnlock(mode))
		{
			go.Value = true;
			txt.Value = $"{m_abbysStore.OnGetCurrentModeLevelAllStarNum(mode)}/{m_abbysStore.OnGetModeAvailableStarNum(mode)}";
		}
		else
		{
			go.Value = false;
		}
	}

	private void RefreshCountDownTime(float deltaTime)
	{
		if (!m_abbysStore.CheckRotationModeIsOpen())
		{
			m_goLastTimeBox.Value = false;
			m_goLastTimeBoxSelected.Value = false;
			return;
		}
		string rotateModeTimeStr = m_abbysStore.GetRotateModeTimeStr(isLimit: false);
		bool flag = !string.IsNullOrEmpty(rotateModeTimeStr);
		m_goLastTimeBox.Value = flag;
		m_goLastTimeBoxSelected.Value = flag;
		if (flag)
		{
			m_txtLastTime.Value = rotateModeTimeStr;
			m_txtSelectRotationTime.Value = rotateModeTimeStr;
		}
	}

	private void OnRotationUpdate(EAbbysEvents id, VarList args)
	{
		m_abbysStore.RotationRefreshFlag = true;
		m_abbysStore.ReqLevelData(RefreshUI);
		if (UIManager.GetTopPage(EUIGroup.Stack)?.name == "pageAbbysMain" || (IsOpenedRotationRelationUI() && m_currentAbbysMode != AbyssModeType.AbyssModeRotation))
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_notice_abbys_tip7"));
			m_abbysStore.RotationRefreshFlag = false;
		}
		else
		{
			JudgeBackToSelf();
		}
	}

	private void JudgeBackToSelf()
	{
		if (IsOpenedRotationRelationUI() && m_abbysStore.RotationRefreshFlag && m_currentAbbysMode == AbyssModeType.AbyssModeRotation && UIManager.GetTopPage(EUIGroup.Stack)?.name != "pageAbbysMain")
		{
			m_skipDirectEnterOnRotationRefresh = true;
			UIManager.BackToPage("pageAbbysMain", null, (bool isSuccess) =>
			{
				m_abbysStore.RotationRefreshFlag = false;
				AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_notice_abbys_tip7"));
			});
		}
	}

	private bool IsOpenedRotationRelationUI()
	{
		if (UIManager.GetPage("pageAbbysMain") == null)
		{
			return false;
		}
		if (UIManager.GetTopPage(EUIGroup.Stack)?.name == "pageAbbysLevel")
		{
			return true;
		}
		if (UIManager.GetTopPage(EUIGroup.Stack)?.name == "pageAbbysLevelPreparation")
		{
			return true;
		}
		if (UIManager.GetTopPage(EUIGroup.Stack)?.name == "pageAbbysRewardsTip")
		{
			return true;
		}
		return false;
	}

	private void RemoveAllTimers()
	{
		m_timer.ClearTimer();
	}
}
