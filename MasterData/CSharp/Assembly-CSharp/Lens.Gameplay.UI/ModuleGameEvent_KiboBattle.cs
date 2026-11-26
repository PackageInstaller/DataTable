using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_KiboBattle : ModuleGameEvent_Base
{
	protected const string TXT_DESC = "txt_desc";

	protected const string REWARD_LIST = "reward_list";

	protected const string GO_LOCK_BTN = "go_lock_btn";

	protected const string GO_SEARCH_BTN = "go_search_btn";

	protected const string TXT_DATE = "txt_date";

	protected const string IMG_BG_RB = "img_bg_RB";

	protected const string CONDITION_LIST = "condition_list";

	protected const string IMG_BG_RB_MOBILE = "img_bg_RB_Mobile";

	protected const string REDDOTNEW = "reddotnew";

	protected const string AFTER_REDDOT_NORMAL = "afterReddotNormal";

	protected const string REWARD = "reward";

	protected const string ON_CLICK_HELP = "onClick_help";

	protected const string ON_CLICK_LOCK = "onClick_lock";

	protected const string ON_CLICK_SEARCH = "onClick_search";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_goLockBtn;

	protected GameObjectBinderWrapBool m_goSearchBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDate;

	protected GameObjectBinderWrapBool m_imgBgRb;

	protected LListBinderWrapInt m_conditionList;

	protected GameObjectBinderWrapBool m_imgBgRbMobile;

	protected LButtonBinderWrap<UnityAction> m_onClickHelp;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected LButtonBinderWrap<UnityAction> m_onClickSearch;

	private const int KiboBattleRed1 = 106010;

	private const int KiboBattleRed2 = 100000;

	private int m_actId;

	private int m_helpGroupId;

	private double m_endTime;

	private TimerComponent m_timer;

	private List<RewardData> m_rewardData;

	private TableComponent<CellIconBag> m_cellBasicItems;

	private ModuleGameEvent_Reward m_rewardModuleCs;

	private TableComponent<CellLockCondition> m_lockConditionCells;

	private LList m_conditionListView;

	private List<LockConditionData> m_lockConditionData;

	private LTableView m_rewardList;

	private GameObject m_reddotNew;

	private GameObject m_afterReddotNormal;

	private GameObject m_reward;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_goLockBtn = new GameObjectBinderWrapBool("go_lock_btn", bind);
		m_goSearchBtn = new GameObjectBinderWrapBool("go_search_btn", bind);
		m_txtDate = new LTextMeshProUGUIBinderWrap<string>("txt_date", bind);
		m_imgBgRb = new GameObjectBinderWrapBool("img_bg_RB", bind);
		m_conditionList = new LListBinderWrapInt("condition_list", bind);
		m_imgBgRbMobile = new GameObjectBinderWrapBool("img_bg_RB_Mobile", bind);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("onClick_help", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("onClick_lock", bind);
		m_onClickSearch = new LButtonBinderWrap<UnityAction>("onClick_search", bind);
	}

	public override void Created()
	{
		base.Created();
		m_rewardList = bind.Get<RectTransform>("reward_list").GetComponent<LTableView>();
		m_reddotNew = bind.Get<RectTransform>("reddotnew").gameObject;
		m_afterReddotNormal = bind.Get<RectTransform>("afterReddotNormal").gameObject;
		m_reward = bind.Get<RectTransform>("reward").gameObject;
		m_timer = AddComponent<TimerComponent>();
		m_cellBasicItems = AddComponent<TableComponent<CellIconBag>>();
		m_onClickHelp.Add = onClick_help;
		m_onClickSearch.Add = onClick_search;
		if (m_rewardList != null)
		{
			LTableView rewardList = m_rewardList;
			rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardList.cellOnUseDelegate, new CellOnUseDelegate(onRewardListAdd));
		}
		initRewardModule();
		RectTransform rectTransform = bind.Get<RectTransform>("condition_list");
		if (rectTransform != null)
		{
			m_conditionListView = rectTransform.GetComponent<LList>();
			if (m_conditionListView != null)
			{
				LList conditionListView = m_conditionListView;
				conditionListView.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(conditionListView.onAddHandler, new Action<GameObject, int, bool>(onConditionListAdd));
			}
		}
		m_lockConditionCells = AddComponent<TableComponent<CellLockCondition>>();
	}

	public override void OnOpen()
	{
		EventAdapter<EGameEventEvent>.GetInstance().RegisterEvent(EGameEventEvent.gameEventReward, refreshByData);
		bool flag = ResolutionUtility.CheckSuperWidthScreen();
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_imgBgRb.Value = !flag;
			m_imgBgRbMobile.Value = false;
		}
		else
		{
			m_imgBgRb.Value = false;
			m_imgBgRbMobile.Value = true;
		}
	}

	public override void OnClose()
	{
		EventAdapter<EGameEventEvent>.GetInstance().UnregisterEvent(EGameEventEvent.gameEventReward, refreshByData);
		m_timer?.RemoveTimer("KiboBattleTimer");
		m_onClickHelp.Remove = onClick_help;
		m_onClickSearch.Remove = onClick_search;
		if (m_rewardList != null)
		{
			LTableView rewardList = m_rewardList;
			rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(rewardList.cellOnUseDelegate, new CellOnUseDelegate(onRewardListAdd));
		}
		if (m_conditionListView != null)
		{
			LList conditionListView = m_conditionListView;
			conditionListView.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(conditionListView.onAddHandler, new Action<GameObject, int, bool>(onConditionListAdd));
		}
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		initData(actId);
	}

	private void initRewardModule()
	{
		if (m_reward != null)
		{
			m_rewardModuleCs = UIEntityRegistry.CreateAndAddEntity<ModuleGameEvent_Reward, GameObject>(m_reward, this);
		}
	}

	private void initData(int id)
	{
		if (!StoreManager.GetStore<GameEventStore>().TryGetGameEventData(id, out var gameEventData))
		{
			return;
		}
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (data == null)
		{
			return;
		}
		m_helpGroupId = data.help;
		refreshView();
		refreshLockBtn(!gameEventData.IsConditionComplete());
		refreshLockCondition(id);
		initRewardData(m_actId);
		AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime);
		m_endTime = endTime;
		m_timer.AddTimer("KiboBattleTimer", repeatShowTime, 1f);
		int guideTaskId = data.guideTaskId;
		bool isTaskFinish = false;
		if (guideTaskId > 0)
		{
			isTaskFinish = AzurWorld.TaskMgr.IsTaskFinish(guideTaskId);
		}
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		bool allPass = true;
		foreach (KeyValuePair<int, TDGameEventsKiboDuel> item in TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance())
		{
			if (item.Value.groupId == m_actId && !store.GetIsSuccess(item.Value.kiboDuelId))
			{
				allPass = false;
				break;
			}
		}
		refreshRedDot(gameEventData.IsConditionComplete(), isTaskFinish, allPass);
		string time = LuaShitManager.TimeUtil.DoFunc<double, string>("getLeftTimeFormatString", m_endTime, LuaCallMode.Direct);
		refreshTime(time);
	}

	private void refreshView()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (!(data == null))
		{
			refreshDesc(data.desc.value);
			m_rewardData = DataUtil.ParseRewardConfig(data.rewardShow);
			refreshRewardList();
		}
	}

	private void refreshRewardList()
	{
		if (m_rewardData != null && m_rewardList != null)
		{
			m_rewardList.totalCount = m_rewardData.Count;
			m_rewardList.ReloadData();
		}
	}

	private void onRewardListAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellIconBag cellIconBag = m_cellBasicItems.Spawn(cell.gameObject, id);
		if (m_rewardData != null && id >= 0 && id < m_rewardData.Count)
		{
			cellIconBag.SetGeneralContent(m_rewardData.get_Item(id).itemType, m_rewardData.get_Item(id).itemId, m_rewardData.get_Item(id).itemNum);
		}
	}

	private void repeatShowTime(float dt = 0f)
	{
		string text = LuaShitManager.TimeUtil.DoFunc<double, float, string>("tryGetValidLeftTimeFormatString", m_endTime, 1f, LuaCallMode.Direct);
		if (!string.IsNullOrWhiteSpace(text))
		{
			refreshTime(text);
		}
	}

	private void refreshTime(string time)
	{
		m_txtDate.Value = time;
	}

	private void refreshLockBtn(bool isLock)
	{
		m_goLockBtn.Value = isLock;
		m_goSearchBtn.Value = !isLock;
	}

	private void refreshDesc(string desc)
	{
		m_txtDesc.Value = desc;
	}

	private void refreshRedDot(bool isCompleted, bool isTaskFinish, bool allPass)
	{
		if (!(m_reddotNew == null))
		{
			bool active = isCompleted && !allPass && !AzurWorld.RedDotMgr.HaveNew($"GameAct_Events_Kibo_Battle_{106010}");
			m_reddotNew.SetActive(active);
			if (m_afterReddotNormal != null)
			{
				bool active2 = isTaskFinish && !allPass && !AzurWorld.RedDotMgr.HaveNew($"GameAct_Events_Kibo_Battle_{100000}");
				m_afterReddotNormal.SetActive(active2);
			}
		}
	}

	private void refreshLockCondition(int id)
	{
		if (!StoreManager.GetStore<GameEventStore>().TryGetGameEventData(id, out var gameEventData) || gameEventData.IsConditionComplete())
		{
			return;
		}
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (data == null)
		{
			return;
		}
		string condition = data.condition;
		if (string.IsNullOrEmpty(condition))
		{
			return;
		}
		string[] array = condition.Split(',');
		List<LangString> lockText = data.lockText;
		List<int> lockJump = data.lockJump;
		m_lockConditionData = new List<LockConditionData>();
		for (int i = 0; i < array.Length; i++)
		{
			List<int> cond = AzurWorld.ConditionMgr.ParseConditionStr(array[i]);
			if (!AzurWorld.ConditionMgr.CheckCond(cond))
			{
				int lockJumpId = ((lockJump != null && i < lockJump.Count) ? lockJump.get_Item(i) : 0);
				string lockDesc = ((lockText != null && i < lockText.Count) ? lockText.get_Item(i).value : "");
				m_lockConditionData.Add(new LockConditionData
				{
					lockJumpId = lockJumpId,
					lockDesc = lockDesc
				});
			}
		}
		if (m_conditionListView != null)
		{
			m_conditionListView.totalCount = m_lockConditionData.Count;
		}
	}

	private void onConditionListAdd(GameObject go, int index, bool isReload)
	{
		CellLockCondition cellLockCondition = m_lockConditionCells.Spawn(go, index);
		if (m_lockConditionData != null && index >= 0 && index < m_lockConditionData.Count)
		{
			cellLockCondition.UpdateView(m_lockConditionData.get_Item(index).lockJumpId, m_lockConditionData.get_Item(index).lockDesc);
		}
	}

	private void initRewardData(int actId)
	{
		m_rewardModuleCs?.InitRewardData(actId);
	}

	private void refreshByData(EGameEventEvent eventId, VarList args)
	{
		initRewardData(m_actId);
	}

	private void onClick_help()
	{
		if (m_helpGroupId != 0)
		{
			PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
			pageCommonIntroductionNewParams.groupId = m_helpGroupId;
			UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
		}
	}

	private void onClick_search()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (data == null)
		{
			return;
		}
		int guideTaskId = data.guideTaskId;
		bool flag = false;
		if (guideTaskId > 0)
		{
			flag = AzurWorld.TaskMgr.IsTaskFinish(guideTaskId);
			if (flag)
			{
				int commonJump = data.commonJump;
				if (commonJump > 0)
				{
					AzurWorld.JumpMgr.JumpToCs(commonJump);
				}
			}
			else
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("taskId", guideTaskId);
				UIManager.Open("pageTask", luaOptions);
			}
		}
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(m_actId, out var gameEventData) && gameEventData.IsConditionComplete())
		{
			AzurWorld.RedDotMgr.MarkNew($"GameAct_Events_Kibo_Battle_{106010}");
			if (m_reddotNew != null)
			{
				m_reddotNew.SetActive(value: false);
			}
			AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{m_actId}");
		}
		if (flag)
		{
			AzurWorld.RedDotMgr.MarkNew($"GameAct_Events_Kibo_Battle_{100000}");
			if (m_afterReddotNormal != null)
			{
				m_afterReddotNormal.SetActive(value: false);
			}
			AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{m_actId}");
		}
	}
}
