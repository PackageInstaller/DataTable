using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageGameActRedungeonLevel")]
public class PageGameActRedungeonLevel : Page, ICheckable, ITopBarRefreshable
{
	private const string BTN_TASK = "btn_task";

	private const string ACTIVE_SHOP = "active_shop";

	private const string ACTIVE_BTN_BATTLE = "active_btn_battle";

	private const string ON_CLICK_BATTLE = "on_click_battle";

	private const string ACTIVE_BTN_FIGHT_MAX = "active_btn_fight_max";

	private const string ON_CLICK_FIGHT_MAX = "on_click_fight_max";

	private const string ACTIVE_LEVEL_LIST = "active_level_list";

	private const string TEXT_ACT_TIME = "text_act_time";

	private LButtonBinderWrap<UnityAction> m_btnTask;

	private GameObjectBinderWrapBool m_activeShop;

	private GameObjectBinderWrapBool m_activeBtnBattle;

	private LButtonBinderWrap<UnityAction> m_onClickBattle;

	private GameObjectBinderWrapBool m_activeBtnFightMax;

	private LButtonBinderWrap<UnityAction> m_onClickFightMax;

	private GameObjectBinderWrapBool m_activeLevelList;

	private LTextMeshProUGUIBinderWrap<string> m_textActTime;

	private const string LIST_LEVEL = "list_level";

	private const string RECT_MODULE_DETAIL = "rect_module_detail";

	private const string RECT_MODULE_PTSHOPBTN = "rect_module_ptshopBtn";

	private const string RECT_TASK_REDDOT = "rect_task_reddot";

	private const string BTN_ACTIVITY_TASK = "btn_ActivityTask";

	private const string ANIM_BTN_ACTIVITY_TASK = "anim_btn_ActivityTask";

	private const string BTN_PTSHOP = "btn_ptShop";

	private const string ANIM_BTN_PTSHOP = "anim_btn_ptShop";

	private LTableView m_listLevel;

	private RectTransform m_rectModuleDetail;

	private RectTransform m_rectModulePtshopBtn;

	private RectTransform m_rectTaskReddot;

	private LButton m_btnActivityTask;

	private Animation m_animBtnActivityTask;

	private LButton m_btnPtshop;

	private Animation m_animBtnPtshop;

	private List<int> m_levelIdList;

	private TableComponent<CellGameActReDungeonLevel> m_levelCom;

	private Dictionary<int, CellGameActReDungeonLevel> m_levelComDic;

	private ModuleGameActRedungeonDetail m_moduleDetail;

	private ModulePTShopActButton m_modulePTShopButton;

	private ModuleGameActRedungeonExtraReward m_moduleExtraRewardTop;

	private int m_curLevelIndex = -1;

	private int m_curLevelId = -1;

	private int m_countdownTimerId = -1;

	private double m_endTime;

	private bool isInitAnim;

	private bool m_isRestorePageAct;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnTask = new LButtonBinderWrap<UnityAction>("btn_task", bind);
		m_activeShop = new GameObjectBinderWrapBool("active_shop", bind);
		m_activeBtnFightMax = new GameObjectBinderWrapBool("active_btn_fight_max", bind);
		m_onClickFightMax = new LButtonBinderWrap<UnityAction>("on_click_fight_max", bind);
		m_activeBtnBattle = new GameObjectBinderWrapBool("active_btn_battle", bind);
		m_onClickBattle = new LButtonBinderWrap<UnityAction>("on_click_battle", bind);
		m_activeLevelList = new GameObjectBinderWrapBool("active_level_list", bind);
		m_textActTime = new LTextMeshProUGUIBinderWrap<string>("text_act_time", bind);
		m_listLevel = bind.GetComponent<LTableView>("list_level");
		m_rectModuleDetail = bind.GetComponent<RectTransform>("rect_module_detail");
		m_rectModulePtshopBtn = bind.GetComponent<RectTransform>("rect_module_ptshopBtn");
		m_rectTaskReddot = bind.GetComponent<RectTransform>("rect_task_reddot");
		m_btnActivityTask = bind.GetComponent<LButton>("btn_ActivityTask");
		m_animBtnActivityTask = bind.GetComponent<Animation>("anim_btn_ActivityTask");
		m_btnPtshop = bind.GetComponent<LButton>("btn_ptShop");
		m_animBtnPtshop = bind.GetComponent<Animation>("anim_btn_ptShop");
	}

	public override void Created()
	{
		m_moduleDetail = AddModule<ModuleGameActRedungeonDetail, GameObject>(this, m_rectModuleDetail.gameObject);
		m_moduleDetail.OnInitData(RefreshLevelModel);
		m_modulePTShopButton = AddModule<ModulePTShopActButton, GameObject>(this, m_rectModulePtshopBtn.gameObject);
		m_levelCom = AddComponent<TableComponent<CellGameActReDungeonLevel>>();
		LTableView listLevel = m_listLevel;
		listLevel.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listLevel.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellLevel));
		LTableView listLevel2 = m_listLevel;
		listLevel2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(listLevel2.refreshCellsFinish, new RefreshCellsFinish(OnListView_RefreshFinish));
		m_btnTask.Add = OnClickTask;
		m_onClickBattle.Add = OnClickBattle;
		m_onClickFightMax.Add = OnClickFightMax;
		m_btnActivityTask.onPointerEnter.AddListener(OnTaskPointerEnter);
		m_btnActivityTask.onPointerExit.AddListener(OnTaskPointerExit);
		m_btnPtshop.onPointerEnter.AddListener(OnPtShopPointerEnter);
		m_btnPtshop.onPointerExit.AddListener(OnPtShopPointerExit);
		AzurWorld.RedDotMgr.BindRedDotRenderer("GameAct_RepeatEventTaskReward", m_rectTaskReddot.gameObject);
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().RegisterEvent(EGameActReDungeonStoreEvent.refreshLevelData, OnUpdateLevelDataList);
	}

	public override void OnClose()
	{
		StopCountdown();
		LTableView listLevel = m_listLevel;
		listLevel.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listLevel.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellLevel));
		LTableView listLevel2 = m_listLevel;
		listLevel2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(listLevel2.refreshCellsFinish, new RefreshCellsFinish(OnListView_RefreshFinish));
		m_btnTask.Remove = OnClickTask;
		m_onClickBattle.Remove = OnClickBattle;
		m_onClickFightMax.Remove = OnClickFightMax;
		m_btnActivityTask.onPointerEnter.RemoveListener(OnTaskPointerEnter);
		m_btnActivityTask.onPointerExit.RemoveListener(OnTaskPointerExit);
		m_btnPtshop.onPointerEnter.RemoveListener(OnPtShopPointerEnter);
		m_btnPtshop.onPointerExit.RemoveListener(OnPtShopPointerExit);
		if (m_moduleExtraRewardTop != null)
		{
			AzurWorld.IntegrateMgr.TopBarModule.UnRegisterCustomModule<ModuleGameActRedungeonExtraReward>(m_moduleExtraRewardTop.gameObject);
			m_moduleExtraRewardTop = null;
		}
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("GameAct_RepeatEventTaskReward");
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().UnregisterEvent(EGameActReDungeonStoreEvent.refreshLevelData, OnUpdateLevelDataList);
		base.OnClose();
		if (m_isRestorePageAct)
		{
			GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
			PageGameActParams pageGameActParams = ClassManager.Get<PageGameActParams>();
			pageGameActParams.initEventId = store.GetEventId();
			UIManager.Open<PageGameAct>(pageGameActParams);
		}
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (BattleManager.IsInBossBattle())
		{
			return false;
		}
		return true;
	}

	public override void OnPreOpen()
	{
		InitData();
		InitView();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		StopCountdown();
		m_countdownTimerId = TimerMgr.instance.Repeat(RepeatUpdateActTime, 1f);
		RepeatUpdateActTime(0f);
	}

	public override void OnShow()
	{
		base.OnShow();
		InitCurrencyList();
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_moduleExtraRewardTop != null)
		{
			AzurWorld.IntegrateMgr.TopBarModule.UnRegisterCustomModule<ModuleGameActRedungeonExtraReward>(m_moduleExtraRewardTop.gameObject);
			m_moduleExtraRewardTop = null;
		}
	}

	public void OnRefreshTopBar()
	{
		InitCurrencyList();
	}

	private void InitData()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		m_levelComDic = new Dictionary<int, CellGameActReDungeonLevel>();
		GameUtil.SetLocalValue($"IsShowEvent_{store.GetEventId()}", 1);
		AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{store.GetEventId()}");
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
		m_levelIdList = new List<int>(14);
		int curChangeIndex = store.GetCurChangeIndex();
		SetCurChapterLevels(curChangeIndex);
		int num = -1;
		m_isRestorePageAct = false;
		if (options != null)
		{
			if (options is PageGameActRedungeonLevelParam pageGameActRedungeonLevelParam)
			{
				num = pageGameActRedungeonLevelParam.levelId;
				m_isRestorePageAct = pageGameActRedungeonLevelParam.isRestorePageAct;
			}
		}
		else
		{
			num = store.GetCurChallengeLevelId();
			if (num > 0 && !store.IsUnLockLevel(num))
			{
				num = -1;
			}
		}
		m_curLevelIndex = 0;
		if (m_levelIdList.Count > 0 && num > 0)
		{
			int curLevelIndex = 0;
			for (int i = 0; i < m_levelIdList.Count; i++)
			{
				if (num == m_levelIdList.get_Item(i))
				{
					curLevelIndex = i;
					break;
				}
			}
			m_curLevelIndex = curLevelIndex;
		}
		m_curLevelId = m_levelIdList.get_Item(m_curLevelIndex);
		m_endTime = 0.0;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(store.GetEventId());
		if (AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime))
		{
			m_endTime = endTime;
		}
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_Events_Redungeon", t2: true);
	}

	private void InitView()
	{
		int eventId = StoreManager.GetStore<GameActReDungeonStore>().GetEventId();
		if (TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(eventId).ptShopId > 0)
		{
			m_activeShop.Value = true;
			m_modulePTShopButton.OnRefreshData(eventId);
		}
		else
		{
			m_activeShop.Value = false;
		}
		RefreshLevelList();
		RefreshActTimeText();
		RefreshCurLevel();
	}

	public void InitCurrencyList()
	{
		List<int> list = new List<int>();
		int resourceIdByItemId = GameUtil.GetResourceIdByItemId(3);
		if (resourceIdByItemId > 0)
		{
			list.Add(resourceIdByItemId);
		}
		int resourceIdByItemId2 = GameUtil.GetResourceIdByItemId(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(StoreManager.GetStore<GameActReDungeonStore>().GetEventId()).ptCurrencyId);
		if (resourceIdByItemId2 > 0)
		{
			list.Add(resourceIdByItemId2);
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(list);
		if (m_moduleExtraRewardTop == null)
		{
			m_moduleExtraRewardTop = AzurWorld.IntegrateMgr.TopBarModule.RegisterCustomModule<ModuleGameActRedungeonExtraReward>(ModuleCommonTopBar.ModuleInsertPosition.First);
		}
		RefreshExtraDropCurrency();
	}

	public void RefreshExtraDropCurrency()
	{
		if (m_moduleExtraRewardTop != null && m_curLevelId > 0)
		{
			GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
			store.GetLevelModel(m_curLevelId);
			if (store.GetExtraDropNumMax() <= 0)
			{
				m_moduleExtraRewardTop.SetActive(isActive: false);
				return;
			}
			m_moduleExtraRewardTop.SetActive(isActive: true);
			m_moduleExtraRewardTop.RefreshLevelTimes();
		}
	}

	private void SetCurChapterLevels(int chapterTabIndex)
	{
		List<GameActReDungeonChapterData> chapterDataList = StoreManager.GetStore<GameActReDungeonStore>().GetChapterDataList();
		m_levelIdList.Clear();
		if (chapterTabIndex < 0 || chapterTabIndex >= chapterDataList.Count)
		{
			return;
		}
		GameActReDungeonChapterData gameActReDungeonChapterData = chapterDataList.get_Item(chapterTabIndex);
		if (gameActReDungeonChapterData.id <= 0 || gameActReDungeonChapterData.levelIds == null)
		{
			return;
		}
		foreach (int levelId in gameActReDungeonChapterData.levelIds)
		{
			m_levelIdList.Add(levelId);
		}
	}

	private void RefreshLevelList()
	{
		m_levelComDic.Clear();
		m_listLevel.totalCount = m_levelIdList.Count;
		m_listLevel.ReloadData(m_curLevelIndex);
	}

	private void OnUpdateLevelDataList(EGameActReDungeonStoreEvent id, VarList args)
	{
		foreach (KeyValuePair<int, CellGameActReDungeonLevel> item in m_levelComDic)
		{
			item.Value.OnUpdateLevelModel();
		}
		RefreshLevelDropNum();
	}

	private void OnRefreshLevelToggle()
	{
		foreach (LTableViewCell usingCell in m_listLevel.usingCells)
		{
			if (m_levelComDic.ContainsKey(usingCell.id))
			{
				m_levelComDic.get_Item(usingCell.id).OnChangeToggle(m_curLevelIndex, isInit: false);
			}
		}
	}

	private void RefreshCurLevel()
	{
		m_moduleDetail.OnRefreshData(m_curLevelId);
		RefreshLevelDropNum();
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_curLevelId);
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		int num = 1;
		if (data.fightLimitNum > 0)
		{
			num = data.fightLimitNum - store.GetLevelFightNum(m_curLevelId);
		}
		if (num > 0)
		{
			m_activeBtnFightMax.Value = false;
			m_activeBtnBattle.Value = true;
		}
		else
		{
			m_activeBtnFightMax.Value = true;
			m_activeBtnBattle.Value = false;
		}
		RefreshExtraDropCurrency();
	}

	private void RefreshLevelDropNum()
	{
		if (m_moduleExtraRewardTop != null)
		{
			m_moduleExtraRewardTop.RefreshLevelTimes();
		}
	}

	private void RefreshLevelModel()
	{
		RefreshLevelDropNum();
		if (m_levelComDic.ContainsKey(m_curLevelIndex))
		{
			m_levelComDic.get_Item(m_curLevelIndex).OnUpdateLevelModel();
		}
	}

	private void RefreshActTimeText()
	{
		string arg = TimeUtility.LeftCountdownShow(m_endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		m_textActTime.Value = TDWordsTable.Get("tips_gameevents_subitem_result_time", arg);
	}

	private void RepeatUpdateActTime(float _)
	{
		RefreshActTimeText();
		double nowServer = TimeUtility.NowServer;
		if (m_endTime <= nowServer)
		{
			StopCountdown();
			UIManager.Close(name);
		}
	}

	private void StopCountdown()
	{
		if (m_countdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}

	private void OnTableViewAddCellLevel(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellGameActReDungeonLevel cellGameActReDungeonLevel = m_levelCom.Spawn(go, id);
		if (id >= 0 && id < m_levelIdList.Count)
		{
			cellGameActReDungeonLevel.OnRefresh(id, m_levelIdList.get_Item(id), m_curLevelIndex, OnSelectedLevelTabGroup, isInitAnim);
			m_levelComDic.set_Item(cell.id, cellGameActReDungeonLevel);
		}
	}

	private void OnListView_RefreshFinish()
	{
		if (isInitAnim)
		{
			return;
		}
		List<int> list = new List<int>(m_levelComDic.Keys);
		list.Sort();
		int num = 0;
		foreach (int item2 in list)
		{
			CellGameActReDungeonLevel item = m_levelComDic.get_Item(item2);
			float delayTime = (float)num * 0.066f;
			NewOrResetTimer($"appear_anim_{item2}", (float _) =>
			{
				item.OnPlayAppearAnim();
			}, delayTime);
			num++;
		}
		isInitAnim = true;
	}

	private void OnSelectedLevelTabGroup(int index)
	{
		if (m_curLevelIndex != index)
		{
			m_curLevelIndex = index;
			m_curLevelId = m_levelIdList.get_Item(m_curLevelIndex);
			RefreshCurLevel();
			OnRefreshLevelToggle();
		}
	}

	private void OnClickTask()
	{
		UIManager.Open<PageGameActRedungeonTask>();
	}

	private void OnClickBattle()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		if (store.IsUnLockLevel(m_curLevelId))
		{
			PageGameActRedungeonDetailParams pageGameActRedungeonDetailParams = ClassManager.Get<PageGameActRedungeonDetailParams>();
			pageGameActRedungeonDetailParams.levelId = m_curLevelId;
			UIManager.Open<PageGameActRedungeonDetail>(pageGameActRedungeonDetailParams);
		}
		else
		{
			store.OpenLevelUnlockMsg(m_curLevelId);
		}
	}

	private void OnClickFightMax()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		if (store.IsUnLockLevel(m_curLevelId))
		{
			TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_curLevelId);
			if (data.fightLimitNum > 0 && data.fightLimitNum - store.GetLevelFightNum(m_curLevelId) <= 0)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_repeat_event_fight_limit"));
			}
		}
	}

	public void OnTaskPointerEnter()
	{
		m_animBtnActivityTask.Play("anim_btn_ActivityTask_hover");
		GameAudioManager.PlaySound("Play_SFX_System_UI_RepeatEvent_Task_Hover");
	}

	public void OnTaskPointerExit()
	{
		m_animBtnActivityTask.Play("anim_btn_ActivityTask_leave");
	}

	public void OnPtShopPointerEnter()
	{
		m_animBtnPtshop.Play("anim_btn_ActivityTask_hover");
		GameAudioManager.PlaySound("Play_SFX_System_UI_RepeatEvent_Task_Hover");
	}

	public void OnPtShopPointerExit()
	{
		m_animBtnPtshop.Play("anim_btn_ActivityTask_leave");
	}
}
