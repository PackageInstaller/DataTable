using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_Redungeon : ModuleGameEvent_Base
{
	protected const string TXT_DESC = "txt_desc";

	protected const string GO_LOCK_BTN = "go_lock_btn";

	protected const string GO_SEARCH_BTN = "go_search_btn";

	protected const string REWARD_MOD = "rewardMod";

	protected const string TXT_DATE = "txt_date";

	protected const string IMG_BG_RB = "img_bg_RB";

	protected const string CONDITION_LIST = "condition_list";

	protected const string IMG_BG_RB_MOBILE = "img_bg_RB_Mobile";

	protected const string ACTIVE_MODULE_PT_SHOP = "active_modulePTShop";

	protected const string MODULE_PT_SHOP = "modulePTShop";

	protected const string ON_CLICK_HELP = "onClick_help";

	protected const string ON_CLICK_SEARCH = "onClick_search";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_goLockBtn;

	protected GameObjectBinderWrapBool m_goSearchBtn;

	protected UIBindingBinderWrap<ModuleGameActReward> m_rewardMod;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDate;

	protected GameObjectBinderWrapBool m_imgBgRb;

	protected LListBinderModuleWrap<CellLockCondition> m_conditionList;

	protected GameObjectBinderWrapBool m_imgBgRbMobile;

	protected GameObjectBinderWrapBool m_activeModulePtshop;

	protected UIBindingBinderWrap<ModulePTShopButton> m_modulePTShop;

	protected LButtonBinderWrap<UnityAction> m_onClickHelp;

	protected LButtonBinderWrap<UnityAction> m_onClickSearch;

	protected const string REDDOTNEW = "reddotnew";

	protected const string REWARD_LIST = "reward_list";

	protected RectTransform m_reddotnew;

	protected LTableView m_rewardList;

	private int m_actId;

	private TDGameEvents m_eventCfg;

	private int eventRewardId;

	private GameEventData m_gameEventData;

	private TableComponent<CellBasicItem> m_cellBasicItems;

	private List<RewardData> m_rewardData = new List<RewardData>();

	private List<List<int>> mLockCdtCfgList = new List<List<int>>();

	private List<List<int>> mShowCdtList = new List<List<int>>();

	private TimerComponent m_timer;

	private string RefreshTimerTag = "RefreshTimer";

	private ulong mActEndTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotnew = bind.GetComponent<RectTransform>("reddotnew");
		m_rewardList = bind.GetComponent<LTableView>("reward_list");
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_goLockBtn = new GameObjectBinderWrapBool("go_lock_btn", bind);
		m_goSearchBtn = new GameObjectBinderWrapBool("go_search_btn", bind);
		m_rewardMod = new UIBindingBinderWrap<ModuleGameActReward>("rewardMod", bind, this);
		m_txtDate = new LTextMeshProUGUIBinderWrap<string>("txt_date", bind);
		m_imgBgRb = new GameObjectBinderWrapBool("img_bg_RB", bind);
		m_conditionList = new LListBinderModuleWrap<CellLockCondition>("condition_list", bind, this);
		m_imgBgRbMobile = new GameObjectBinderWrapBool("img_bg_RB_Mobile", bind);
		m_activeModulePtshop = new GameObjectBinderWrapBool("active_modulePTShop", bind);
		m_modulePTShop = new UIBindingBinderWrap<ModulePTShopButton>("modulePTShop", bind, this);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("onClick_help", bind);
		m_onClickSearch = new LButtonBinderWrap<UnityAction>("onClick_search", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardMod.Dispose();
		m_conditionList.Dispose();
		m_modulePTShop.Dispose();
	}

	public override void Created()
	{
		base.Created();
		RegistEvent();
	}

	public override void OnClose()
	{
		UnregistEvent();
		base.OnClose();
	}

	private void RegistEvent()
	{
		m_cellBasicItems = AddComponent<TableComponent<CellBasicItem>>();
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		m_conditionList.SetOnAddAction(OnList_AddCondition);
		m_onClickHelp.Add = OnClickHelp;
		m_onClickSearch.Add = OnClickSearch;
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().RegisterEvent(EGameActReDungeonStoreEvent.refreshTask, OnRefreshTask);
		m_timer = AddComponent<TimerComponent>();
	}

	private void UnregistEvent()
	{
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(rewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		m_onClickHelp.Remove = OnClickHelp;
		m_onClickSearch.Remove = OnClickSearch;
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().UnregisterEvent(EGameActReDungeonStoreEvent.refreshTask, OnRefreshTask);
		m_timer.RemoveTimer(RefreshTimerTag);
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		m_eventCfg = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		StoreManager.GetStore<GameEventStore>().TryGetGameEventData(m_actId, out m_gameEventData);
		if (m_gameEventData == null)
		{
			return;
		}
		m_rewardData = DataUtil.ParseRewardConfig(m_eventCfg.rewardShow);
		mLockCdtCfgList = AzurWorld.ConditionMgr.ParseConditionStrGroup(m_eventCfg.condition);
		m_txtDesc.Value = m_eventCfg.desc.value;
		RefreshRewardList();
		if (m_gameEventData.IsUnlock())
		{
			m_goLockBtn.Value = false;
			m_rectPreUnLock?.gameObject.SetActive(value: false);
			m_goSearchBtn.Value = true;
		}
		else
		{
			if (IsShowPreUnlock(actId))
			{
				m_preUnlock.OnRefreshData(actId);
				m_goLockBtn.Value = false;
				m_rectPreUnLock?.gameObject.SetActive(value: true);
			}
			else
			{
				m_goLockBtn.Value = true;
				m_rectPreUnLock?.gameObject.SetActive(value: false);
				RefreshLockConditionList();
			}
			m_goSearchBtn.Value = false;
		}
		m_rewardMod.Value.InitRewardData(m_actId);
		AzurWorld.CommonTimeManager.TryGetEndTime(m_eventCfg.timelimit, out var endTime);
		mActEndTime = endTime;
		string timeStr = TimeUtility.LeftCountdownShow(mActEndTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		RefreshTimeText(timeStr);
		m_timer.AddTimer(RefreshTimerTag, RefreshTimerCB, 1f);
		RefreshRedDot();
	}

	private void RefreshRewardList()
	{
		m_rewardList.totalCount = m_rewardData.Count;
		m_rewardList.ReloadData();
	}

	private void RefreshLockConditionList()
	{
		if (m_gameEventData == null)
		{
			return;
		}
		mShowCdtList.Clear();
		for (int i = 0; i < mLockCdtCfgList.Count; i++)
		{
			List<int> list = mLockCdtCfgList.get_Item(i);
			if (!AzurWorld.ConditionMgr.CheckCond(list))
			{
				mShowCdtList.Add(list);
			}
		}
		m_conditionList.Count = mShowCdtList.Count;
	}

	private void OnRewardListAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellBasicItem cellBasicItem = m_cellBasicItems.Spawn(cell.gameObject, id);
		if (m_rewardData != null && id >= 0 && id < m_rewardData.Count)
		{
			RewardData rewardData = m_rewardData.get_Item(id);
			cellBasicItem.SetDataContent(new CellBasicItemParams
			{
				itemType = rewardData.itemType,
				itemId = rewardData.itemId,
				itemNum = rewardData.itemNum
			}, id);
			cellBasicItem.SetNumInfo(string.Empty);
		}
	}

	private void OnList_AddCondition(GameObject go, int index, bool isAnim, CellLockCondition cell)
	{
		if (index >= mShowCdtList.Count)
		{
			return;
		}
		mShowCdtList.get_Item(index);
		if (m_eventCfg.lockJump.Count > index)
		{
			int lockJumpId = m_eventCfg.lockJump.get_Item(index);
			string lockDesc = "";
			if (m_eventCfg.lockText.Count > index)
			{
				lockDesc = m_eventCfg.lockText.get_Item(index).value;
			}
			cell.UpdateView(lockJumpId, lockDesc);
		}
	}

	private void RefreshTimerCB(float deltaTime)
	{
		string timeStr = TimeUtility.LeftCountdownShow(mActEndTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		RefreshTimeText(timeStr);
	}

	private void RefreshTimeText(string timeStr)
	{
		m_txtDate.Value = timeStr;
	}

	private void OnClickHelp()
	{
		PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
		pageCommonIntroductionNewParams.groupId = m_eventCfg.help;
		UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
	}

	private void OnClickSearch()
	{
		UIManager.Open("PageGameActRedungeonLevel");
	}

	private void OnRefreshTask(EGameActReDungeonStoreEvent id, VarList args)
	{
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		bool active = false;
		if (m_gameEventData != null)
		{
			active = m_gameEventData.GetRedState();
		}
		m_reddotnew.gameObject.SetActive(active);
		bool isNew = StoreManager.GetStore<GameActReDungeonStore>().IsHaveTaskReward(null);
		m_rewardMod.Value.RefreshRedDot(isNew);
	}

	public override bool SetPtShopButton(int actId, int ptShopId, int currencyId)
	{
		m_activeModulePtshop.Value = true;
		m_modulePTShop.Value.OnRefreshData(actId);
		return true;
	}
}
