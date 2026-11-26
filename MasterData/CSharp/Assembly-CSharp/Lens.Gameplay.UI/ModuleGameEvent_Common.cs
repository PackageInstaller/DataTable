using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_Common : ModuleGameEvent_Base
{
	protected const string TXT_DESC = "txt_desc";

	protected const string GO_LOCK_BTN = "go_lock_btn";

	protected const string GO_GOTO_BTN = "go_goto_btn";

	protected const string MODULE_COMMONLEFTTIME = "module_commonLeftTime";

	protected const string ACTIVE_MODULE_PT_SHOP = "active_modulePTShop";

	protected const string MODULE_PT_SHOP = "modulePTShop";

	protected const string ON_CLICK_HELP = "onClick_help";

	protected const string ON_CLICK_GOTO = "onClick_goto";

	protected const string ON_CLICK_LOCK = "onClick_lock";

	protected const string GO_REWARD_ROOT = "go_reward_root";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_goLockBtn;

	protected GameObjectBinderWrapBool m_goGotoBtn;

	protected UIBindingBinderWrap<ModuleCommonLeftTime> m_moduleCommonLeftTime;

	protected GameObjectBinderWrapBool m_activeModulePtshop;

	protected UIBindingBinderWrap<ModulePTShopButton> m_modulePTShop;

	protected LButtonBinderWrap<UnityAction> m_onClickHelp;

	protected LButtonBinderWrap<UnityAction> m_onClickGoto;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected GameObjectBinderWrapBool m_goRewardRoot;

	protected const string REDDOTNEW = "reddotnew";

	protected const string CONDITION_LIST = "condition_list";

	protected const string REWARD_LIST = "reward_list";

	protected const string LOCK_REBUILD = "lock_rebuild";

	protected const string RECT_COMMON_SKIN = "rect_common_skin";

	protected const string TRANS_BOARD = "trans_board";

	protected const string BTN_TOP = "btn_top";

	protected const string BTN_TASK = "btn_task";

	protected RectTransform m_reddotnew;

	protected LList m_conditionList;

	protected LTableView m_rewardList;

	protected RectTransform m_lock_rebuild;

	protected RectTransform m_rectCommonSkin;

	protected RectTransform m_transBoard;

	protected LButton m_btnTop;

	protected LButton m_btnTask;

	private int m_actId;

	private int eventRewardId;

	private GameEventData m_gameEventData;

	private ModuleGameEventCommonSkin m_commonSkin;

	private TableComponent<CellLockCondition> m_cellCondition;

	private TableComponent<CellBasicItem> m_cellBasicItems;

	private List<RewardData> m_rewardData = new List<RewardData>();

	private List<List<int>> mLockCdtCfgList = new List<List<int>>();

	private List<List<int>> mShowCdtList = new List<List<int>>();

	private TimerComponent m_timer;

	private string RefreshTimerTag = "RefreshTimer";

	private float mActEndTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotnew = bind.GetComponent<RectTransform>("reddotnew");
		m_conditionList = bind.GetComponent<LList>("condition_list");
		m_rewardList = bind.GetComponent<LTableView>("reward_list");
		m_lock_rebuild = bind.GetComponent<RectTransform>("lock_rebuild");
		m_rectCommonSkin = bind.GetComponent<RectTransform>("rect_common_skin");
		m_transBoard = bind.GetComponent<RectTransform>("trans_board");
		m_btnTop = bind.GetComponent<LButton>("btn_top");
		m_btnTask = bind.GetComponent<LButton>("btn_task");
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_goLockBtn = new GameObjectBinderWrapBool("go_lock_btn", bind);
		m_goGotoBtn = new GameObjectBinderWrapBool("go_goto_btn", bind);
		m_moduleCommonLeftTime = new UIBindingBinderWrap<ModuleCommonLeftTime>("module_commonLeftTime", bind, this);
		m_activeModulePtshop = new GameObjectBinderWrapBool("active_modulePTShop", bind);
		m_modulePTShop = new UIBindingBinderWrap<ModulePTShopButton>("modulePTShop", bind, this);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("onClick_help", bind);
		m_onClickGoto = new LButtonBinderWrap<UnityAction>("onClick_goto", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("onClick_lock", bind);
		m_goRewardRoot = new GameObjectBinderWrapBool("go_reward_root", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_modulePTShop.Dispose();
	}

	public override void Created()
	{
		base.Created();
		if (m_rectCommonSkin != null)
		{
			m_commonSkin = AddModule<ModuleGameEventCommonSkin, GameObject>(this, m_rectCommonSkin.gameObject);
		}
		RegistEvent();
		m_activeModulePtshop.Value = false;
		InitNeedHideGroupsOnShare();
	}

	public override void OnClose()
	{
		UnregistEvent();
		base.OnClose();
	}

	private void RegistEvent()
	{
		m_cellCondition = AddComponent<TableComponent<CellLockCondition>>();
		LList conditionList = m_conditionList;
		conditionList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(conditionList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCondition));
		m_cellBasicItems = AddComponent<TableComponent<CellBasicItem>>();
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		m_onClickHelp.Add = OnClickHelp;
		m_onClickGoto.Add = OnClickGoto;
		m_onClickLock.Add = OnClickLock;
		if (m_btnTop != null)
		{
			m_btnTop.onClick.AddListener(OnClickTopButton);
		}
		if (m_btnTask != null)
		{
			m_btnTask.onClick.AddListener(OnClickTaskButton);
		}
		m_timer = AddComponent<TimerComponent>();
	}

	private void UnregistEvent()
	{
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(rewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		LList conditionList = m_conditionList;
		conditionList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(conditionList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCondition));
		m_onClickHelp.Remove = OnClickHelp;
		m_onClickGoto.Remove = OnClickGoto;
		m_onClickLock.Remove = OnClickLock;
		if (m_btnTop != null)
		{
			m_btnTop.onClick.RemoveListener(OnClickTopButton);
		}
		if (m_btnTask != null)
		{
			m_btnTask.onClick.RemoveListener(OnClickTaskButton);
		}
		m_timer.RemoveTimer(RefreshTimerTag);
	}

	public override void InitNeedHideGroupsOnShare()
	{
		mNeedHideGroupsOnShare.Clear();
		mNeedHideGroupsOnShare.Add(m_transBoard.gameObject);
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		StoreManager.GetStore<GameEventStore>().TryGetGameEventData(m_actId, out m_gameEventData);
		if (m_gameEventData == null)
		{
			return;
		}
		m_rewardData = DataUtil.ParseRewardConfig(data.rewardShow);
		mLockCdtCfgList = AzurWorld.ConditionMgr.ParseConditionStrGroup(data.condition);
		m_txtDesc.Value = data.desc.value;
		RefreshRewardList();
		if (m_gameEventData.IsUnlock())
		{
			m_goGotoBtn.Value = true;
			m_goLockBtn.Value = false;
			m_rectPreUnLock?.gameObject.SetActive(value: false);
		}
		else
		{
			m_goGotoBtn.Value = false;
			if (IsShowPreUnlock(actId))
			{
				m_goLockBtn.Value = false;
				m_rectPreUnLock?.gameObject.SetActive(value: true);
				m_preUnlock.OnRefreshData(actId);
			}
			else
			{
				m_goLockBtn.Value = true;
				m_rectPreUnLock?.gameObject.SetActive(value: false);
				RefreshLockConditionList();
			}
		}
		AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime);
		mActEndTime = endTime;
		m_moduleCommonLeftTime.Value.SetLeftTime(mActEndTime);
		RefreshRedDot();
		m_commonSkin?.OnUpdateSkin(m_actId);
		if (m_btnTop != null)
		{
			if (data.paramJump > 0)
			{
				m_btnTop.SetActive(_active: true);
			}
			else
			{
				m_btnTop.SetActive(_active: false);
			}
		}
		if (m_btnTask != null)
		{
			if (data.taskJump > 0)
			{
				m_btnTask.SetActive(_active: true);
			}
			else
			{
				m_btnTask.SetActive(_active: false);
			}
		}
	}

	private void RefreshRewardList()
	{
		int num = ((m_rewardData != null) ? m_rewardData.Count : 0);
		m_goRewardRoot.Value = num > 0;
		if (num > 0)
		{
			m_rewardList.totalCount = num;
			m_rewardList.ReloadData();
		}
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
		m_conditionList.totalCount = mShowCdtList.Count;
		m_conditionList.ReloadData();
		if ((bool)m_lock_rebuild)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_lock_rebuild);
		}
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
		}
	}

	private void OnList_AddCondition(GameObject go, int index, bool isAnim)
	{
		CellLockCondition cellLockCondition = m_cellCondition.Spawn(go, index);
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		mShowCdtList.get_Item(index);
		if (data.lockJump.Count > index)
		{
			int lockJumpId = data.lockJump.get_Item(index);
			string lockDesc = "";
			if (data.lockText.Count > index)
			{
				lockDesc = data.lockText.get_Item(index).value;
			}
			cellLockCondition.UpdateView(lockJumpId, lockDesc);
		}
	}

	private void OnClickHelp()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
		pageCommonIntroductionNewParams.groupId = data.help;
		UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
	}

	private void OnClickGoto()
	{
	}

	private void OnClickLock()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (!(data == null))
		{
			int commonJump = data.commonJump;
			if (commonJump > 0)
			{
				AzurWorld.JumpMgr.JumpToCs(commonJump);
			}
		}
	}

	private void RefreshRedDot()
	{
		bool active = false;
		if (m_gameEventData != null)
		{
			active = m_gameEventData.GetRedState();
		}
		m_reddotnew.gameObject.SetActive(active);
	}

	public override bool SetPtShopButton(int actId, int ptShopId, int currencyId)
	{
		if (TDShopGroupTable.GetShopIdsByGroupId(ptShopId).Count > 0)
		{
			m_activeModulePtshop.Value = true;
			m_modulePTShop.Value.OnRefreshData(actId);
		}
		else
		{
			MJLog.LogError("-----------SetPtShopButton ERROR = {0}, {1}", actId, ptShopId);
		}
		return true;
	}

	private void OnClickTopButton()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (data.paramJump > 0)
		{
			AzurWorld.JumpMgr.JumpToCs(data.paramJump);
		}
	}

	private void OnClickTaskButton()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (data.taskJump > 0)
		{
			AzurWorld.JumpMgr.JumpToCs(data.taskJump);
		}
	}
}
