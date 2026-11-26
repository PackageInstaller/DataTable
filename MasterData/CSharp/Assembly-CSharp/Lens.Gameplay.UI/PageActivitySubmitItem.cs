using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageActivitySubmitItem")]
public class PageActivitySubmitItem : Page
{
	private const string TXT_TIME = "txt_time";

	private const string TXT_DESC = "txt_desc";

	private const string TXT_LOCKDESC = "txt_lockdesc";

	private const string BTN_SUB = "BTN_SUB";

	private const string BTN_SUBED = "BTN_SUBED";

	private const string LIST_REWARDS = "list_rewards";

	private const string LIST_NEEDITEMS = "list_needitems";

	private const string LIST_TABLIST = "list_tabs";

	private const string LIST_LOCKCONDITION = "list_lockcondition";

	private const string TAB_CURTABID = "tab_curtab_id";

	private const string TAB_ONTABSELECT = "tab_onselect";

	private const string GO_SUBBTN = "go_subBtn";

	private const string GO_SUBEDBTN = "go_subedBtn";

	private const string ANIM_ROOT = "animroot";

	private const string GO_LOCKBTN = "go_lockBtn";

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtLockDesc;

	private LButtonBinderWrap<UnityAction> m_btnSub;

	private LButtonBinderWrap<UnityAction> m_btnSubEd;

	private LListBinderModuleWrap<CellSubmitActivityReward> m_listRewards;

	private LList m_listSubItemCpt;

	private LListBinderModuleWrap<CellSubActTasks> m_listTaskTabs;

	private LTabGroupBinderWrapInt m_tabId;

	private LTabGroupBinderWrap<UnityAction<int>> m_onTabSelect;

	private GameObjectBinderWrapBool m_goSubBtn;

	private GameObjectBinderWrapBool m_goSubEdBtn;

	private GameObjectBinderWrapBool m_goLockBtn;

	private Animation m_animRoot;

	protected const string BG_N = "bgN";

	protected RectTransform m_bgN;

	private List<RewardData> _rewardDatas;

	private const string CHANGE_ANIMATION = "anim_act_submititem_change";

	private const string CHANGE_AUDIO = "Play_SFX_System_UI_Activity_BigPlan_ChangePage";

	private const string OPEN_AUDIO = "Play_SFX_System_UI_Activity_BigPlan_Open";

	private const string REWARD_PAGE = "pageReward";

	private const string TAB_CHANGE_TIMER = "PageActivitySubmitItem.TabChange";

	private const string SUBMIT_CHANGE_TIMER = "PageActivitySubmitItem.SubmitChange";

	private const string COUNTDOWN_REFRESH_TIMER = "PageActivitySubmitItem.CountdownRefresh";

	private const float CHANGE_REFRESH_DELAY = 0.233f;

	private int _actId = 30001;

	private int _curTabId;

	private LuaTable _gameEventLuaStore;

	private GameEventStore _gameEventStore;

	private Dictionary<int, SubmitItemDatas> m_taskDataDic;

	private List<SubmitItemDatas> m_taskDataList;

	private GameEventData _gameEventData;

	private GameEventData_Commit _submitData;

	private Dictionary<int, List<RewardData>> m_rewardDic;

	private Dictionary<int, List<RewardData>> m_subItemDatasDic;

	private TableComponent<CellActivitySubmitItem> m_SubmitItemTable;

	private TimerComponent m_timer;

	private bool m_suppressTabChangeAnimation;

	private bool m_waitingRewardPageClose;

	private bool m_isReqSubmit;

	private string m_lastTimeText;

	private string m_lastLockText;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtLockDesc = new LTextMeshProUGUIBinderWrap<string>("txt_lockdesc", bind);
		m_btnSub = new LButtonBinderWrap<UnityAction>("BTN_SUB", bind);
		m_btnSubEd = new LButtonBinderWrap<UnityAction>("BTN_SUBED", bind);
		m_tabId = new LTabGroupBinderWrapInt("tab_curtab_id", bind);
		m_onTabSelect = new LTabGroupBinderWrap<UnityAction<int>>("tab_onselect", bind);
		m_goSubBtn = new GameObjectBinderWrapBool("go_subBtn", bind);
		m_goSubEdBtn = new GameObjectBinderWrapBool("go_subedBtn", bind);
		m_animRoot = bind.GetComponent<Animation>("animroot");
		m_goLockBtn = new GameObjectBinderWrapBool("go_lockBtn", bind);
		m_listRewards = new LListBinderModuleWrap<CellSubmitActivityReward>("list_rewards", bind, this);
		m_listSubItemCpt = bind.Get<LList>("list_needitems");
		m_listTaskTabs = new LListBinderModuleWrap<CellSubActTasks>("list_tabs", bind, this);
		m_bgN = bind.GetComponent<RectTransform>("bgN");
		m_listRewards.SetOnAddAction(List_OnRewardRefresh);
		m_listTaskTabs.SetOnAddAction(List_OnTasksRefresh);
		m_btnSub.Add = OnSubClick;
		m_btnSubEd.Add = OnSubedClick;
		m_onTabSelect.Add = OnTaskTabSelect;
		m_listSubItemCpt.onAddHandler = List_OnSubmitItemsRefresh;
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewards.Dispose();
		m_listTaskTabs.Dispose();
	}

	public override void Created()
	{
		_curTabId = -1;
		m_rewardDic = new Dictionary<int, List<RewardData>>();
		m_subItemDatasDic = new Dictionary<int, List<RewardData>>();
		_gameEventLuaStore = LuaShitManager.L_GameEventStore;
		_gameEventStore = StoreManager.GetStore<GameEventStore>();
		EventAdapter<EGameEventEvent>.GetInstance().RegisterEvent(EGameEventEvent.gameEventSync, OnDataChange);
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIPageClosed);
		m_SubmitItemTable = AddComponent<TableComponent<CellActivitySubmitItem>>();
		m_timer = AddComponent<TimerComponent>();
		string resourcePath = "UI/Texture/GameActBg/tex_game_events_subitem_bg_01_1.png";
		if (AppConfigManager.IsPcPlatformForUI && ResolutionUtility.CheckSuperWidthScreen())
		{
			Vector2 screenOffset = TDArtScreenOffsetTable.GetScreenOffset(resourcePath, name, 1);
			if ((float)Screen.width / ((float)Screen.height * 1f) < 3f)
			{
				screenOffset.x = 0f;
				screenOffset.y = -150f;
			}
			m_bgN.anchoredPosition = screenOffset;
		}
		else if (ResolutionUtility.CheckFoldScreen())
		{
			m_bgN.anchoredPosition = TDArtScreenOffsetTable.GetScreenOffset(resourcePath, name, 0);
		}
		else
		{
			m_bgN.anchoredPosition = Vector2.zero;
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageActivitySubmitItemData pageActivitySubmitItemData)
		{
			_actId = pageActivitySubmitItemData.ActId;
		}
		InitCfgData();
		InitPage();
		m_timer?.RemoveTimer("PageActivitySubmitItem.CountdownRefresh");
		m_timer?.AddTimer("PageActivitySubmitItem.CountdownRefresh", (float _) =>
		{
			OnCountdownRefresh();
		}, 1f);
		GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_BigPlan_Open");
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.RemoveTimer("PageActivitySubmitItem.TabChange");
		m_timer?.RemoveTimer("PageActivitySubmitItem.SubmitChange");
		m_timer?.RemoveTimer("PageActivitySubmitItem.CountdownRefresh");
		EventAdapter<EGameEventEvent>.GetInstance().UnregisterEvent(EGameEventEvent.gameEventSync, OnDataChange);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIPageClosed);
		m_waitingRewardPageClose = false;
		m_lastTimeText = null;
		m_lastLockText = null;
		m_rewardDic?.Clear();
		m_subItemDatasDic?.Clear();
		m_taskDataDic?.Clear();
		m_taskDataList?.Clear();
	}

	private void InitPage()
	{
		m_timer?.RemoveTimer("PageActivitySubmitItem.TabChange");
		InitData();
		InitView();
	}

	private void InitCfgData()
	{
		TDGameEventsSubitemTable instance = TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance();
		if (instance == null || instance.count == 0)
		{
			MJLog.LogError("提交活动：配置数据不存在，请检查");
			return;
		}
		m_taskDataDic = new Dictionary<int, SubmitItemDatas>();
		m_taskDataList = new List<SubmitItemDatas>();
		foreach (KeyValuePair<int, TDGameEventsSubitem> item in instance)
		{
			int id = item.Value.id;
			SubmitItemDatas submitItemDatas = ClassManager.Get<SubmitItemDatas>();
			submitItemDatas.Id = id;
			submitItemDatas.State = SubmitActState.None;
			m_taskDataDic.set_Item(id, submitItemDatas);
			m_taskDataList.Add(submitItemDatas);
		}
	}

	private void InitData()
	{
		if (_gameEventStore.TryGetGameEventData(_actId, out _gameEventData))
		{
			_submitData = _gameEventData as GameEventData_Commit;
			if (_submitData == null)
			{
				MJLog.LogError("提交活动：服务器数据不存在，请检查");
			}
			else if (m_taskDataDic == null || m_taskDataDic.Count == 0)
			{
				MJLog.LogError("提交活动：配置数据不存在，请检查");
			}
			else
			{
				if (_submitData.Datas == null)
				{
					return;
				}
				double nowServer = TimeUtility.NowServer;
				for (int i = 0; i < _submitData.Datas.Count; i++)
				{
					int id = _submitData.Datas.get_Item(i).Id;
					int state = (int)_submitData.Datas.get_Item(i).State;
					if (!m_taskDataDic.TryGetValue(id, out var value))
					{
						MJLog.LogError("提交活动：客户端配置不存在的数据{0}", id);
					}
					else if (GetTaskUnlockTime(TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetData(id).unlockTime) > nowServer || state == 0)
					{
						value.State = SubmitActState.None;
						m_taskDataDic.set_Item(id, value);
					}
					else
					{
						value.State = (SubmitActState)state;
						m_taskDataDic.set_Item(id, value);
					}
				}
			}
		}
		else
		{
			MJLog.LogError("提交活动：服务器数据不存在，请检查");
		}
	}

	private void InitView()
	{
		RefreshTimeText(TimeUtility.NowServer);
		m_suppressTabChangeAnimation = true;
		try
		{
			m_listTaskTabs.Count = m_taskDataDic.Count;
			int sortData = GetSortData();
			m_tabId.Value = sortData;
			_curTabId = sortData;
			RefreshTaskTab(sortData);
		}
		finally
		{
			m_suppressTabChangeAnimation = false;
		}
	}

	private void OnDataChange(EGameEventEvent id, VarList args)
	{
		if (!m_isReqSubmit && !m_waitingRewardPageClose)
		{
			InitPage();
		}
	}

	private void OnTaskTabSelect(int tabId)
	{
		if (m_suppressTabChangeAnimation)
		{
			return;
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_BigPlan_ChangePage");
		_curTabId = tabId;
		PlayChangeAnimation();
		m_timer.RemoveTimer("PageActivitySubmitItem.TabChange");
		m_timer.AddTimerOnce("PageActivitySubmitItem.TabChange", (float _) =>
		{
			if (_curTabId == tabId)
			{
				RefreshTaskTab(tabId);
			}
		}, 0.233f);
	}

	private void RefreshTaskTab(int tabId)
	{
		TDGameEventsSubitem data = TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetData(tabId);
		List<RewardData> rewardDatas = GetRewardDatas(tabId);
		if (rewardDatas != null)
		{
			m_listRewards.Count = rewardDatas.Count;
		}
		List<RewardData> subItemDatas = GetSubItemDatas(tabId);
		m_listSubItemCpt.totalCount = subItemDatas.Count;
		m_listSubItemCpt.ReloadData();
		m_txtDesc.Value = data.desc.value;
		foreach (CellSubActTasks item in m_listTaskTabs.ModuleTable)
		{
			item.RefreshSelect(item.TabId == tabId);
		}
		double nowServer = TimeUtility.NowServer;
		double taskUnlockTime = GetTaskUnlockTime(data.unlockTime);
		if (taskUnlockTime > nowServer || m_taskDataDic.get_Item(tabId).State == SubmitActState.None)
		{
			string text = TimeUtility.LeftCountdownShow(taskUnlockTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			m_txtLockDesc.Value = text;
			m_lastLockText = text;
		}
		bool flag = taskUnlockTime > nowServer || m_taskDataDic.get_Item(tabId).State == SubmitActState.None;
		m_goLockBtn.Value = flag;
		m_goSubBtn.Value = !flag && m_taskDataDic.get_Item(tabId).State == SubmitActState.Active;
		m_goSubEdBtn.Value = !flag && m_taskDataDic.get_Item(tabId).State == SubmitActState.Finished;
	}

	private void OnCountdownRefresh()
	{
		double nowServer = TimeUtility.NowServer;
		if (_gameEventData == null || nowServer >= (double)_gameEventData.EndTime)
		{
			UIManager.Close(name);
			return;
		}
		RefreshTimeText(nowServer);
		RefreshLockDescText(nowServer);
	}

	private void RefreshTimeText(double now)
	{
		string arg = TimeUtility.LeftCountdownShow(_gameEventData.EndTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		string text = TDWordsTable.Get("tips_gameevents_subitem_result_time", arg);
		if (text != m_lastTimeText)
		{
			m_lastTimeText = text;
			m_txtTime.Value = text;
		}
	}

	private void RefreshLockDescText(double now)
	{
		if (_curTabId <= 0 || m_taskDataDic == null || !m_taskDataDic.TryGetValue(_curTabId, out var value))
		{
			return;
		}
		TDGameEventsSubitem data = TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetData(_curTabId);
		if (data == null)
		{
			return;
		}
		double taskUnlockTime = GetTaskUnlockTime(data.unlockTime);
		if (!(taskUnlockTime <= now) || value.State == SubmitActState.None)
		{
			string text = TimeUtility.LeftCountdownShow(taskUnlockTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			if (text != m_lastLockText)
			{
				m_lastLockText = text;
				m_txtLockDesc.Value = text;
			}
		}
	}

	private void OnSubClick()
	{
		if (!m_isReqSubmit)
		{
			if (CheckCanSubmit())
			{
				m_isReqSubmit = true;
				CSActivitySubmitItem cSActivitySubmitItem = ProtoFactory.Get<CSActivitySubmitItem>();
				cSActivitySubmitItem.activityId = (uint)_actId;
				cSActivitySubmitItem.submitId = (uint)_curTabId;
				NetManager.SendMessage(CSProtoIDType.CSProtoActivitySubmitItem, cSActivitySubmitItem, OnSubmitCallBack);
			}
			else
			{
				string value = TDWordsTable.GetValue("tips_gameevents_subitem_notenough");
				AzurWorld.FlymsgManager.ShowNormalMsg(value);
			}
		}
	}

	private void OnSubmitCallBack(int errorCode, object msgData)
	{
		if (errorCode == 0 && msgData is Rewards rewards)
		{
			DataUtil.ParseRewardConfig(rewards.rewards, needSort: true);
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaOptions.Set("itemList", luaTable);
			for (int i = 0; i < rewards.rewards.Count; i++)
			{
				Protocal.Cs.CommonItem commonItem = rewards.rewards.get_Item(i);
				LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
				luaTable2.Set("guid", commonItem.guid);
				luaTable2.Set("itemId", commonItem.itemid);
				luaTable2.Set("itemType", commonItem.itemtype);
				luaTable2.Set("txt_count", commonItem.itemnum.ToString());
				luaTable.Set(i + 1, luaTable2);
			}
			m_waitingRewardPageClose = true;
			UIManager.Open("pageReward", luaOptions);
		}
		else
		{
			MJLog.LogError("提交活动：返回数据错误");
			m_isReqSubmit = false;
		}
	}

	private void OnUIPageClosed(EUIStatus status, VarList args)
	{
		if (!m_waitingRewardPageClose || args == null || args.GetString(0) != "pageReward")
		{
			return;
		}
		m_isReqSubmit = false;
		m_waitingRewardPageClose = false;
		PlayChangeAnimation();
		m_timer.RemoveTimer("PageActivitySubmitItem.SubmitChange");
		m_timer.AddTimerOnce("PageActivitySubmitItem.SubmitChange", (float _) =>
		{
			int curTabId = _curTabId;
			InitPage();
			if (_curTabId != curTabId)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_BigPlan_ChangePage");
			}
			LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_Events_Submit", t2: true);
		}, 0.233f);
	}

	private void OnSubedClick()
	{
	}

	private void List_OnRewardRefresh(GameObject go, int index, bool isAn, CellSubmitActivityReward cell)
	{
		if (cell == null || index < 0)
		{
			return;
		}
		int curTabId = _curTabId;
		if (curTabId > 0)
		{
			List<RewardData> rewardDatas = GetRewardDatas(curTabId);
			if (rewardDatas != null)
			{
				bool gain = m_taskDataDic.get_Item(curTabId).State == SubmitActState.Finished;
				cell.Refresh((uint)rewardDatas.get_Item(index).itemId, (uint)rewardDatas.get_Item(index).itemType, rewardDatas.get_Item(index).itemNum, gain);
			}
		}
	}

	private void List_OnSubmitItemsRefresh(GameObject go, int index, bool isAn, CellBasicItem cell)
	{
	}

	private void List_OnSubmitItemsRefresh(GameObject go, int index, bool isAnim)
	{
		if (index < 0)
		{
			return;
		}
		int curTabId = _curTabId;
		if (curTabId > 0)
		{
			List<RewardData> subItemDatas = GetSubItemDatas(curTabId);
			if (subItemDatas != null && index < subItemDatas.Count)
			{
				m_SubmitItemTable.Spawn(go, index).Refresh(curNum: (uint)AzurWorld.BagMgr.getItemNumByItemId(subItemDatas.get_Item(index).itemId), itemId: (uint)subItemDatas.get_Item(index).itemId, itemType: (uint)subItemDatas.get_Item(index).itemType, needNum: (uint)subItemDatas.get_Item(index).itemNum);
			}
		}
	}

	private void List_OnTasksRefresh(GameObject go, int index, bool isAn, CellSubActTasks cell)
	{
		if (cell != null)
		{
			SubmitItemDatas submitItemDatas = m_taskDataList.get_Item(index);
			if (submitItemDatas != null)
			{
				cell.RefreshData(submitItemDatas.Id, submitItemDatas.State, index);
			}
			else
			{
				MJLog.LogError("提交活动：越界的数据：{0}", index);
			}
		}
	}

	private void PlayChangeAnimation()
	{
		if (m_animRoot == null)
		{
			return;
		}
		AnimationState animationState = m_animRoot.get_Item("anim_act_submititem_change");
		if (animationState == null)
		{
			return;
		}
		m_animRoot.enabled = true;
		m_animRoot.Stop();
		foreach (AnimationState item in m_animRoot)
		{
			item.enabled = false;
			item.weight = 0f;
		}
		animationState.enabled = true;
		animationState.weight = 1f;
		animationState.speed = 1f;
		animationState.time = 0f;
		m_animRoot.Play("anim_act_submititem_change", PlayMode.StopAll);
		animationState.enabled = true;
		animationState.weight = 1f;
		animationState.speed = 1f;
		animationState.time = 0f;
		m_animRoot.Sample();
	}

	private double GetTaskUnlockTime(int unlockTime)
	{
		return TimeUtility.DateTimeToTimestamp(TimeUtility.TimestampToDateTime(_gameEventData.StartTime).AddHours(-TimeUtility.BusinessHour).Date.AddDays(unlockTime - 1).AddHours(TimeUtility.BusinessHour));
	}

	private int GetSortData()
	{
		int num = -1;
		int num2 = -1;
		int id = m_taskDataList.get_Item(0).Id;
		for (int num3 = m_taskDataList.Count - 1; num3 >= 0; num3--)
		{
			if (m_taskDataList.get_Item(num3).State == SubmitActState.Active)
			{
				num = m_taskDataList.get_Item(num3).Id;
			}
			if (m_taskDataList.get_Item(num3).State == SubmitActState.None)
			{
				num2 = m_taskDataList.get_Item(num3).Id;
			}
			id = m_taskDataList.get_Item(num3).Id;
		}
		if (num != -1)
		{
			return num;
		}
		if (num2 != -1)
		{
			return num2;
		}
		return id;
	}

	private bool CheckCanSubmit()
	{
		return GetCanSubmitById(_curTabId);
	}

	private bool GetCanSubmitById(int taskId)
	{
		List<RewardData> subItemDatas = GetSubItemDatas(taskId);
		for (int i = 0; i < subItemDatas.Count; i++)
		{
			int itemNum = subItemDatas.get_Item(i).itemNum;
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(subItemDatas.get_Item(i).itemId);
			if (itemNum > itemNumByItemId)
			{
				return false;
			}
		}
		return true;
	}

	private List<RewardData> GetSubItemDatas(int tabId)
	{
		TDGameEventsSubitem data = TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetData(tabId);
		if (data == null)
		{
			MJLog.LogError("未获取到数据:{0}", tabId);
			return null;
		}
		if (m_subItemDatasDic.TryGetValue(tabId, out var value))
		{
			return value;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.subItem);
		if (list != null)
		{
			m_subItemDatasDic.set_Item(tabId, list);
			return list;
		}
		MJLog.LogError("SubItem config not found");
		return null;
	}

	private List<RewardData> GetRewardDatas(int tabId)
	{
		TDGameEventsSubitem data = TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetData(tabId);
		if (data == null)
		{
			MJLog.LogError("未获取到数据:{0}", tabId);
			return null;
		}
		if (m_rewardDic.TryGetValue(tabId, out var value))
		{
			return value;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.reward);
		if (list != null)
		{
			m_rewardDic.set_Item(tabId, list);
			return list;
		}
		MJLog.LogError("reward config not found");
		return null;
	}
}
