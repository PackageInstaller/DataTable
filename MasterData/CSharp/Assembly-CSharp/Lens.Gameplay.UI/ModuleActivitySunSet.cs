using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleActivitySunSet : ModuleGameEvent_Base
{
	protected const string BTN_HELP = "btn_help";

	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_PROCESS_INFO = "txt_processInfo";

	protected const string BTN_GO_CLICK = "btn_go_click";

	protected const string GO_GOTOTXT = "go_gototxt";

	protected const string GO_GET_REWARDTXT = "go_getRewardtxt";

	protected const string GO_LOCKED = "go_locked";

	protected const string BTN_UNLOCK = "btn_unlock";

	protected const string GO_HAS_GOT = "go_hasGot";

	protected const string GO_BTN_GO = "go_btnGo";

	protected const string TXT_UNLOCK_CDT = "txt_unlockCdt";

	protected const string GO_PROCESS_INFO = "go_processInfo";

	protected const string ON_P_ENTER_BTN_GO = "onPEnter_btnGo";

	protected LButtonBinderWrap<UnityAction> m_btnHelp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProcessInfo;

	protected LButtonBinderWrap<UnityAction> m_btnGoClick;

	protected GameObjectBinderWrapBool m_goGototxt;

	protected GameObjectBinderWrapBool m_goGetRewardtxt;

	protected GameObjectBinderWrapBool m_goLocked;

	protected LButtonBinderWrap<UnityAction> m_btnUnlock;

	protected GameObjectBinderWrapBool m_goHasGot;

	protected GameObjectBinderWrapBool m_goBtnGo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnlockCdt;

	protected GameObjectBinderWrapBool m_goProcessInfo;

	protected LButtonBinderWrap<UnityAction> m_onPenterBtnGo;

	protected const string REWARD_LIST = "rewardList";

	protected LTableView m_rewardList;

	private int m_actId;

	private TDGameEvents m_eventCfg;

	private int m_systemId;

	private TimerComponent m_timer;

	private int eventRewardId = 7000201;

	private List<RewardData> m_rewardData = new List<RewardData>();

	private TableComponent<CellBasicItem> m_cellBasicItems;

	private string m_processInfoKey = "";

	private int m_processPassedNum;

	private int m_processMaxNum = 1;

	private string m_processInfoStr = "";

	private bool m_isUnlocked;

	private bool m_isCompleted;

	private bool m_hasGotReward;

	private string m_processInfoStrKey = "act_sunset_process_info";

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardList = bind.GetComponent<LTableView>("rewardList");
		m_btnHelp = new LButtonBinderWrap<UnityAction>("btn_help", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtProcessInfo = new LTextMeshProUGUIBinderWrap<string>("txt_processInfo", bind);
		m_btnGoClick = new LButtonBinderWrap<UnityAction>("btn_go_click", bind);
		m_goGototxt = new GameObjectBinderWrapBool("go_gototxt", bind);
		m_goGetRewardtxt = new GameObjectBinderWrapBool("go_getRewardtxt", bind);
		m_goLocked = new GameObjectBinderWrapBool("go_locked", bind);
		m_btnUnlock = new LButtonBinderWrap<UnityAction>("btn_unlock", bind);
		m_goHasGot = new GameObjectBinderWrapBool("go_hasGot", bind);
		m_goBtnGo = new GameObjectBinderWrapBool("go_btnGo", bind);
		m_txtUnlockCdt = new LTextMeshProUGUIBinderWrap<string>("txt_unlockCdt", bind);
		m_goProcessInfo = new GameObjectBinderWrapBool("go_processInfo", bind);
		m_onPenterBtnGo = new LButtonBinderWrap<UnityAction>("onPEnter_btnGo", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_cellBasicItems = AddComponent<TableComponent<CellBasicItem>>();
		m_btnHelp.Add = _OnClickHelp;
		m_btnUnlock.Add = _OnClickUnlockGoto;
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardList.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardListAdd));
		m_btnGoClick.Add = _OnClickBtnGo;
		m_onPenterBtnGo.Add = OnPEnterBtnGo;
	}

	public override void OnClose()
	{
		m_timer?.RemoveTimer("LimitTimeTimer");
		m_btnHelp.Remove = _OnClickHelp;
		m_btnUnlock.Remove = _OnClickUnlockGoto;
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(rewardList.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardListAdd));
		m_btnGoClick.Remove = _OnClickBtnGo;
		m_onPenterBtnGo.Remove = OnPEnterBtnGo;
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		_InitModule();
		GameAudioManager.PlaySound("Play_SFX_System_UI_Event_NewPlayer_Open");
	}

	private void _InitModule()
	{
		m_eventCfg = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (!(m_eventCfg == null))
		{
			m_systemId = m_eventCfg.systemId;
			m_isUnlocked = true;
			m_isCompleted = false;
			m_hasGotReward = false;
			CheckUnlocked();
			InitRewardInfo();
			m_txtDesc.Value = m_eventCfg.desc.value;
			m_goLocked.Value = !m_isUnlocked;
			if (m_eventCfg.lockText.Count > 0)
			{
				m_txtUnlockCdt.Value = m_eventCfg.lockText.get_Item(0).value;
			}
			if (!m_isUnlocked)
			{
				m_goBtnGo.Value = false;
				m_goHasGot.Value = false;
				m_goProcessInfo.Value = false;
			}
			else
			{
				InitProcessInfo();
			}
		}
	}

	private void CheckUnlocked()
	{
		m_isUnlocked = WorldAdapter.CheckConditionIsComplete(m_eventCfg.condition, isGroup: true);
	}

	private void InitRewardInfo()
	{
		m_rewardData = DataUtil.ParseRewardConfig(m_eventCfg.rewardShow);
		m_rewardList.totalCount = m_rewardData.Count;
		m_rewardList.ReloadData();
	}

	private void InitProcessInfo()
	{
		if (m_rewardData.Count > 0)
		{
			switch (StoreManager.GetStore<GameEventStore>().GetGameEventRewardState(m_actId, eventRewardId))
			{
			case ActivityRewardState.ArsFinish:
				m_isCompleted = true;
				m_hasGotReward = false;
				break;
			case ActivityRewardState.ArsRewarded:
				m_isCompleted = true;
				m_hasGotReward = true;
				break;
			}
		}
		if (!m_hasGotReward)
		{
			m_goBtnGo.Value = true;
			m_goHasGot.Value = false;
			m_goGototxt.Value = !m_isCompleted;
			m_goGetRewardtxt.Value = m_isCompleted;
		}
		else
		{
			m_goBtnGo.Value = false;
			m_goHasGot.Value = true;
		}
		m_goProcessInfo.Value = true;
		StoreManager.GetStore<AbbysStore>().GetModeLevelList(AbyssModeType.AbyssModeNewer);
		m_processMaxNum = 1;
		bool isModeLastLevelFullStar = StoreManager.GetStore<AbbysStore>().GetIsModeLastLevelFullStar(AbyssModeType.AbyssModeNewer);
		m_processPassedNum = (isModeLastLevelFullStar ? 1 : 0);
		m_processInfoStr = TDWordsTable.GetValue(m_processInfoStrKey);
		m_processInfoStr = m_processInfoStr + " (" + m_processPassedNum + "/" + m_processMaxNum + ")";
		m_txtProcessInfo.Value = m_processInfoStr;
	}

	private void _OnClickHelp()
	{
		PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
		pageCommonIntroductionNewParams.groupId = m_eventCfg.help;
		UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
	}

	private void _OnClickUnlockGoto()
	{
		List<int> lockJump = m_eventCfg.lockJump;
		if (lockJump.Count != 0)
		{
			int jumpId = lockJump.get_Item(0);
			AzurWorld.JumpMgr.JumpToCs(jumpId);
		}
	}

	private void _OnRewardListAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellBasicItem cellBasicItem = m_cellBasicItems.Spawn(cell.gameObject, id);
		if (m_rewardData != null && id >= 0 && id < m_rewardData.Count)
		{
			ActivityRewardState gameEventRewardState = StoreManager.GetStore<GameEventStore>().GetGameEventRewardState(m_actId, eventRewardId);
			cellBasicItem.SetDataContent(new CellBasicItemParams
			{
				index = id,
				itemType = m_rewardData.get_Item(id).itemType,
				itemId = m_rewardData.get_Item(id).itemId,
				itemNum = m_rewardData.get_Item(id).itemNum,
				noReddot = true,
				qualityLineActive = true,
				hasGet = (gameEventRewardState == ActivityRewardState.ArsRewarded)
			}, id);
		}
	}

	private void _OnClickBtnGo()
	{
		if (m_isUnlocked)
		{
			if (!m_isCompleted)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Event_GoTo_Click");
				_GotoAbyss();
			}
			else
			{
				_GetReward();
			}
		}
	}

	private void OnPEnterBtnGo()
	{
		if (m_isUnlocked && !m_isCompleted)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Event_GoTo_Glance");
		}
	}

	private void _GotoAbyss()
	{
		int commonJump = m_eventCfg.commonJump;
		AzurWorld.JumpMgr.JumpToCs(commonJump);
	}

	private void _GetReward()
	{
		if (StoreManager.GetStore<GameEventStore>().GetGameEventRewardState(m_actId, eventRewardId) == ActivityRewardState.ArsFinish)
		{
			StoreManager.GetStore<GameEventStore>().ActivityRewardGet(new uint[1] { (uint)eventRewardId }, (uint)m_actId);
		}
	}

	private void _ShowRewardTip()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaOptions.Set("itemList", luaTable);
		for (int i = 0; i < m_rewardData.Count; i++)
		{
			RewardData rewardData = m_rewardData.get_Item(i);
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			luaTable2.Set("itemId", rewardData.itemId);
			luaTable2.Set("itemType", rewardData.itemType);
			luaTable2.Set("txt_count", rewardData.itemNum.ToString());
			luaTable.Set(i + 1, luaTable2);
		}
		UIManager.Open("pageReward", luaOptions);
	}
}
