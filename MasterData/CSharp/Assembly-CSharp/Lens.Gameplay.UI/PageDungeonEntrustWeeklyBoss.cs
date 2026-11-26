using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageDungeonEntrustWeeklyBoss")]
public class PageDungeonEntrustWeeklyBoss : Page, ICheckable, ITopBarRefreshable, IEscSystem, IUISystem
{
	protected const string TXT_TITLE = "txt_title";

	protected const string ON_CLICK_SINGLE = "on_click_single";

	protected const string ON_CLICK_MULTI = "on_click_multi";

	protected const string IMG_BG = "img_bg";

	protected const string IMG_BOSS = "img_boss";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LButtonBinderWrap<UnityAction> m_onClickSingle;

	protected LButtonBinderWrap<UnityAction> m_onClickMulti;

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgBoss;

	protected const string BTN_PREV_BOSS = "btn_prev_boss";

	protected const string BTN_NEXT_BOSS = "btn_next_boss";

	protected const string BTN_PREV_DIFFICULTY = "btn_prev_difficulty";

	protected const string BTN_NEXT_DIFFICULTY = "btn_next_difficulty";

	protected const string LIST_CONDITIONS = "list_conditions";

	protected const string ANIM = "anim";

	protected const string MODULE_REWARD_CONTENT = "module_rewardContent";

	protected const string LIST_BOSSES = "list_bosses";

	protected const string LIST_DIFFICULTIES = "list_difficulties";

	protected LButton m_btnPrevBoss;

	protected LButton m_btnNextBoss;

	protected LButton m_btnPrevDifficulty;

	protected LButton m_btnNextDifficulty;

	protected LList m_listConditions;

	protected Animation m_anim;

	private ModuleWeeklyBossRewardContent m_rewardContent;

	protected LTableView m_listBosses;

	protected LTableView m_listDifficulties;

	private const string OPEN_AUDIO_KEY = "Play_SFX_System_UI_Commission_Page_Open_L3";

	private const float BOSS_LIST_SCROLL_SPEED = 500f;

	private PageWeeklyBossEntrustParam m_param;

	private int m_dungeonGroupId = -1;

	private bool m_isOnlyOne;

	private int m_curTabIndex = -1;

	private int m_curDifficultyId = -1;

	private string m_playingTabAnimName = "anim_WeeklyBoss_show";

	private List<int> m_weeklyDatasList = new List<int>();

	private Dictionary<int, List<int>> m_weeklyDatas = new Dictionary<int, List<int>>();

	private TableComponent<CellDungeonEntrustWeeklyBossTab> m_weeklyBossTabCells;

	private TableComponent<CellDungeonEntrustWeeklyBossDifficultyTab> m_weeklyBossDifficultyTabCells;

	private TableComponent<CellEntrustTaskCondition> m_weeklyBossConditionTabCells;

	private ModuleWeeklyBossCountLimit m_moduleCountLimit;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnPrevBoss = bind.GetComponent<LButton>("btn_prev_boss");
		m_btnNextBoss = bind.GetComponent<LButton>("btn_next_boss");
		m_btnPrevDifficulty = bind.GetComponent<LButton>("btn_prev_difficulty");
		m_btnNextDifficulty = bind.GetComponent<LButton>("btn_next_difficulty");
		m_listConditions = bind.GetComponent<LList>("list_conditions");
		m_anim = bind.GetComponent<Animation>("anim");
		m_rewardContent = AddModule<ModuleWeeklyBossRewardContent, GameObject>(this, bind.GetComponent<UIBinding>("module_rewardContent").gameObject);
		m_listBosses = bind.GetComponent<LTableView>("list_bosses");
		m_listDifficulties = bind.GetComponent<LTableView>("list_difficulties");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_onClickSingle = new LButtonBinderWrap<UnityAction>("on_click_single", bind);
		m_onClickMulti = new LButtonBinderWrap<UnityAction>("on_click_multi", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgBoss = new LImageBinderWrap<string>("img_boss", bind);
	}

	public override void Created()
	{
		LTableView listBosses = m_listBosses;
		listBosses.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listBosses.cellOnUseDelegate, new CellOnUseDelegate(_OnTableViewAddCell));
		LTableView listDifficulties = m_listDifficulties;
		listDifficulties.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listDifficulties.cellOnUseDelegate, new CellOnUseDelegate(_OnDifficultyTableViewAddCell));
		LList listConditions = m_listConditions;
		listConditions.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listConditions.onAddHandler, new Action<GameObject, int, bool>(_OnConditionTableViewAddCell));
		m_onClickSingle.Add = _OnClickSingle;
		m_onClickMulti.Add = _OnClickMulti;
		m_btnPrevDifficulty?.onClick.AddListener(_OnClickPrevDifficulty);
		m_btnNextDifficulty?.onClick.AddListener(_OnClickNextDifficulty);
		m_btnPrevBoss?.onClick.AddListener(_OnClickPrevBoss);
		m_btnNextBoss?.onClick.AddListener(_OnClickNextBoss);
		m_weeklyBossTabCells = AddComponent<TableComponent<CellDungeonEntrustWeeklyBossTab>>();
		m_weeklyBossDifficultyTabCells = AddComponent<TableComponent<CellDungeonEntrustWeeklyBossDifficultyTab>>();
		m_weeklyBossConditionTabCells = AddComponent<TableComponent<CellEntrustTaskCondition>>();
		m_weeklyDatas = AzurWorld.DungeonEntrustManager.m_weeklyDatas;
		SetOptions(options);
	}

	public override void OnPreOpen()
	{
		_RefreshPage();
		if (m_param != null && m_param.isOpenSingleMode)
		{
			_OnClickSingle();
			m_param.isOpenSingleMode = false;
		}
		_RefreshModuleCount(isShow: true);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AudioManager.Play("Play_SFX_System_UI_Commission_Page_Open_L3");
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind == null)
		{
			return;
		}
		if (options is PageWeeklyBossEntrustParam param)
		{
			m_param = param;
			AzurWorld.DungeonEntrustManager.SetLastVisitWeeklyBossId(m_param.dungeonGroupId);
			m_dungeonGroupId = m_param.dungeonGroupId;
			m_isOnlyOne = m_param.isOnlyOne;
		}
		else
		{
			if (!(options is LuaUIOptions luaUIOptions))
			{
				return;
			}
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null && luaTable.ContainsKey(1))
			{
				int num = luaTable.Get<int>(1);
				int num2 = (luaTable.ContainsKey(2) ? AzurWorld.DungeonEntrustManager.GetWeeklyBossDifficulty(num, luaTable.Get<int>(2)) : AzurWorld.DungeonEntrustManager.GetWeeklyBossDefaultDifficulty(num));
				int num3 = m_weeklyDatas.get_Item(num).get_Item(num2);
				num = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(num3).dungeongroup;
				if (AzurWorld.DungeonEntrustManager.GetWeeklyBossUnlockedByTabId(num3, out var condList))
				{
					AzurWorld.DungeonEntrustManager.SetLastVisitWeeklyBossId(num);
					AzurWorld.DungeonEntrustManager.SetLastVisitWeeklyDifficultyId(num, num2);
				}
				else
				{
					int condId = AzurWorld.ConditionMgr.CreateCond(condList, null);
					AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", AzurWorld.ConditionMgr.GetCond(condId)?.ShowMsg(), isChangeSceneClear: true);
				}
			}
		}
	}

	public override void OnShow()
	{
		_RefreshPage();
		_RefreshModuleCount(isShow: true);
		_OpenAccessoryBagAfterRestore();
	}

	private void _OpenAccessoryBagAfterRestore()
	{
		if (m_param != null && m_param.openAccessoryBagAfterRestore)
		{
			m_param.openAccessoryBagAfterRestore = false;
			PageBagOptions pageBagOptions = ClassManager.Get<PageBagOptions>();
			pageBagOptions.jumpType = 2;
			UIManager.Open("pageBag", pageBagOptions);
		}
	}

	public override void OnHide()
	{
		_RefreshModuleCount(isShow: false);
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage != null && topPage.name == name)
		{
			_RefreshModuleCount(isShow: true);
			_OpenAccessoryBagAfterRestore();
		}
		else
		{
			_RefreshModuleCount(isShow: false);
		}
	}

	public override void OnClose()
	{
		LTableView listBosses = m_listBosses;
		listBosses.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listBosses.cellOnUseDelegate, new CellOnUseDelegate(_OnTableViewAddCell));
		LTableView listDifficulties = m_listDifficulties;
		listDifficulties.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listDifficulties.cellOnUseDelegate, new CellOnUseDelegate(_OnDifficultyTableViewAddCell));
		LList listConditions = m_listConditions;
		listConditions.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listConditions.onAddHandler, new Action<GameObject, int, bool>(_OnConditionTableViewAddCell));
		m_onClickSingle.Remove = _OnClickSingle;
		m_onClickMulti.Remove = _OnClickMulti;
		m_btnPrevDifficulty?.onClick.RemoveAllListeners();
		m_btnNextDifficulty?.onClick.RemoveAllListeners();
		m_btnPrevBoss?.onClick.RemoveAllListeners();
		m_btnNextBoss?.onClick.RemoveAllListeners();
		_RefreshSelectRedDot();
		ClearAllModules();
		_RefreshModuleCount(isShow: false);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
		base.OnClose();
	}

	private void OnPageClose(EUIStatus id, VarList args)
	{
		if (args.GetString(0) == "pageDungeonEntrustWeeklyBossSingle")
		{
			_RefreshPage();
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnEsc);
	}

	public void OnEsc()
	{
		if (m_param == null || !m_param.blockEscDuringMultipleTeamTransition)
		{
			UIManager.Close(name);
		}
	}

	public override bool GamepadEsc()
	{
		if (m_param != null && m_param.blockEscDuringMultipleTeamTransition)
		{
			return true;
		}
		return base.GamepadEsc();
	}

	private void _RefreshPage()
	{
		if (m_isOnlyOne)
		{
			m_listConditions.totalCount = 0;
		}
		else
		{
			m_weeklyDatasList.Clear();
			foreach (KeyValuePair<int, List<int>> weeklyData in m_weeklyDatas)
			{
				if (AzurWorld.DungeonEntrustManager.GetWeeklyBossUnlocked(weeklyData.Key))
				{
					m_weeklyDatasList.Add(weeklyData.Key);
				}
			}
			m_dungeonGroupId = AzurWorld.DungeonEntrustManager.GetLastVisitWeeklyBossId();
			if (!m_weeklyDatasList.Contains(m_dungeonGroupId) && m_weeklyDatasList.Count > 0)
			{
				m_dungeonGroupId = m_weeklyDatasList.get_Item(0);
			}
			m_listBosses.totalCount = m_weeklyDatasList.Count;
		}
		m_curTabIndex = m_weeklyDatasList.FindIndex((int item) => item == m_dungeonGroupId);
		m_listBosses.ReloadData(m_curTabIndex, fillViewRect: true, refreshImmediately: true);
		_OnSelectDungeonGroup(m_dungeonGroupId, firstRefresh: true);
	}

	private void _OnTabClicked(int tabIndex)
	{
		if (tabIndex >= 0 && tabIndex < m_weeklyDatasList.Count && m_curTabIndex != tabIndex)
		{
			m_curTabIndex = tabIndex;
			_OnSelectDungeonGroup(m_weeklyDatasList.get_Item(tabIndex));
			AnimationState animationState = m_anim.get_Item(m_playingTabAnimName);
			if (animationState != null)
			{
				m_anim.Stop(m_playingTabAnimName);
				animationState.time = 0f;
			}
			m_anim.Play(m_playingTabAnimName);
		}
	}

	private void _OnDifficultyClicked(int difficultyId)
	{
		_OnSelectDifficultyTab(difficultyId);
	}

	private void _OnSelectDungeonGroup(int dungeonGroupId, bool firstRefresh = false)
	{
		if (m_dungeonGroupId == dungeonGroupId && !firstRefresh)
		{
			return;
		}
		m_dungeonGroupId = dungeonGroupId;
		AudioManager.Play("Play_SFX_System_UI_WeekBoss_Whoosh");
		AzurWorld.DungeonEntrustManager.SetLastVisitWeeklyBossId(m_dungeonGroupId);
		if (!m_weeklyDatas.ContainsKey(m_dungeonGroupId) || m_weeklyDatas.get_Item(dungeonGroupId).Count == 0)
		{
			return;
		}
		foreach (CellDungeonEntrustWeeklyBossTab weeklyBossTabCell in m_weeklyBossTabCells)
		{
			weeklyBossTabCell.Select(weeklyBossTabCell.GetIndex() == m_curTabIndex);
		}
		m_listDifficulties.totalCount = m_weeklyDatas.get_Item(dungeonGroupId).Count;
		int lastVisitWeeklyDifficultyId = AzurWorld.DungeonEntrustManager.GetLastVisitWeeklyDifficultyId(m_dungeonGroupId);
		if (lastVisitWeeklyDifficultyId >= 0 && lastVisitWeeklyDifficultyId < m_weeklyDatas.get_Item(dungeonGroupId).Count)
		{
			m_curDifficultyId = lastVisitWeeklyDifficultyId;
		}
		else
		{
			m_curDifficultyId = AzurWorld.DungeonEntrustManager.GetWeeklyBossDefaultDifficulty(m_dungeonGroupId);
		}
		m_listDifficulties.ReloadData(m_curDifficultyId, fillViewRect: true, refreshImmediately: true);
		_OnSelectDifficultyTab(m_curDifficultyId);
	}

	private void _OnSelectDifficultyTab(int difficultyId)
	{
		try
		{
			m_curDifficultyId = difficultyId;
			int num = m_weeklyDatas.get_Item(m_dungeonGroupId).get_Item(m_curDifficultyId);
			TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(num);
			m_imgBg.Value = data.bossBg[0];
			m_imgBoss.Value = data.bossIcon[0];
			m_txtTitle.Value = data.name.ToString();
			foreach (CellDungeonEntrustWeeklyBossDifficultyTab weeklyBossDifficultyTabCell in m_weeklyBossDifficultyTabCells)
			{
				weeklyBossDifficultyTabCell.Select(weeklyBossDifficultyTabCell.GetIndex() == m_curDifficultyId);
			}
			m_listConditions.totalCount = 3;
			m_listConditions.ReloadData(isReload: true);
			m_rewardContent.SetData(num);
			_RefreshSelectRedDot();
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
		}
		AzurWorld.DungeonEntrustManager.SetLastVisitWeeklyDifficultyId(m_dungeonGroupId, difficultyId);
	}

	private void _RefreshSelectRedDot()
	{
		if (m_weeklyDatas.ContainsKey(m_dungeonGroupId) && m_curDifficultyId >= 0 && m_curDifficultyId < m_weeklyDatas.get_Item(m_dungeonGroupId).Count)
		{
			int tabId = m_weeklyDatas.get_Item(m_dungeonGroupId).get_Item(m_curDifficultyId);
			string weeklyRedDotName = AzurWorld.DungeonEntrustManager.GetWeeklyRedDotName(tabId);
			if (!AzurWorld.RedDotMgr.HaveNew(weeklyRedDotName))
			{
				AzurWorld.RedDotMgr.MarkNew(weeklyRedDotName);
				AzurWorld.RedDotMgr.RefreshRedDot(weeklyRedDotName);
			}
		}
	}

	private void _RefreshModuleCount(bool isShow)
	{
		if (isShow && m_moduleCountLimit == null)
		{
			m_moduleCountLimit = AzurWorld.IntegrateMgr.TopBarModule.RegisterCustomModule<ModuleWeeklyBossCountLimit>(ModuleCommonTopBar.ModuleInsertPosition.First);
		}
		else if (!isShow && m_moduleCountLimit != null)
		{
			AzurWorld.IntegrateMgr.TopBarModule.UnRegisterCustomModule<ModuleWeeklyBossCountLimit>(m_moduleCountLimit.gameObject);
			m_moduleCountLimit = null;
		}
	}

	public bool Check(UIOptions options)
	{
		if (options is PageWeeklyBossEntrustParam { chekcGuid: not false } && LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return false;
		}
		return PageDungeonEntrustEntrance.DungeonEntrustCheck(options);
	}

	private void _OnTableViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellDungeonEntrustWeeklyBossTab cellDungeonEntrustWeeklyBossTab = m_weeklyBossTabCells.Spawn(go, id);
		if (id >= 0 && id < m_weeklyDatasList.Count)
		{
			cellDungeonEntrustWeeklyBossTab.Refresh(id, TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(m_weeklyDatas.get_Item(m_weeklyDatasList.get_Item(id)).get_Item(0)), _OnTabClicked);
			cellDungeonEntrustWeeklyBossTab.Select(id == m_curTabIndex);
		}
	}

	private void _OnDifficultyTableViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellDungeonEntrustWeeklyBossDifficultyTab cellDungeonEntrustWeeklyBossDifficultyTab = m_weeklyBossDifficultyTabCells.Spawn(go, id);
		if (m_weeklyDatas.ContainsKey(m_dungeonGroupId) && id >= 0 && id < m_weeklyDatas.get_Item(m_dungeonGroupId).Count)
		{
			TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(m_weeklyDatas.get_Item(m_dungeonGroupId).get_Item(id));
			cellDungeonEntrustWeeklyBossDifficultyTab.Refresh(id, data, _OnDifficultyClicked, id < m_weeklyDatas.get_Item(m_dungeonGroupId).Count - 1);
			cellDungeonEntrustWeeklyBossDifficultyTab.Select(id == m_curDifficultyId);
		}
	}

	private void _OnConditionTableViewAddCell(GameObject go, int index, bool isAnim)
	{
		CellEntrustTaskCondition cellEntrustTaskCondition = m_weeklyBossConditionTabCells.Spawn(go, index);
		TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(m_weeklyDatas.get_Item(m_dungeonGroupId).get_Item(m_curDifficultyId));
		TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(data.dungeonId);
		List<RewardData> list = index switch
		{
			0 => DataUtil.ParseRewardConfig(data.starRewardShow1), 
			1 => DataUtil.ParseRewardConfig(data.starRewardShow2), 
			2 => DataUtil.ParseRewardConfig(data.starRewardShow3), 
		};
		int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(data.dungeonId);
		cellEntrustTaskCondition.SetConditionData(data2.challengeDes.get_Item(index).ToString(), list.get_Item(0), (multiCampaignStarInfo & (1 << index)) != 0, index < 2);
	}

	private void _OnClickSingle()
	{
		if (StoreManager.GetStore<MultiTeamStore>().GetLevelId() > 0)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			string value = TDWordsTable.GetValue("dungeon_crisiscrusade_team_tips");
			pageCommonTipParams.txtContent = value;
			pageCommonTipParams.confirmCallback = () =>
			{
				StoreManager.GetStore<MultiTeamStore>().ReqExitTeam(isLeader: false, () =>
				{
					_OnStartSingle();
				});
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			_OnStartSingle();
		}
	}

	private void _OnStartSingle()
	{
		PageDungeonEntrustWeeklyBossSingleParam pageDungeonEntrustWeeklyBossSingleParam = ClassManager.Get<PageDungeonEntrustWeeklyBossSingleParam>();
		pageDungeonEntrustWeeklyBossSingleParam.OnReset();
		pageDungeonEntrustWeeklyBossSingleParam.dungeonGroupId = m_dungeonGroupId;
		pageDungeonEntrustWeeklyBossSingleParam.curDifficultyId = m_curDifficultyId;
		pageDungeonEntrustWeeklyBossSingleParam.onClickStart = _OnStartFightSingle;
		UIManager.Open<PageDungeonEntrustWeeklyBossSingle>(pageDungeonEntrustWeeklyBossSingleParam);
	}

	private void _OnClickMulti()
	{
		PageMultipleTeamParams pageMultipleTeamParams = AzurWorld.MultiTeamMgr.ParseDungeonWeeklyConfig(m_weeklyDatas.get_Item(m_dungeonGroupId).get_Item(m_curDifficultyId));
		if (pageMultipleTeamParams == null)
		{
			return;
		}
		MultiTeamStore store = StoreManager.GetStore<MultiTeamStore>();
		if (store.GetLevelId() > 0 && store.GetLevelId() != pageMultipleTeamParams.dungeonId)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			string value = TDWordsTable.GetValue("dungeon_crisiscrusade_team_tips");
			pageCommonTipParams.txtContent = value;
			pageCommonTipParams.confirmCallback = () =>
			{
				StoreManager.GetStore<MultiTeamStore>().ReqExitTeam(isLeader: false, () =>
				{
					_OnStartMulti();
				});
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			_OnStartMulti();
		}
	}

	private void _OnStartMulti()
	{
		AzurWorld.MultiTeamMgr.PreloadMultipleTeamScene();
		Action confirmCallback = () =>
		{
			PageMultipleTeamParams pageMultipleTeamParams = AzurWorld.MultiTeamMgr.ParseDungeonWeeklyConfig(m_weeklyDatas.get_Item(m_dungeonGroupId).get_Item(m_curDifficultyId));
			if (pageMultipleTeamParams != null)
			{
				UIManager.Open<PageMultipleTeam>(pageMultipleTeamParams);
			}
		};
		AzurWorld.DungeonEntrustManager._OnStartPreCheck(m_weeklyDatas.get_Item(m_dungeonGroupId).get_Item(m_curDifficultyId), confirmCallback);
	}

	private void _OnStartFightSingle()
	{
		PageWeeklyBossEntrustParam pageWeeklyBossEntrustParam = ClassManager.Get<PageWeeklyBossEntrustParam>();
		pageWeeklyBossEntrustParam.OnReset();
		pageWeeklyBossEntrustParam.dungeonGroupId = m_dungeonGroupId;
		pageWeeklyBossEntrustParam.isOnlyOne = m_isOnlyOne;
		pageWeeklyBossEntrustParam.chekcGuid = true;
		if (m_isOnlyOne)
		{
			AzurWorld.UIRestoreMgr.TagUIRestoreData("pageDungeonEntrustWeeklyBoss", pageWeeklyBossEntrustParam);
			return;
		}
		PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
		pageDungeonEntrustEntranceParam.OnReset();
		pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.WeeklyBoss;
		pageDungeonEntrustEntranceParam.jumpOptions = pageWeeklyBossEntrustParam;
		pageDungeonEntrustEntranceParam.chekcGuid = true;
		AzurWorld.UIRestoreMgr.TagUIRestoreData("pageDungeonEntrustEntrance", pageDungeonEntrustEntranceParam);
	}

	private void _OnClickPrevDifficulty()
	{
		if (InputManager.IsEnableGamePad && m_curDifficultyId > 0)
		{
			int index = m_curDifficultyId - 1;
			if (m_weeklyBossDifficultyTabCells.TryGetCell(index, out var cell))
			{
				cell?.PerformClick();
			}
		}
	}

	private void _OnClickNextDifficulty()
	{
		if (!InputManager.IsEnableGamePad || !m_weeklyDatas.ContainsKey(m_dungeonGroupId))
		{
			return;
		}
		int num = m_weeklyDatas.get_Item(m_dungeonGroupId).Count - 1;
		if (m_curDifficultyId < num)
		{
			int index = m_curDifficultyId + 1;
			if (m_weeklyBossDifficultyTabCells.TryGetCell(index, out var cell))
			{
				cell?.PerformClick();
			}
		}
	}

	private void _OnClickPrevBoss()
	{
		if (!InputManager.IsEnableGamePad || m_weeklyDatasList.Count <= 0)
		{
			return;
		}
		int num = (m_curTabIndex - 1 + m_weeklyDatasList.Count) % m_weeklyDatasList.Count;
		Action<int> action = (int idx) =>
		{
			if (m_weeklyBossTabCells.TryGetCell(idx, out var cell))
			{
				cell?.PerformClick();
			}
		};
		m_listBosses.ScrollToShowCell(num, 500f, 0, action);
		action(num);
	}

	private void _OnClickNextBoss()
	{
		if (!InputManager.IsEnableGamePad || m_weeklyDatasList.Count <= 0)
		{
			return;
		}
		int num = (m_curTabIndex + 1) % m_weeklyDatasList.Count;
		Action<int> action = (int idx) =>
		{
			if (m_weeklyBossTabCells.TryGetCell(idx, out var cell))
			{
				cell?.PerformClick();
			}
		};
		m_listBosses.ScrollToShowCell(num, 500f, 0, action);
		action(num);
	}
}
