using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboDuelPVPEntrance")]
public class PageKiboDuelPVPEntrance : Page, ITopBarRefreshable
{
	protected const string ACTIVE_PVP = "active_pvp";

	protected const string ACTIVE_PVE = "active_pve";

	protected const string BTN_RANDOM_MATCH = "btn_randomMatch";

	protected const string BTN_FRIEND_INVITE = "btn_friendInvite";

	protected const string TEXT_MATCH = "text_match";

	protected const string TEXT_INVITE = "text_invite";

	protected const string TXT_OPEN_TIME_TIP = "txt_openTimeTip";

	protected const string TXT_END_TIME_TIP = "txt_endTimeTip";

	protected const string BTN_RANK_ACTIVITY = "btn_rankActivity";

	protected const string BTN_REWARDS = "btn_rewards";

	protected const string TXT_REWARDS = "txt_rewards";

	protected const string ACTIVE_LOCK_RANK = "active_lockRank";

	protected const string ACTIVE_OPEN_TIME_TIP = "active_openTimeTip";

	protected const string ACTIVE_END_TIME_TIP = "active_endTimeTip";

	protected const string ACTIVE_RANK_SHOW = "active_rankShow";

	protected const string ACTIVE_REWARDS = "active_rewards";

	protected const string TEXT_RANK_ACTIVITY = "text_rankActivity";

	protected const string ACTIVE_LOCK_MATCH = "active_lockMatch";

	protected const string ACTIVE_LOCK_INVITE = "active_lockInvite";

	protected const string BTN_LOCK_MATCH = "btn_lockMatch";

	protected const string BTN_LOCK_INVITE = "btn_lockInvite";

	protected const string BTN_LOCK_RANK = "btn_lockRank";

	protected const string BTN_PVE = "btn_pve";

	protected const string BTN_GAMEPAD = "btn_Gamepad";

	protected const string TIP_GAMEPAD = "tip_gamepad";

	protected const string IMG_ENEMY = "img_enemy";

	protected const string TEXT_ENEMY = "text_enemy";

	protected const string TEXT_NUM = "text_num";

	protected const string TEXT_RANK_NAME = "text_rankName";

	protected const string TEXT_UI_RANK_NAME = "text_UIRankName";

	protected const string TEXT_UI_RANK_POINTS = "text_UIRankPoints";

	protected const string FILL_AMOUNT_UI_POINTS = "fillAmount_UIPoints";

	protected const string IMG_RANK_ICON = "img_rankIcon";

	protected const string BTN_RANK_TIP = "btn_rankTip";

	protected const string IMG_AREA = "img_area";

	protected const string TXT_AREA = "txt_area";

	protected const string TXT_RECOMMOND_ENEMY = "txt_recommondEnemy";

	protected const string IMG_AREA_BACK = "img_areaBack";

	protected GameObjectBinderWrapBool m_activePvp;

	protected GameObjectBinderWrapBool m_activePve;

	protected LButtonBinderWrap<UnityAction> m_btnRandomMatch;

	protected LButtonBinderWrap<UnityAction> m_btnFriendInvite;

	protected LTextMeshProUGUIBinderWrap<string> m_textMatch;

	protected LTextMeshProUGUIBinderWrap<string> m_textInvite;

	protected LTextMeshProUGUIBinderWrap<string> m_txtOpenTimeTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndTimeTip;

	protected LButtonBinderWrap<UnityAction> m_btnRankActivity;

	protected LButtonBinderWrap<UnityAction> m_btnRewards;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewards;

	protected GameObjectBinderWrapBool m_activeLockRank;

	protected GameObjectBinderWrapBool m_activeOpenTimeTip;

	protected GameObjectBinderWrapBool m_activeEndTimeTip;

	protected GameObjectBinderWrapBool m_activeRankShow;

	protected GameObjectBinderWrapBool m_activeRewards;

	protected LTextMeshProUGUIBinderWrap<string> m_textRankActivity;

	protected GameObjectBinderWrapBool m_activeLockMatch;

	protected GameObjectBinderWrapBool m_activeLockInvite;

	protected LButtonBinderWrap<UnityAction> m_btnLockMatch;

	protected LButtonBinderWrap<UnityAction> m_btnLockInvite;

	protected LButtonBinderWrap<UnityAction> m_btnLockRank;

	protected LButtonBinderWrap<UnityAction> m_btnPve;

	protected LButtonBinderWrap<UnityAction> m_btnGamepad;

	protected GameObjectBinderWrapBool m_tipGamepad;

	protected LImageBinderWrap<string> m_imgEnemy;

	protected LTextMeshProUGUIBinderWrap<string> m_textEnemy;

	protected LTextMeshProUGUIBinderWrap<string> m_textNum;

	protected LTextMeshProUGUIBinderWrap<string> m_textRankName;

	protected LTextMeshProUGUIBinderWrap<string> m_textUirankName;

	protected LTextMeshProUGUIBinderWrap<string> m_textUirankPoints;

	protected LImageBinderWrapFloat m_fillAmountUipoints;

	protected LImageBinderWrap<string> m_imgRankIcon;

	protected LButtonBinderWrap<UnityAction> m_btnRankTip;

	protected LImageBinderWrap<string> m_imgArea;

	protected LTextMeshProUGUIBinderWrap<string> m_txtArea;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecommondEnemy;

	protected LImageBinderWrap<string> m_imgAreaBack;

	protected const string PVE_OFFSET = "pve_offset";

	protected const string MODULE_COMMON_TAB = "moduleCommonTab";

	protected const string MODULE_RANK_SHOW = "moduleRankShow";

	protected const string REDDOT_SMALL = "reddotSmall";

	protected RectTransform m_pveOffset;

	protected RectTransform m_moduleCommonTab;

	protected RectTransform m_moduleRankShow;

	protected RectTransform m_reddotSmall;

	private const string NPC_ID_OPTION = "npcId";

	private ModuleCommonTab m_ModuleCommonTab;

	private ModuleRankShow m_ModuleRankShow;

	private UINPCLightModule npcLight;

	protected EntityHandle m_EntityHandle;

	private TimerComponent m_TimerComponent;

	private bool m_hasVirtualCamera;

	private int m_pveLevelId;

	private int m_pveLevelGroupId;

	private const int SYSTEMID_RANK = 1017;

	private const int SYSTEMID_MATCH = 1014;

	private const int SYSTEMID_INVITE = 1015;

	private const int SYSTEMID_PVP = 1018;

	private KiboArenaRankInfo m_rankInfo;

	private int m_selectedTab = 1;

	private bool m_isOpenedByNpc;

	private readonly Dictionary<kiboDuelPVPEntranceTab, int> m_mapEntranceTab = new Dictionary<kiboDuelPVPEntranceTab, int>
	{
		{
			kiboDuelPVPEntranceTab.pve,
			1
		},
		{
			kiboDuelPVPEntranceTab.pvp,
			2
		}
	};

	private const string PVE_AREA = "pveArea";

	private const string PVP_AREA = "pvpArea";

	public override void BindComponent()
	{
		base.BindComponent();
		m_pveOffset = bind.GetComponent<RectTransform>("pve_offset");
		m_moduleCommonTab = bind.GetComponent<RectTransform>("moduleCommonTab");
		m_moduleRankShow = bind.GetComponent<RectTransform>("moduleRankShow");
		m_reddotSmall = bind.GetComponent<RectTransform>("reddotSmall");
		m_activePvp = new GameObjectBinderWrapBool("active_pvp", bind);
		m_activePve = new GameObjectBinderWrapBool("active_pve", bind);
		m_btnRandomMatch = new LButtonBinderWrap<UnityAction>("btn_randomMatch", bind);
		m_btnFriendInvite = new LButtonBinderWrap<UnityAction>("btn_friendInvite", bind);
		m_textMatch = new LTextMeshProUGUIBinderWrap<string>("text_match", bind);
		m_textInvite = new LTextMeshProUGUIBinderWrap<string>("text_invite", bind);
		m_txtOpenTimeTip = new LTextMeshProUGUIBinderWrap<string>("txt_openTimeTip", bind);
		m_txtEndTimeTip = new LTextMeshProUGUIBinderWrap<string>("txt_endTimeTip", bind);
		m_btnRankActivity = new LButtonBinderWrap<UnityAction>("btn_rankActivity", bind);
		m_btnRewards = new LButtonBinderWrap<UnityAction>("btn_rewards", bind);
		m_txtRewards = new LTextMeshProUGUIBinderWrap<string>("txt_rewards", bind);
		m_activeLockRank = new GameObjectBinderWrapBool("active_lockRank", bind);
		m_activeOpenTimeTip = new GameObjectBinderWrapBool("active_openTimeTip", bind);
		m_activeEndTimeTip = new GameObjectBinderWrapBool("active_endTimeTip", bind);
		m_activeRankShow = new GameObjectBinderWrapBool("active_rankShow", bind);
		m_activeRewards = new GameObjectBinderWrapBool("active_rewards", bind);
		m_textRankActivity = new LTextMeshProUGUIBinderWrap<string>("text_rankActivity", bind);
		m_activeLockMatch = new GameObjectBinderWrapBool("active_lockMatch", bind);
		m_activeLockInvite = new GameObjectBinderWrapBool("active_lockInvite", bind);
		m_btnLockMatch = new LButtonBinderWrap<UnityAction>("btn_lockMatch", bind);
		m_btnLockInvite = new LButtonBinderWrap<UnityAction>("btn_lockInvite", bind);
		m_btnLockRank = new LButtonBinderWrap<UnityAction>("btn_lockRank", bind);
		m_btnPve = new LButtonBinderWrap<UnityAction>("btn_pve", bind);
		m_btnGamepad = new LButtonBinderWrap<UnityAction>("btn_Gamepad", bind);
		m_tipGamepad = new GameObjectBinderWrapBool("tip_gamepad", bind);
		m_imgEnemy = new LImageBinderWrap<string>("img_enemy", bind);
		m_textEnemy = new LTextMeshProUGUIBinderWrap<string>("text_enemy", bind);
		m_textNum = new LTextMeshProUGUIBinderWrap<string>("text_num", bind);
		m_textRankName = new LTextMeshProUGUIBinderWrap<string>("text_rankName", bind);
		m_textUirankName = new LTextMeshProUGUIBinderWrap<string>("text_UIRankName", bind);
		m_textUirankPoints = new LTextMeshProUGUIBinderWrap<string>("text_UIRankPoints", bind);
		m_fillAmountUipoints = new LImageBinderWrapFloat("fillAmount_UIPoints", bind);
		m_imgRankIcon = new LImageBinderWrap<string>("img_rankIcon", bind);
		m_btnRankTip = new LButtonBinderWrap<UnityAction>("btn_rankTip", bind);
		m_imgArea = new LImageBinderWrap<string>("img_area", bind);
		m_txtArea = new LTextMeshProUGUIBinderWrap<string>("txt_area", bind);
		m_txtRecommondEnemy = new LTextMeshProUGUIBinderWrap<string>("txt_recommondEnemy", bind);
		m_imgAreaBack = new LImageBinderWrap<string>("img_areaBack", bind);
	}

	public override void Created()
	{
		m_ModuleCommonTab = AddModule<ModuleCommonTab, GameObject>(this, m_moduleCommonTab?.gameObject);
		if (m_ModuleCommonTab == null)
		{
			MJLog.LogError("奇波对决pvp入口, ModuleCommonTab模块初始化失败", ELogModule.KiboArena);
		}
		m_ModuleRankShow = AddModule<ModuleRankShow, GameObject>(this, m_moduleRankShow?.gameObject);
		if (m_ModuleRankShow == null)
		{
			MJLog.LogError("奇波对决pvp入口, ModuleRankShow模块初始化失败", ELogModule.KiboArena);
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_isOpenedByNpc = IsOpenedByNpc();
		m_rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (m_rankInfo == null)
		{
			MJLog.LogError("奇波擂台排位赛 11862信息未同步", ELogModule.KiboArena);
			return;
		}
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.KiboAreaRrankUpdate, OnRankInfoUpdated);
		RegisterBtnCallBacks();
		initModuleCommonTab();
		SetRankActivityLock();
		initPveModule();
		initView();
		UpdateRedDots();
		InitTimer();
		UIPageAreaStateMachine.instance.AddKeyListener(name, "pveArea", EInputKeyType.EGamepadUI_L1, OnSwitchToPve);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "pveArea", EInputKeyType.EGamepadUI_R1, OnSwitchToPvp);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "pvpArea", EInputKeyType.EGamepadUI_L1, OnSwitchToPve);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "pvpArea", EInputKeyType.EGamepadUI_R1, OnSwitchToPvp);
		GameAudioManager.PlaySound("Play_Music_GamePlay_Qibo_Ring_PVP_Interface");
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshView();
		RefreshRankView();
		if (options is PageKiboDuelPVPEntranceOption pageKiboDuelPVPEntranceOption)
		{
			m_selectedTab = (int)pageKiboDuelPVPEntranceOption.tab;
		}
		string text = ((m_selectedTab == m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pve)) ? "pveArea" : "pvpArea");
		if (inputActionBinding != null)
		{
			inputActionBinding.m_DefaultAreaName = text;
		}
		if (navigationBinding != null)
		{
			navigationBinding.m_DefaultSelectedName = text;
		}
		m_ModuleCommonTab.SetSelectTabId(m_selectedTab);
		OnSelectedTab(m_selectedTab);
	}

	public override void OnHide()
	{
	}

	public override void OnClose()
	{
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiboAreaRrankUpdate, OnRankInfoUpdated);
		unRegisterBtnCallBacks();
		RemoveRedDots();
		m_TimerComponent?.ClearTimer();
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "pveArea", EInputKeyType.EGamepadUI_L1, OnSwitchToPve);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "pveArea", EInputKeyType.EGamepadUI_R1, OnSwitchToPvp);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "pvpArea", EInputKeyType.EGamepadUI_L1, OnSwitchToPve);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "pvpArea", EInputKeyType.EGamepadUI_R1, OnSwitchToPvp);
		GameAudioManager.PlaySound("Stop_Music_GamePlay_Qibo_Ring_PVP_Interface");
		base.OnClose();
	}

	public void OnRefreshTopBar()
	{
		IntegrateModule_TopBar topBarModule = AzurWorld.IntegrateMgr.TopBarModule;
		if (topBarModule != null)
		{
			topBarModule.SetTopBarMainBtnVisible(!m_isOpenedByNpc);
			topBarModule.SetTopBarCloseBtnVisible(m_isOpenedByNpc);
		}
	}

	private bool IsOpenedByNpc()
	{
		if (!(options is LuaUIOptions { table: not null } luaUIOptions))
		{
			return false;
		}
		if (luaUIOptions.table.ContainsKey("npcId"))
		{
			return !string.IsNullOrEmpty(luaUIOptions.Get<string>("npcId"));
		}
		return false;
	}

	private void InitTimer()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		m_TimerComponent.AddTimer(name, (float SetTime) =>
		{
			RefreshView();
		}, 1f);
	}

	private void RefreshView()
	{
		m_rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (TimeUtility.NowServer < (double)m_rankInfo.startTime || TimeUtility.NowServer > (double)m_rankInfo.endTime)
		{
			SetRankLockView(isUnlock: false);
			return;
		}
		SetRankLockView(AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1017));
		string arg = TimeUtility.LeftCountdownShow(m_rankInfo.endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_DAY_WORD);
		m_txtEndTimeTip.Value = TDWordsTable.Get("ui_kiboDuel_62", arg);
	}

	private void OnRankActivityEnd(EKiboArenaSystemEvent e, VarList v)
	{
		RefreshView();
		TryShowSeasonReset();
	}

	private void OnRankInfoUpdated(EKiboDuelArenaEvent e, VarList v)
	{
		RefreshRankView();
		TryShowSeasonReset();
	}

	private void TryShowSeasonReset()
	{
		m_rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (m_rankInfo.isNewSeason && m_rankInfo.isSeasonRankSynced)
		{
			m_rankInfo.isNewSeason = false;
			UIManager.Open("pageKiboDuelPVPRankReset");
		}
	}

	private void RegisterBtnCallBacks()
	{
		m_btnRandomMatch.Add = OnClick_RandomMatch;
		m_btnFriendInvite.Add = OnClick_InviteFriend;
		m_btnRankActivity.Add = OnClick_RankActivity;
		m_btnRewards.Add = OnClick_OpenRewardsPage;
		m_btnRankTip.Add = OnClickRankTip;
		m_btnLockRank.Add = OnClick_lockRank;
		m_btnLockMatch.Add = OnClick_lockMatch;
		m_btnLockInvite.Add = OnClick_lockInvite;
		m_btnPve.Add = OnClick_Pve;
		m_btnGamepad.Add = OnClick_Pve;
	}

	private void unRegisterBtnCallBacks()
	{
		m_btnRandomMatch.Remove = OnClick_RandomMatch;
		m_btnFriendInvite.Remove = OnClick_InviteFriend;
		m_btnRankActivity.Remove = OnClick_RankActivity;
		m_btnRewards.Remove = OnClick_OpenRewardsPage;
		m_btnRankTip.Remove = OnClickRankTip;
		m_btnLockRank.Remove = OnClick_lockRank;
		m_btnLockMatch.Remove = OnClick_lockMatch;
		m_btnLockInvite.Remove = OnClick_lockInvite;
		m_btnPve.Remove = OnClick_Pve;
		m_btnGamepad.Remove = OnClick_Pve;
	}

	private void UpdateRedDots()
	{
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.KiboArenaRankActivityEnd, OnRankActivityEnd);
		AzurWorld.RedDotMgr.BindRedDotRenderer("KiboArenaRankReward", new RedDotRenderConfig(m_reddotSmall.gameObject));
		AzurWorld.RedDotMgr?.BindRedDotRenderer("KiboDuelAreaLevelReward_PVPEntrance", new RedDotRenderConfig(m_pveOffset, new Vector2(-74f, -68f)));
		AzurWorld.RedDotMgr.RefreshRedDot("KiboArenaRankReward");
	}

	private void RemoveRedDots()
	{
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.KiboArenaRankActivityEnd, OnRankActivityEnd);
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("KiboDuelAreaLevelReward_PVPEntrance");
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("KiboArenaRankReward");
	}

	private void initView()
	{
		m_textMatch.Value = TDWordsTable.GetValue("ui_kibo_duel_pvp_01");
		m_textInvite.Value = TDWordsTable.GetValue("ui_kibo_duel_pvp_02");
		m_textRankActivity.Value = TDWordsTable.GetValue("ui_kiboDuel_61");
		m_txtRewards.Value = TDWordsTable.GetValue("ui_kiboDuel_64");
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("KIBO_DUEL_PVP_COMPETITION_TIME_PERIOD"));
		string arg = string.Format("{0}:{1}", readOnlyList.get_Item(0).get_Item(0), (readOnlyList.get_Item(0).get_Item(1) == 0) ? "00" : ((object)readOnlyList.get_Item(0).get_Item(1)));
		string arg2 = string.Format("{0}:{1}", readOnlyList.get_Item(1).get_Item(0), (readOnlyList.get_Item(1).get_Item(1) == 0) ? "00" : ((object)readOnlyList.get_Item(1).get_Item(1)));
		m_txtOpenTimeTip.Value = TDWordsTable.Get("ui_kiboDuel_63", arg, arg2);
		RefreshRankView();
	}

	private void RefreshRankView()
	{
		m_rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		TDKiboDuelCompetitionRank data = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(m_rankInfo.rank);
		m_textUirankName.Value = data.name.value;
		m_imgRankIcon.Value = data.icon[0];
		int rankStartScore = TDKiboDuelCompetitionRankTable.GetRankStartScore(m_rankInfo.rank);
		int rankEndScore = TDKiboDuelCompetitionRankTable.GetRankEndScore(m_rankInfo.rank);
		int num = (int)m_rankInfo.total_point;
		int num2 = num - rankStartScore;
		int num3 = rankEndScore - rankStartScore;
		m_textUirankPoints.Value = StringTool.Format("<color=#CA9B4A>{0}</color>/{1}", num, rankEndScore);
		m_fillAmountUipoints.Value = ((num3 == 0) ? 1f : ((float)num2 / (float)num3));
	}

	private void initRankView()
	{
		m_ModuleRankShow.RefreshView(EKiboArenaRankShowType.Entrance, (int)m_rankInfo.total_point);
	}

	private void initPveModule()
	{
		GetRecommondKiboArenaNpc();
		TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(m_pveLevelGroupId);
		m_imgEnemy.Value = data.npcHeadIcon[0];
		TDKiboDuel data2 = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_pveLevelId);
		int worldSpawnerId = data2.worldSpawnerId;
		m_textEnemy.Value = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldSpawnerId).name.value;
		m_textNum.Value = data2.recommendLevel.ToString();
		m_textRankName.Value = data.npcTitle.get_Item(0).value;
		TDArea data3 = TDBaseTable<TDAreaTable, TDArea, int>.GetData(data.area);
		m_txtArea.Value = data3.areaName.value;
		m_imgArea.Value = data3.iconKiboDuelArea[0];
		m_imgAreaBack.Value = data3.areaKiboDuelBg[0];
	}

	private void initModuleCommonTab()
	{
		List<CellCommonTabData> list = new List<CellCommonTabData>(2);
		bool flag = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1018);
		list.Add(new CellCommonTabData(m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pve), TDWordsTable.GetValue("ui_kiboDuel_65")));
		list.Add(new CellCommonTabData(m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pvp), TDWordsTable.GetValue("ui_kiboDuel_66"), !flag, (int tabId) =>
		{
			if (tabId == m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pvp) && !AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1018))
			{
				WorldAdapter.ShowFlyMsg(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1018).lockTips.value);
			}
		}));
		m_ModuleCommonTab.InitTabListData(list);
		m_ModuleCommonTab.SetSelectTabId(1);
		OnSelectedTab(1);
		m_ModuleCommonTab.AddSelectTabListener(OnSelectedTab);
	}

	private void SetRankActivityLock()
	{
		bool rankLockView = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1017);
		SetRankLockView(rankLockView);
		m_activeLockMatch.Value = !AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1014);
		m_activeLockInvite.Value = !AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1015);
		bool value = m_activeLockMatch.Value;
		bool value2 = m_activeLockInvite.Value;
		if (m_btnRandomMatch.bindData.obj is LSelectable lSelectable)
		{
			lSelectable.interactable = !value;
			lSelectable.SetShouldBeManaged(!value);
		}
		if (m_btnFriendInvite.bindData.obj is LSelectable lSelectable2)
		{
			lSelectable2.interactable = !value2;
			lSelectable2.SetShouldBeManaged(!value2);
		}
	}

	private void SetRankLockView(bool isUnlock)
	{
		m_activeLockRank.Value = !isUnlock;
		m_activeOpenTimeTip.Value = isUnlock;
		m_activeEndTimeTip.Value = isUnlock;
		m_activeRewards.Value = isUnlock;
		if (m_btnRankActivity.bindData.obj is LSelectable lSelectable)
		{
			lSelectable.interactable = isUnlock;
			lSelectable.SetShouldBeManaged(isUnlock);
		}
		m_tipGamepad.Value = isUnlock;
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}

	private void OnClick_RandomMatch()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("mode", 5);
		UIManager.Open("pagePetDuelMain", luaOptions);
	}

	private void OnClick_InviteFriend()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("type", 3);
		UIManager.Open("pageMultiCoopInviteTip", luaOptions);
	}

	private void OnClick_RankActivity()
	{
		if (AzurWorld.KiboArenaSystemMgr.CheckAndTipIsInMatchTime())
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("mode", 5);
			luaOptions.table.Set("isRank", value: true);
			UIManager.Open("pagePetDuelMain", luaOptions);
		}
	}

	private void OnClick_lockRank()
	{
		if (TimeUtility.NowServer < (double)m_rankInfo.startTime || TimeUtility.NowServer > (double)m_rankInfo.endTime)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_74"));
		}
		else
		{
			WorldAdapter.ShowFlyMsg(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1017).lockTips.value);
		}
	}

	private void OnClick_lockMatch()
	{
		WorldAdapter.ShowFlyMsg(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1014).lockTips.value);
	}

	private void OnClick_lockInvite()
	{
		WorldAdapter.ShowFlyMsg(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1015).lockTips.value);
	}

	private void OnClick_Pve()
	{
		int duelId = m_pveLevelId;
		if (!TDKiboDuelTable.TryGetAreaByDuelId(duelId, out var areaId))
		{
			MJLog.LogError("奇波擂台跳转未找到有效地区，duelId:{0}", duelId, ELogModule.KiboArena);
			return;
		}
		int WorldArea = TDBaseTable<TDAreaTable, TDArea, int>.GetData(areaId).worldAreaId;
		if (WorldArea <= 0)
		{
			MJLog.LogError("奇波擂台跳转未找到有效地图区域，duelId:{0}, areaId:{1}", duelId, areaId, ELogModule.KiboArena);
			return;
		}
		PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
		pageBigMapOptions.areaId = WorldArea;
		UIManager.Open("pageBigMap", pageBigMapOptions, (bool success) =>
		{
			if (success)
			{
				PageBigMap page = UIManager.GetPage<PageBigMap>("pageBigMap");
				page?.RebuildMapForArea(WorldArea);
				page?.OnClickKiboArenaButton(duelId);
			}
		});
	}

	private void OnClick_OpenRewardsPage()
	{
		UIManager.Open("pageKiboDuelPVPRankReward");
	}

	private void OnClickRankTip()
	{
		UIManager.Open("pageKiboDuelRankShow");
	}

	private void OnSelectedTab(int tabId)
	{
		if (tabId == m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pvp))
		{
			TryShowSeasonReset();
		}
		m_activePvp.Value = tabId == m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pvp);
		m_activePve.Value = tabId == m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pve);
		m_selectedTab = tabId;
		if (m_selectedTab == m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pve))
		{
			UIPageAreaStateMachine.instance.ReplaceArea(name, "pveArea", 0);
		}
		else
		{
			UIPageAreaStateMachine.instance.ReplaceArea(name, "pvpArea", 0);
		}
	}

	private void GetRecommondKiboArenaNpc()
	{
		List<int> list = new List<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		(List<int>, Dictionary<int, int>) recommondKiboArenaNpc = AzurWorld.KiboArenaSystemMgr.GetRecommondKiboArenaNpc();
		list = recommondKiboArenaNpc.Item1;
		dictionary = recommondKiboArenaNpc.Item2;
		m_pveLevelId = list.get_Item(0);
		m_pveLevelGroupId = dictionary.GetValueOrDefault(list.get_Item(0), 0);
	}

	private void OnSwitchToPve(bool isPress)
	{
		if (m_selectedTab != m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pve))
		{
			m_ModuleCommonTab.SetSelectTabId(m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pve));
		}
	}

	private void OnSwitchToPvp(bool isPress)
	{
		if (m_selectedTab != m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pvp))
		{
			m_ModuleCommonTab.SetSelectTabId(m_mapEntranceTab.get_Item(kiboDuelPVPEntranceTab.pvp));
		}
	}
}
