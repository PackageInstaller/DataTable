using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay;
using Assets.Scripts.Gameplay.UI;
using Assets.Scripts.Gameplay.UI.Page.PopperParty;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.PopperParty;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("PagePopperPartyCity")]
public class PagePopperPartyCity : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	public class PartyStateInfo
	{
		public Action EnterCall;

		public string TxtStr;

		public Action TimeUpdateCall;

		public int PreRemainTime;

		private double m_offsetTime;

		private double m_stateEndTime;

		private double m_timeLen;

		public double OffsetTime => m_offsetTime * (double)GetRatio();

		public void SetOffsetTime(double time, double stateEndTime)
		{
			m_offsetTime = time;
			m_stateEndTime = stateEndTime;
			m_timeLen = m_stateEndTime - TimeUtility.NowServer;
		}

		private float GetRatio()
		{
			return Mathf.Clamp((float)((m_stateEndTime - TimeUtility.NowServer) / m_timeLen), 0f, 1f);
		}
	}

	public class ExcuteTimeInfo : IClass
	{
		public uint stateStartTime;

		public uint stateEndTime;

		public int State = -1;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			stateEndTime = 0u;
			stateStartTime = 0u;
			State = -1;
		}
	}

	private enum ExecuteTimeState
	{
		KickTime = 10000
	}

	private const string TEXT_ROLE_COUNT = "text_roleCount";

	private const string GB_MOVE = "gb_move";

	private const string IMG_ICON = "img_icon";

	private const string TEXT_COUNT = "text_count";

	private const string GB_DIS_SKILL_MASK = "gb_disSkillMask";

	private const string GB_TIPS1 = "gb_tips1";

	private const string TEXT_TIP = "text_tip";

	private const string GB_TIMER = "gb_timer";

	private const string TXT_TIME = "txt_time";

	private const string GB_SKILL = "gb_skill";

	private const string GB_BOMB_TIP = "gb_bombTip";

	private const string TXT_BOMB_TIP = "txt_bombTip";

	private const string TXT_TIMEBOMB_TIP = "txt_timebombTip";

	private const string GB_CHAT = "gb_chat";

	private const string BTN_EXIT = "btn_exit";

	private const string TEXT_ROLE_MAX_COUNT = "text_roleMaxCount";

	private const string LIST_ROLE_HIDE = "list_roleHide";

	private const string GB_LIST_ROLE_SHOW = "gb_list_roleShow";

	private const string GB_COUNT_DOWN_NUM_NODE = "gb_countDownNumNode";

	private const string GB_WAIT_INSIDE_INFOS = "gb_waitInsideInfos";

	private const string LIST_ROLE_SHOW = "list_roleShow";

	private const string BTN_RIGHT = "btn_right";

	private const string BTN_LEFT = "btn_left";

	private const string GB_CONTENT = "gb_content";

	private const string GB_LIST_ROLE_SMALL = "gb_list_roleSmall";

	private const string STATISTICS_TOGGLE = "statisticsToggle";

	private const string RIGHT_DOWN = "right_down";

	private const string LEFT_DOWN = "left_down";

	private const string GB_RDY_TIMER = "gb_rdyTimer";

	private const string TXT_RDYTIME = "txt_rdytime";

	private const string GB_SPECTATOR_NODE_PC = "gb_spectatorNodePc";

	private const string GB_KICK_TIMER = "gb_kickTimer";

	private const string TXT_KICK_TIME = "txt_kickTime";

	private const string GB_BOARD = "gb_board";

	private const string REMAINING_PLAYERS_INFO = "remainingPlayersInfo";

	private const string GB_TABKEY_BG = "gb_tabkeyBg";

	private const string GB_SKILL_BTN_NODE = "gb_skillBtnNode";

	private const string BTN_SOCIAL_MOBILE = "btn_socialMobile";

	private const string GB_TABKEY_BG1 = "gb_tabkeyBg1";

	private const string GB_GET_S_KILL_LIST = "gb_getSKillList";

	private const string LIST_GET_SKILL = "list_getSkill";

	private const string SPECTATOR_NODE_MOBILE = "spectatorNodeMobile";

	private LTextMeshProUGUIBinderWrap<string> m_textRoleCount;

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_textCount;

	private GameObjectBinderWrapBool m_gbTips1;

	private LTextMeshProUGUIBinderWrap<string> m_textTip;

	private GameObjectBinderWrapBool m_gbTimer;

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private GameObjectBinderWrapBool m_gbBombTip;

	private LTextMeshProUGUIBinderWrap<string> m_txtBombTip;

	private LTextMeshProUGUIBinderWrap<string> m_txtTimebombTip;

	private LButtonBinderWrap<UnityAction> m_btnExit;

	private LTextMeshProUGUIBinderWrap<string> m_textRoleMaxCount;

	private GameObjectBinderWrapBool m_gbCountDownNumNode;

	private GameObjectBinderWrapBool m_gbRdyTimer;

	private LTextMeshProUGUIBinderWrap<string> m_txtRdytime;

	private GameObjectBinderWrapBool m_gbSpectatorNodePc;

	private GameObjectBinderWrapBool m_gbKickTimer;

	private LTextMeshProUGUIBinderWrap<string> m_txtKickTime;

	private GameObjectBinderWrapBool m_gbBoard;

	private GameObjectBinderWrapBool m_remainingPlayersInfo;

	private GameObjectBinderWrapBool m_gbTabkeyBg;

	private GameObjectBinderWrapBool m_gbTabkeyBg1;

	private GameObjectBinderWrapBool m_gbGetSkillList;

	private GameObjectBinderWrapBool m_spectatorNodeMobile;

	private const string IMG_MASK = "img_Mask";

	private RectTransform m_imgMask;

	private PopperPartyStore store;

	private Vector2 m_gb_moveSize;

	private RectTransform m_gb_move;

	private int explodeRemainTime;

	public const string RemainTimeFormatStr = "mm:ss";

	private const string TimeKey = "remainTime";

	private const string TimeDelayKey = "TimeDelayKey";

	private const string TimeDelayKey2 = "TimeDelayKey2";

	private LImage m_gb_disSkillMask;

	private double m_skillCd = -1.0;

	private LButton m_btn_skill;

	private Dictionary<int, PartyStateInfo> m_PartyStateCallMap;

	private PartyStateInfo m_curStateInfo;

	private bool m_isLoadFinish;

	private Lens.Gameplay.UI.PopperParty.PopperPartySkill m_skill;

	private LTableView m_list_roleShow;

	private LTableView m_list_roleSmallShow;

	private TableComponent<RoleListItem> roleCell;

	private TableComponent<RoleListSmallItem> roleSmallCell;

	private TableComponent<PopperPartySkillGetItem> getSkillCell;

	private LButton m_left_btn;

	private LButton m_right_btn;

	private RectTransform m_gb_content;

	private RectTransform m_gb_waitInsideInfos;

	private LToggle m_statisticsToggle;

	private List<Transform> m_preStartNodes = new List<Transform>();

	private RectTransform m_gb_skillBtnNode;

	private LButton m_btn_socialMobile;

	private ExcuteTimeInfo TimeInfo;

	private LList m_listGetSkill;

	private List<int> m_allSkillList = new List<int>();

	private List<int> m_showSkillList = new List<int>();

	private PopperPartySkillGetItem m_getSkillItem;

	private int m_showingSkill;

	private bool m_isOpenPreStart;

	private Dictionary<int, IRoleListItem> m_roleItems = new Dictionary<int, IRoleListItem>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgMask = bind.GetComponent<RectTransform>("img_Mask");
		m_textRoleCount = new LTextMeshProUGUIBinderWrap<string>("text_roleCount", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_textCount = new LTextMeshProUGUIBinderWrap<string>("text_count", bind);
		m_gbTips1 = new GameObjectBinderWrapBool("gb_tips1", bind);
		m_textTip = new LTextMeshProUGUIBinderWrap<string>("text_tip", bind);
		m_gbTimer = new GameObjectBinderWrapBool("gb_timer", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_gbBombTip = new GameObjectBinderWrapBool("gb_bombTip", bind);
		m_txtBombTip = new LTextMeshProUGUIBinderWrap<string>("txt_bombTip", bind);
		m_txtTimebombTip = new LTextMeshProUGUIBinderWrap<string>("txt_timebombTip", bind);
		m_btnExit = new LButtonBinderWrap<UnityAction>("btn_exit", bind);
		m_textRoleMaxCount = new LTextMeshProUGUIBinderWrap<string>("text_roleMaxCount", bind);
		m_gbCountDownNumNode = new GameObjectBinderWrapBool("gb_countDownNumNode", bind);
		m_gbRdyTimer = new GameObjectBinderWrapBool("gb_rdyTimer", bind);
		m_txtRdytime = new LTextMeshProUGUIBinderWrap<string>("txt_rdytime", bind);
		m_gbSpectatorNodePc = new GameObjectBinderWrapBool("gb_spectatorNodePc", bind);
		m_gbKickTimer = new GameObjectBinderWrapBool("gb_kickTimer", bind);
		m_txtKickTime = new LTextMeshProUGUIBinderWrap<string>("txt_kickTime", bind);
		m_gbBoard = new GameObjectBinderWrapBool("gb_board", bind);
		m_remainingPlayersInfo = new GameObjectBinderWrapBool("remainingPlayersInfo", bind);
		m_gbTabkeyBg = new GameObjectBinderWrapBool("gb_tabkeyBg", bind);
		m_gbTabkeyBg1 = new GameObjectBinderWrapBool("gb_tabkeyBg1", bind);
		m_gbGetSkillList = new GameObjectBinderWrapBool("gb_getSKillList", bind);
		m_spectatorNodeMobile = new GameObjectBinderWrapBool("spectatorNodeMobile", bind);
	}

	public override void Created()
	{
		m_gbCountDownNumNode.Value = false;
		m_list_roleShow = bind.Get<RectTransform>("gb_list_roleShow").GetComponent<LTableView>();
		m_list_roleSmallShow = bind.Get<RectTransform>("gb_list_roleSmall").GetComponent<LTableView>();
		m_statisticsToggle = bind.Get<RectTransform>("statisticsToggle").GetComponent<LToggle>();
		m_gb_move = bind.Get<RectTransform>("gb_move");
		roleCell = AddComponent<TableComponent<RoleListItem>>();
		getSkillCell = AddComponent<TableComponent<PopperPartySkillGetItem>>();
		roleSmallCell = AddComponent<TableComponent<RoleListSmallItem>>();
		m_gb_skillBtnNode = bind.Get<RectTransform>("gb_skillBtnNode");
		m_gb_disSkillMask = bind.Get<RectTransform>("gb_disSkillMask").GetComponent<LImage>();
		m_btn_skill = bind.Get<RectTransform>("gb_skill").GetComponent<LButton>();
		m_left_btn = bind.Get<RectTransform>("btn_left").GetComponent<LButton>();
		m_right_btn = bind.Get<RectTransform>("btn_right").GetComponent<LButton>();
		m_gb_content = bind.Get<RectTransform>("gb_content");
		m_gb_waitInsideInfos = bind.Get<RectTransform>("gb_waitInsideInfos");
		m_gb_moveSize = m_gb_content.sizeDelta;
		m_gb_content = bind.Get<RectTransform>("gb_content");
		m_btn_socialMobile = bind.Get<RectTransform>("btn_socialMobile").GetComponent<LButton>();
		m_listGetSkill = bind.Get<RectTransform>("list_getSkill").GetComponent<LList>();
		store = StoreManager.GetStore<PopperPartyStore>();
		m_gbTimer.Value = false;
		m_gbRdyTimer.Value = false;
		m_gbTips1.Value = false;
		m_gbKickTimer.Value = false;
		m_gbGetSkillList.Value = false;
		m_btn_skill.gameObject.SetActive(value: false);
		m_remainingPlayersInfo.Value = false;
		m_gbSpectatorNodePc.Value = false;
		m_spectatorNodeMobile.Value = false;
		m_gbBombTip.Value = false;
		for (int i = 1; i <= 4; i++)
		{
			Transform transform = m_gb_waitInsideInfos.Find("gb_Num" + i);
			m_preStartNodes.Add(transform);
			transform.gameObject.SetActive(value: false);
		}
		m_PartyStateCallMap = new Dictionary<int, PartyStateInfo>();
		m_PartyStateCallMap.Add(1, new PartyStateInfo
		{
			EnterCall = EnterReady1State,
			TxtStr = TDWordsTable.Get("notice_partygame_countdown_loading"),
			TimeUpdateCall = TimeAction1
		});
		m_PartyStateCallMap.Add(2, new PartyStateInfo
		{
			EnterCall = EnterReady2State,
			TxtStr = TDWordsTable.Get("notice_partygame_countdown_extra"),
			TimeUpdateCall = TimeAction1
		});
		m_PartyStateCallMap.Add(4, new PartyStateInfo
		{
			EnterCall = EnterPreStart,
			TimeUpdateCall = TimePreStartAction
		});
		m_PartyStateCallMap.Add(5, new PartyStateInfo
		{
			EnterCall = EnterStartState,
			TxtStr = TDWordsTable.Get("notice_partygame_countdown_game"),
			TimeUpdateCall = TimeAction2
		});
		m_PartyStateCallMap.Add(6, new PartyStateInfo
		{
			EnterCall = EnterEndState
		});
		m_PartyStateCallMap.Add(10000, new PartyStateInfo
		{
			EnterCall = EnterKickTime,
			TxtStr = TDWordsTable.Get("notice_partygame_afk_count"),
			TimeUpdateCall = TimeAction3
		});
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.ActiveSkill, OnActiveSkill);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.UnActiveSkill, OnUnActiveSkill);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.ExplodeNotity, OnExplodeNotity);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.GetRoleList, OnGetRoleList);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.UpdatePartyState, OnUpdatePartyState);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.GetBombNotity, OnGetBombNotity);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.UpdateRoleState, OnUpdateRoleState);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.UpdateListShowState, OnUpdateListShowState);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.RoleDeadToAlpha, OnRoleDeadToAlpha);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.TipNotity, OnTipNotity);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.PopperPartyMonitorSync, OnPopperPartyMonitorSync);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.AccountNotity, OnAccountNotity);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.LoadFinish, OnLoadFinish);
		NetManager.AddListener(CSProtoIDType.CSProtoPopperPartyGetSettlement, OnReceiveSCProtoPopperPartyGetSettlement);
		InputManager.AddKeyListener(EInputKeyType.EPopperPartyClickEnter, OnEPopperPartyClickEnter);
		InputManager.AddKeyListener(EInputKeyType.EPopperPartyClickEsc, OnEPopperPartyClickEsc);
		InputManager.AddKeyListener(EInputKeyType.EMainTab, OnEMainTab);
		InputManager.AddKeyListener(EInputKeyType.EMainSocialRoulette, OnEMainSocialRoulette);
		m_skill = AddComponent<TableComponent<Lens.Gameplay.UI.PopperParty.PopperPartySkill>>().Spawn(m_gb_skillBtnNode.gameObject);
		m_skill.GetSkillCall = ShowGetSkill;
		m_list_roleShow.cellOnUseDelegate = OnUpdateItem;
		m_list_roleSmallShow.cellOnUseDelegate = OnUpdateSmallItem;
		m_btnExit.Add = OnExit;
		OnGetRoleList(EPopperPartyEvents.GetRoleList, null);
		AddSubModule();
		m_left_btn.onClick.AddListener(OnClickLeft);
		m_right_btn.onClick.AddListener(OnClickRight);
		m_btn_socialMobile.onClick.AddListener(Onbtn_socialMobile);
		OnUpdateListShowState(EPopperPartyEvents.UpdateListShowState, null);
		NewOrResetTimer("remainTime", OnTimeUpdate, 0.05f, -1);
		OnSkillNotify();
		m_btn_socialMobile.gameObject.SetActive(AppConfigManager.IsMobilePlatformForUI);
		m_gbTabkeyBg.Value = AppConfigManager.IsPcPlatformForUI;
		m_gbTabkeyBg1.Value = AppConfigManager.IsPcPlatformForUI;
	}

	private void Onbtn_socialMobile()
	{
		OnEMainSocialRoulette(bPress: true);
	}

	private void AddSubModule()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.isDestroyImm = true;
		RectTransform rectTransform = bind.Get<RectTransform>("gb_chat");
		RectTransform rectTransform2 = bind.Get<RectTransform>("right_down");
		moduleCtrl.InitSubModules(0);
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			moduleCtrl.AddSubModule(36863, "moduleBattleControl", rectTransform2, typeof(ModuleBattleControl));
		}
		moduleCtrl.AddSubModule(4095, "moduleMainCityChat", rectTransform, typeof(ModuleMainCityChat), null, new ModuleMainCityChatUnlock());
		moduleCtrl.AddSubModule(4095, "moduleMovementBlockNew", bind.Get<RectTransform>("left_down"), typeof(ModuleMovementBlockNew), null, new ModuleMovementBlockNewUnlock());
		moduleCtrl.OpenSubModulesByIndex(1);
		ShortcutGuidePC(isActive: true);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnShow()
	{
		base.OnShow();
		InputManager.SetInputmap(EInputMapType.PagePopperParty, enableUI: true);
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.ActiveSkill, OnActiveSkill);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.UnActiveSkill, OnUnActiveSkill);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.ExplodeNotity, OnExplodeNotity);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.PopperPartyMonitorSync, OnPopperPartyMonitorSync);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.GetRoleList, OnGetRoleList);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.UpdatePartyState, OnUpdatePartyState);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.GetBombNotity, OnGetBombNotity);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.UpdateRoleState, OnUpdateRoleState);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.UpdateListShowState, OnUpdateListShowState);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.RoleDeadToAlpha, OnRoleDeadToAlpha);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.TipNotity, OnTipNotity);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.AccountNotity, OnAccountNotity);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.LoadFinish, OnLoadFinish);
		InputManager.RemoveKeyListener(EInputKeyType.EPopperPartyClickEnter, OnEPopperPartyClickEnter);
		InputManager.RemoveKeyListener(EInputKeyType.EPopperPartyClickEsc, OnEPopperPartyClickEsc);
		NetManager.RemoveListener(CSProtoIDType.CSProtoPopperPartyGetSettlement, OnReceiveSCProtoPopperPartyGetSettlement);
		InputManager.RemoveKeyListener(EInputKeyType.EMainTab, OnEMainTab);
		InputManager.RemoveKeyListener(EInputKeyType.EMainSocialRoulette, OnEMainSocialRoulette);
		ClearTimer();
		moduleCtrl.CloseAllSubModules();
		ShortcutGuidePC(isActive: false);
		m_skill.OnClose();
		ClassManager.Free(TimeInfo);
	}

	private void ShowGetSkill(int skillId)
	{
		m_gbGetSkillList.Value = false;
		m_gbGetSkillList.Value = true;
		m_allSkillList.Clear();
		m_showingSkill = 0;
		m_showSkillList.Clear();
		int num = 9;
		System.Random random = new System.Random(DateTime.Now.Second);
		while (m_showSkillList.Count < num - 2)
		{
			int index = random.Next(0, m_allSkillList.Count);
			m_showSkillList.Add(m_allSkillList.get_Item(index));
			if (m_allSkillList.Count > 1)
			{
				m_allSkillList.RemoveAt(index);
			}
		}
		m_showSkillList.Insert(m_showSkillList.Count - 1, m_showingSkill);
		m_listGetSkill.onAddHandler = OnGetSkillItem;
		m_listGetSkill.totalCount = m_showSkillList.Count;
		m_listGetSkill.ReloadData();
		RectTransform obj = m_listGetSkill.transform as RectTransform;
		int num2 = 1024;
		int num3 = 500;
		obj.localPosition = Vector3.zero;
		float num4 = (0f - (float)(num2 / num)) * (float)(num - 1);
		num4 += (float)num3 * 0.5f;
		obj.GetComponent<HorizontalLayoutGroup>().padding.left = 0;
		StopTimer("TimeDelayKey");
		StopTimer("TimeDelayKey2");
		obj.transform.DOLocalMoveX(num4, 1.5f).SetEase(Ease.OutQuart);
		NewOrResetTimer("TimeDelayKey", (float t) =>
		{
			m_getSkillItem.Select();
			m_skill.ShowSkill();
			NewOrResetTimer("TimeDelayKey2", (float num5) =>
			{
				m_gbGetSkillList.Value = false;
			}, 2f);
		}, 1f);
	}

	private void OnGetSkillItem(GameObject gb, int index, bool start)
	{
		PopperPartySkillGetItem popperPartySkillGetItem = getSkillCell.Spawn(gb);
		popperPartySkillGetItem.SetData(m_showSkillList.get_Item(index));
		if (m_showSkillList.get_Item(index) == m_showingSkill)
		{
			m_getSkillItem = popperPartySkillGetItem;
		}
	}

	private void OnClickLeft()
	{
		store.IsShowing = false;
	}

	private void OnClickRight()
	{
		store.IsShowing = true;
	}

	private bool IsShowUIState()
	{
		return store.StateInfo.state != PopperPartyState.PpcsPreStart;
	}

	private void TryShowAllUI()
	{
		m_gbBoard.Value = IsShowUIState();
	}

	private void UpdateRoleListState()
	{
		int num = 430;
		int num2 = 220;
		RectTransform rectTransform = m_list_roleShow.transform as RectTransform;
		if (store.IsReadying())
		{
			m_statisticsToggle.isOn = true;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			sizeDelta.x = (store.IsShowing ? num : num2);
			rectTransform.sizeDelta = sizeDelta;
		}
		else
		{
			m_statisticsToggle.isOn = store.IsShowing;
			Vector2 sizeDelta2 = rectTransform.sizeDelta;
			sizeDelta2.x = num;
			rectTransform.sizeDelta = sizeDelta2;
		}
		if (store.IsReadying())
		{
			if (store.IsShowing)
			{
				m_imgMask.sizeDelta = new Vector2(num, m_imgMask.sizeDelta.y);
			}
			else
			{
				m_imgMask.sizeDelta = new Vector2(num2, m_imgMask.sizeDelta.y);
			}
		}
		else
		{
			m_imgMask.sizeDelta = new Vector2(num, m_imgMask.sizeDelta.y);
		}
	}

	private void ShortcutGuidePC(bool isActive)
	{
		if (!isActive)
		{
			ShortcutGuidePcManager.ShowSingleShortcut(39, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(20, isAdd: false, isGray: false);
			return;
		}
		OnRoleDeadToAlpha(EPopperPartyEvents.RoleDeadToAlpha, null);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			ShortcutGuidePcManager.ShowSingleShortcut(20, isAdd: true, isGray: false);
		}
	}

	private void OnExit()
	{
		OnEPopperPartyClickEsc(bPress: true);
	}

	private void OnEPopperPartyClickEnter(bool bPress)
	{
		if (bPress)
		{
			OnChat();
		}
	}

	private void OnChat()
	{
		UIManager.Open("pageChat");
	}

	private void OnEMainSocialRoulette(bool bPress)
	{
		if (IsShowUIState() && bPress)
		{
			UIManager.Open("pageSocialQuickRoulette");
		}
	}

	private void OnEMainTab(bool bPress)
	{
		if (bPress)
		{
			store.IsShowing = !store.IsShowing;
		}
	}

	private void OnEPopperPartyClickEsc(bool bPress)
	{
		if (IsShowUIState() && bPress)
		{
			PopperPartyLuaWrapper.ExitPopperParty();
		}
	}

	private static void OnReceiveSCProtoPopperPartyGetSettlement(int errCode, object msgdata)
	{
		if (errCode > 0)
		{
			AzurWorld.NestCoopMgr.QuitNestCoop();
		}
	}

	private void OnLoadFinish(EPopperPartyEvents id, VarList varList)
	{
		m_isLoadFinish = true;
		OnPopperPartyMonitorSync(EPopperPartyEvents.PopperPartyMonitorSync, null);
		OnUpdatePartyState(EPopperPartyEvents.UpdatePartyState, null);
	}

	private void OnAccountNotity(EPopperPartyEvents id, VarList varList)
	{
		UIManager.Open("PagePopperPartyAccount");
	}

	private void EnterPreStart()
	{
		m_gbCountDownNumNode.Value = true;
	}

	private void EnterReady2State()
	{
		m_gbRdyTimer.Value = true;
	}

	private void ExitRemainTimeState()
	{
		m_gbTimer.Value = false;
		m_gbRdyTimer.Value = false;
		m_gbCountDownNumNode.Value = false;
	}

	private void EnterReady1State()
	{
		if (store.HasWaitOtherPlayer())
		{
			EnterReady2State();
		}
	}

	private void EnterKickTime()
	{
		m_gbKickTimer.Value = true;
	}

	private void EnterStartState()
	{
		m_gbCountDownNumNode.Value = false;
		m_gbRdyTimer.Value = false;
		m_gbTimer.Value = true;
		OnGetRoleList(EPopperPartyEvents.GetRoleList, null);
	}

	private void EnterEndState()
	{
	}

	private int GetReaminTime()
	{
		double num = TimeUtility.NowServer + m_curStateInfo.OffsetTime;
		int val = Mathf.CeilToInt((float)((double)TimeInfo.stateEndTime - num));
		return Math.Max(0, val);
	}

	private void UpdateCommomTimeTxt(string txt, int remainTime, GameObjectBinderWrapBool gb, LTextMeshProUGUIBinderWrap<string> txtComp)
	{
		m_curStateInfo.PreRemainTime = remainTime;
		if (gb.Value && remainTime >= 0)
		{
			txtComp.Value = string.Format(m_curStateInfo.TxtStr, txt);
			if (remainTime <= 0)
			{
				gb.Value = false;
			}
		}
	}

	private void TimePreStartAction()
	{
		int reaminTime = GetReaminTime();
		if (m_curStateInfo.PreRemainTime == reaminTime)
		{
			return;
		}
		foreach (Transform preStartNode in m_preStartNodes)
		{
			preStartNode.gameObject.SetActive(value: false);
		}
		int num = reaminTime - 1;
		if (num >= 0 && num < m_preStartNodes.Count)
		{
			m_preStartNodes.get_Item(num).gameObject.SetActive(value: true);
		}
		if (reaminTime <= 0)
		{
			m_gbCountDownNumNode.Value = false;
		}
		m_curStateInfo.PreRemainTime = reaminTime;
	}

	private void TimeAction1()
	{
		int reaminTime = GetReaminTime();
		if (m_curStateInfo.PreRemainTime != reaminTime)
		{
			UpdateCommomTimeTxt(reaminTime.ToString(), reaminTime, m_gbRdyTimer, m_txtRdytime);
		}
	}

	private void TimeAction2()
	{
		int reaminTime = GetReaminTime();
		if (m_curStateInfo.PreRemainTime != reaminTime)
		{
			string txt = new DateTime(1, 1, 1).AddSeconds(reaminTime).ToString("mm:ss");
			UpdateCommomTimeTxt(txt, reaminTime, m_gbTimer, m_txtTime);
		}
	}

	private void TimeAction3()
	{
		int reaminTime = GetReaminTime();
		if (m_curStateInfo.PreRemainTime != reaminTime)
		{
			UpdateCommomTimeTxt(reaminTime.ToString(), reaminTime, m_gbKickTimer, m_txtKickTime);
		}
	}

	private void OnTipNotity(EPopperPartyEvents id, VarList varList)
	{
		ToastNotify toastNotify = varList.GetObject(0) as ToastNotify;
		if (toastNotify.argLists != null && toastNotify.argLists.Count > 0)
		{
			PlayTip(toastNotify.key, toastNotify.argLists.get_Item(0));
		}
		else
		{
			PlayTip(toastNotify.key);
		}
	}

	private void OnCSProtoPopperPartyKickNotify(EPopperPartyEvents id, VarList varList)
	{
	}

	private void OnPopperPartyMonitorSync(EPopperPartyEvents id, VarList varList)
	{
		if (m_isLoadFinish && store.PopperPartyMonitorData != null && !((double)store.PopperPartyMonitorData.kickTime < TimeUtility.NowServer))
		{
			ClassManager.Free(TimeInfo);
			uint num = (uint)store.PopperPartyMonitorData.kickTime;
			uint num2 = num - (uint)TDGameTable.GetDataByDefaultInt("PARTYGAME_KICK_COUNTDOWN", 10);
			ExcuteTimeInfo excuteTimeInfo = ClassManager.Get<ExcuteTimeInfo>();
			UIUtils.Print((double)store.PopperPartyMonitorData.kickTime - TimeUtility.NowServer + "/" + (num - num2));
			excuteTimeInfo.OnReset();
			excuteTimeInfo.State = 10000;
			excuteTimeInfo.stateEndTime = num;
			excuteTimeInfo.stateStartTime = num2;
			PlayTimeState(excuteTimeInfo);
		}
	}

	private void OpenPreStartState(bool isOpen)
	{
		if (isOpen == m_isOpenPreStart)
		{
			return;
		}
		if (isOpen)
		{
			ShortcutGuidePC(isActive: false);
			m_gbBoard.Value = false;
			PagePopperPartyPreStartInfo pagePopperPartyPreStartInfo = ClassManager.Get<PagePopperPartyPreStartInfo>();
			pagePopperPartyPreStartInfo.OnReset();
			pagePopperPartyPreStartInfo.CloseCall = () =>
			{
				OpenPreStartState(isOpen: false);
			};
			UIManager.Open("PagePopperPartyPreStart", pagePopperPartyPreStartInfo);
		}
		else
		{
			ShortcutGuidePC(isActive: true);
			m_gbBoard.Value = true;
			UIManager.Close("PagePopperPartyPreStart");
		}
		m_isOpenPreStart = isOpen;
	}

	private void OnUpdatePartyState(EPopperPartyEvents id, VarList varList)
	{
		if (!m_isLoadFinish)
		{
			return;
		}
		if (!store.IsReadying())
		{
			m_remainingPlayersInfo.Value = true;
		}
		if (store.StateInfo.state == PopperPartyState.PpcsPreStart)
		{
			OpenPreStartState(isOpen: true);
		}
		else
		{
			OpenPreStartState(isOpen: false);
		}
		UpdateRoleListState();
		TryShowAllUI();
		if ((TimeInfo != null && TimeInfo.State == 10000) || !m_PartyStateCallMap.TryGetValue((int)store.StateInfo.state, out m_curStateInfo))
		{
			return;
		}
		foreach (IRoleListItem value in m_roleItems.Values)
		{
			if (value.IsActiveing())
			{
				value.RefreshState();
			}
		}
		ClassManager.Free(TimeInfo);
		ExcuteTimeInfo excuteTimeInfo = ClassManager.Get<ExcuteTimeInfo>();
		excuteTimeInfo.OnReset();
		excuteTimeInfo.State = (int)store.StateInfo.state;
		excuteTimeInfo.stateEndTime = store.StateInfo.stateEndTime;
		excuteTimeInfo.stateStartTime = store.StateInfo.stateStartTime;
		PlayTimeState(excuteTimeInfo);
	}

	private void PlayTimeState(ExcuteTimeInfo info)
	{
		TimeInfo = info;
		m_curStateInfo = m_PartyStateCallMap.get_Item(info.State);
		ExitRemainTimeState();
		m_curStateInfo.PreRemainTime = -1;
		double time = 0.0;
		double stateEndTime = 0.0;
		_ = TimeInfo.stateEndTime;
		_ = TimeUtility.NowServer;
		if (TimeUtility.NowServer - (double)TimeInfo.stateStartTime < 1.0)
		{
			time = 0.0 - (TimeUtility.NowServer - (double)TimeInfo.stateStartTime);
			stateEndTime = TimeInfo.stateEndTime;
		}
		m_curStateInfo.SetOffsetTime(time, stateEndTime);
		m_curStateInfo.EnterCall();
		OnTimeUpdate(0f);
	}

	private void OnUpdateItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		_ = cell.gameObject;
		int id = cell.id;
		RoleListItem roleListItem = roleCell.Spawn(cell.gameObject, id);
		roleListItem.SetDatta(store.LiveRoleList.get_Item(id));
		m_roleItems.TryAdd(roleListItem.gameObject.GetInstanceID(), roleListItem);
	}

	private void OnUpdateSmallItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		_ = cell.gameObject;
		int id = cell.id;
		RoleListSmallItem roleListSmallItem = roleSmallCell.Spawn(cell.gameObject, id);
		roleListSmallItem.SetDatta(store.LiveRoleList.get_Item(id));
		m_roleItems.TryAdd(roleListSmallItem.gameObject.GetInstanceID(), roleListSmallItem);
	}

	private void OnGetRoleList(EPopperPartyEvents id, VarList varList)
	{
		RefreshRoleList();
		UpdateRoleCount();
		m_skill.UpdateSkillState();
	}

	private void RefreshRoleList()
	{
		if (m_list_roleSmallShow.gameObject.activeInHierarchy)
		{
			m_list_roleSmallShow.totalCount = store.LiveRoleList.Count;
			m_list_roleSmallShow.ReloadData();
		}
		if (m_list_roleShow.gameObject.activeInHierarchy)
		{
			m_list_roleShow.totalCount = store.LiveRoleList.Count;
			m_list_roleShow.ReloadData();
		}
	}

	private void UpdateRoleCount()
	{
		if (store.CampaignInfo != null)
		{
			int count = store.CampaignInfo.playerInfoLists.Count;
			m_textRoleCount.Value = $"{store.GetReaminCount()}";
			m_textRoleMaxCount.Value = "/" + $"{count}";
		}
	}

	private void OnUnActiveSkill(EPopperPartyEvents id, VarList varList)
	{
	}

	private void OnActiveSkill(EPopperPartyEvents id, VarList varList)
	{
	}

	private void OnReadyStart(EPopperPartyEvents id, VarList varList)
	{
	}

	private void OnExplodeNotity(EPopperPartyEvents id, VarList varList)
	{
	}

	private void OnGetBombNotity(EPopperPartyEvents id, VarList varList)
	{
	}

	private bool IsSelf(uint playerId)
	{
		return playerId == AzurWorld.playerMgr.myPlayerId;
	}

	private void ShowBomTip()
	{
		m_gbBombTip.Value = true;
		m_txtBombTip.Value = "";
	}

	private void PlayTip(string key, string param = null)
	{
		string text = TDWordsTable.Get(key);
		if (param != null)
		{
			text = string.Format(text, param);
		}
		m_gbTips1.Value = false;
		m_gbTips1.Value = true;
		m_textTip.Value = text;
	}

	private void OnUpdateRoleState(EPopperPartyEvents id, VarList varList)
	{
		UpdateRoleCount();
	}

	private void OnClickHide()
	{
		store.IsShowing = false;
	}

	private void OnClickShow()
	{
		store.IsShowing = true;
	}

	private void OnUpdateListShowState(EPopperPartyEvents id, VarList varList)
	{
		UpdateRoleListState();
		RefreshRoleList();
	}

	private void OnSkillNotify()
	{
		m_skill.UpdateSkillState();
	}

	private void OnRoleDeadToAlpha(EPopperPartyEvents id, VarList varList)
	{
		if (AzurWorld.popperPartyMgr.IsDead(AzurWorld.playerMgr.myPlayerId))
		{
			m_gbSpectatorNodePc.Value = AppConfigManager.IsPcPlatformForUI;
			m_spectatorNodeMobile.Value = !AppConfigManager.IsPcPlatformForUI;
		}
	}

	private void OnTimeUpdate(float deltaTime)
	{
		if (m_curStateInfo != null && m_curStateInfo.TimeUpdateCall != null)
		{
			m_curStateInfo.TimeUpdateCall();
		}
	}

	public void OnEsc()
	{
	}

	public void OnRefreshTopBar()
	{
	}

	public void OnPopperPartyClickEsc(EPopperPartyEvent id, VarList varList)
	{
	}
}
